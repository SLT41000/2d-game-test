using UnityEngine;

public class EmberwatchGame : MonoBehaviour
{
    public enum ScreenState { Title, Playing, Paused, Won, Lost }
    [SerializeField] private player hero;
    private Camera lens;
    private Rigidbody2D heroBody;
    private CameraLead cameraLead;
    private SpriteRenderer heroArt;
    private CausewayView level;
    private HarborNpcs harbor;
    private AudioSource sound;
    private EmberwatchHUD hud;
    private HarborOptions options;
    private ScreenState state;
    private Vector2 checkpoint;
    private int lives, collected;
    private float immunity, elapsed;
    private string hint;
    private float hintUntil;
    private GameObject openingLight;
    private bool moved;

    private void Start()
    {
        lens = GetComponent<Camera>();
        heroBody = hero.GetComponent<Rigidbody2D>();
        heroArt = hero.GetComponentInChildren<SpriteRenderer>();
        heroArt.sortingOrder = 3;
        sound = gameObject.AddComponent<AudioSource>();
        options = new HarborOptions("emberwatch.options.");
        sound.volume = options.Volume;
        hud = new EmberwatchHUD(options);
        var coast = new GameObject("The Ashen Causeway").transform;
        level = new CausewayView(coast, () => Chime("strike"));
        harbor = new HarborNpcs(coast, level.map, sound);
        ResetRun();
        SetState(ScreenState.Title);
    }

    private void ResetRun()
    {
        lives = 3;
        harbor.ResetRun();
        moved = false;
        if (!openingLight) openingLight = level.BuildOpening();
        openingLight.SetActive(false);
        cameraLead = new CameraLead();
        collected = 0;
        elapsed = immunity = hintUntil = 0;
        checkpoint = SpawnPoint(level.map.spawn);
        hero.PlaceAt(checkpoint);
        heroArt.enabled = true;
        foreach (var ember in level.embers) ember.gameObject.SetActive(true);
        foreach (var guard in level.guards) guard.ResetPatrol();
        level.flame.gameObject.SetActive(false);
        SetState(ScreenState.Playing);
    }

    private Vector2 SpawnPoint(float x) => new(x, level.map.GroundAt(x) + 1.42f);

    private void SetState(ScreenState next)
    {
        state = next;
        Time.timeScale = next == ScreenState.Playing ? 1 : 0;
    }

    private void Primary()
    {
        if (state == ScreenState.Paused) SetState(ScreenState.Playing);
        else ResetRun();
        Chime("start");
    }

    private void Update()
    {
        sound.volume = options.Volume;
        if(hud.OptionsOpen){if(Input.GetKeyDown(KeyCode.Escape))hud.OptionsOpen=false;return;}
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (state == ScreenState.Playing) SetState(ScreenState.Paused);
            else if (state == ScreenState.Paused) SetState(ScreenState.Playing);
            return;
        }
        if (state != ScreenState.Playing)
        {
            if (Input.GetKeyDown(KeyCode.Return) || (state != ScreenState.Paused && Input.GetKeyDown(KeyCode.R))) Primary();
            return;
        }

        elapsed += Time.deltaTime;
        immunity -= Time.deltaTime;
        heroArt.enabled = immunity <= 0 || Mathf.FloorToInt(immunity * 10) % 2 == 0;
        Vector2 position = hero.transform.position;
        harbor.Tick(position, Input.GetKeyDown(KeyCode.E), Time.deltaTime);
        if (Mathf.Abs(position.x - level.map.spawn) > .6f) moved = true;
        if (position.y < -4)
        {
            Hurt();
            return;
        }
        foreach (var guard in level.guards)
            if (immunity <= 0 && guard.gameObject.activeSelf &&
                Mathf.Abs(position.x - guard.transform.position.x) < .85f &&
                Mathf.Abs(position.y - .35f - guard.transform.position.y) < 1.3f)
            {
                Hurt();
                return;
            }

        for (int i = 0; i < level.embers.Count; i++)
        {
            var ember = level.embers[i];
            if (!ember.gameObject.activeSelf) continue;
            var site = level.map.embers[i];
            ember.transform.position = new Vector2(site.x, site.y + Mathf.Sin(elapsed * 4 + i) * .14f);
            // The first checkpoint also catches a late jump onto the far end of its platform.
            bool crossedFirst = i == 0 && position.x >= site.x && position.x <= 17f &&
                Mathf.Abs(position.y - site.y) < 1f;
            if (!crossedFirst && Vector2.Distance(position, ember.transform.position) > 1.35f) continue;
            ember.gameObject.SetActive(false);
            collected++;
            checkpoint = SpawnPoint(site.x);
            if (i == 0) openingLight.SetActive(true);
            ShowHint("Ember recovered  /  Checkpoint lit");
            var pickup = Resources.Load<AudioClip>("Emberwatch/pickup");
            sound.PlayOneShot(pickup);
            if (i == 0) harbor.FirstPickup(pickup.length);
        }

        if (Mathf.Abs(position.x - level.map.beacon) > 1.3f) return;
        if (collected < level.embers.Count) ShowHint("The beacon needs all three embers");
        else
        {
            level.flame.gameObject.SetActive(true);
            heroArt.enabled = true;
            SetState(ScreenState.Won);
            Chime("victory");
        }
    }

    private void Hurt()
    {
        lives--;
        Chime("hurt");
        if (lives == 0) { SetState(ScreenState.Lost); return; }
        hero.PlaceAt(checkpoint);
        immunity = 1.6f;
        harbor.Respawn(openingLight.activeSelf && Mathf.Approximately(checkpoint.x, level.map.embers[0].x), checkpoint);
        ShowHint("Returned to the last light");
    }

    private void ShowHint(string message)
    {
        hint = message;
        hintUntil = elapsed + 2;
    }

    private void Chime(string clip) => sound.PlayOneShot(Resources.Load<AudioClip>("Emberwatch/" + clip));

    private void LateUpdate()
    {
        float halfWidth = Mathf.Clamp(7.5f * lens.aspect, 8f, 14f);
        lens.orthographicSize = halfWidth / lens.aspect;
        float lead = cameraLead.Step(heroBody.linearVelocityX, Time.deltaTime);
        var x = Mathf.Clamp(hero.transform.position.x + lead, -8 + halfWidth, 61.5f - halfWidth);
        if (!openingLight.activeSelf && hero.transform.position.x < 17f)
        {
            float blend = Mathf.InverseLerp(0f, 4f, hero.transform.position.x);
            float framed = Mathf.Clamp(x, 15f - halfWidth, 6f + halfWidth);
            x = Mathf.Lerp(x, framed, blend);
        }
        lens.transform.position = new Vector3(Mathf.Round(x * 16) / 16, 3.8f, -10);
        var backdrop = level.bay.transform;
        backdrop.position = new Vector3(x - (x - 22) * .13f, 3.8f, 0);
        backdrop.localScale = Vector3.one * Mathf.Max(1, lens.orthographicSize / 7.5f);
    }

    private void OnGUI()
    {
        if (state == ScreenState.Playing && openingLight && !openingLight.activeSelf && options.Guides)
        {
            float px = hero.transform.position.x;
            if (!moved || (px >= 2.5f && px < 7f))
            {
                var anchor = lens.WorldToScreenPoint(new Vector3(moved ? 4.5f : level.map.spawn, 3.25f, 0));
                GUI.Box(new Rect(anchor.x - 40, Screen.height - anchor.y - 24, 80, 24), moved ? "Space" : "← → / A D");
            }
        }
        if (hud != null) hud.Draw(state, lives, collected, level.embers.Count, elapsed, hintUntil > elapsed ? hint : "", Primary);
        if (state == ScreenState.Playing) harbor?.Draw(options);
    }

    private void OnDestroy() => Time.timeScale = 1;
}
