using UnityEngine;

/// <summary>Two non-physical harbor residents. The game supplies scaled delta and pickup/respawn events.</summary>
public sealed class HarborNpcs
{
    const string Folder = "Emberwatch/";
    readonly SpriteRenderer grandma, crab;
    readonly Sprite sew = Load("grandma-sew"), pause = Load("grandma-pause");
    readonly Sprite walk = Load("crab-walk"), sleep = Load("crab-sleep"), eye = Load("crab-eye");
    readonly AudioClip ring = Resources.Load<AudioClip>(Folder + "crab-ring");
    readonly AudioSource sound;
    readonly Vector2 crevice, nest;
    bool near, waitingForMovement, crawling;
    float watchTime;
    float talk = -1f, idle, crawlTime, ringAt, respawnX;
    public string Line => talk < 0 ? null : talk < 3.2f ? "ได้ยินไหมริน? ระฆังเสียงแหบนั่นเรือตาเอ็ง" : "เสียงคนอื่นยังมาไม่ครบ อย่าเพิ่งตอบไฟแทนเขา";

    public HarborNpcs(Transform parent, Causeway map, AudioSource sound)
    {
        this.sound = sound;
        float x = map.spawn - 1.25f;
        grandma = Place(parent, "Grandma Pud", new Vector2(x, map.GroundAt(x) + 1f));
        float post = map.embers[0].x;
        crevice = new Vector2(post + 1.875f, map.GroundAt(post + 1.875f) + .375f);
        nest = new Vector2(post + .6875f, map.GroundAt(post + .6875f) + .375f);
        crab = Place(parent, "Tueng", crevice);
        ResetRun();
    }

    static Sprite Load(string key) => Resources.Load<Sprite>(Folder + key);

    static SpriteRenderer Place(Transform parent, string name, Vector2 position)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        var art = obj.AddComponent<SpriteRenderer>();
        art.sortingOrder = -1; // Behind the hero and post, in front of the quay.
        return art;
    }

    public void ResetRun()
    {
        near = waitingForMovement = crawling = false;
        watchTime = 0;
        talk = -1f;
        idle = 0;
        grandma.sprite = sew;
        crab.transform.position = crevice;
        crab.sprite = walk;
        crab.gameObject.SetActive(false);
    }

    public void FirstPickup(float pickupClipLength)
    {
        if (crab.gameObject.activeSelf) return;
        crab.gameObject.SetActive(true);
        crawling = true; crawlTime = 0;
        ringAt = Mathf.Max(1.2f, pickupClipLength + .12f);
    }

    public void Respawn(bool atFirst, Vector2 position)
    {
        talk = -1; near = false;
        if (!atFirst || !crab.gameObject.activeSelf) return;
        crawling = false; waitingForMovement = true; respawnX = position.x;
        watchTime = 0; crab.flipX = false;
        crab.transform.position = nest; crab.sprite = sleep;
    }

    public void Tick(Vector2 hero, bool pressedE, float delta)
    {
        near = Vector2.Distance(hero, grandma.transform.position) <= 2.25f;
        if (!near) talk = -1;
        else if (pressedE) talk = talk < 0 ? 0 : -1;
        else if (talk >= 0 && (talk += delta) > 8) talk = -1;
        idle += delta;
        grandma.sprite = talk >= 0 || idle % 1.4f > 1.1f ? pause : sew;
        if (crawling)
        {
            crawlTime += delta;
            crab.transform.position = new Vector2(Mathf.RoundToInt(Mathf.Lerp(crevice.x,nest.x,crawlTime/1.2f)*16)/16f,
                nest.y + (crawlTime < 1.2f && (int)(crawlTime*10)%2==1 ? .0625f : 0));
            if (crawlTime >= ringAt) { crawling = false; crab.sprite = sleep; sound.PlayOneShot(ring,.8f); }
        }
        if (waitingForMovement && Mathf.Abs(hero.x-respawnX) > .06f) {
            waitingForMovement=false; crab.sprite=eye; watchTime=1.2f;
        } else if (watchTime > 0 && (watchTime -= delta) <= 0) {
            crab.sprite=sleep; crab.flipX=false;
        }
        if (watchTime > 0) crab.flipX = hero.x < crab.transform.position.x;
    }

#if UNITY_5_3_OR_NEWER
    GUIStyle caption;
    readonly Texture2D[] thaiCaption = new Texture2D[3];
    public void Draw(HarborOptions options)
    {
        if (!near) return;
        if (caption == null) {
            caption = new GUIStyle(GUI.skin.box) { alignment=TextAnchor.MiddleCenter, wordWrap=true };
            caption.font = options.Font;
        }
        caption.fontSize = Mathf.Clamp(Screen.width/32,16,24);
        string line = options.T(Line ?? "[ E ]  คุยกับยายพุด");
        float w = Mathf.Min(Screen.width-24,560);
        if(options.Thai){
            int i=talk<0?0:talk<3.2f?1:2;
            var art=thaiCaption[i] ?? (thaiCaption[i]=Resources.Load<Texture2D>(Folder+"SettingsText/"+(i==0?"pud-prompt":i==1?"pud-one":"pud-two")));
            float scale=Mathf.Min(caption.fontSize/32f,(w-16)/art.width);
            float aw=art.width*scale, ah=art.height*scale;
            var area=new Rect((Screen.width-w)/2,Screen.height-ah-36,w,ah+16);
            GUI.Box(area,GUIContent.none,caption);
            GUI.DrawTexture(new Rect(area.center.x-aw/2,area.y+8,aw,ah),art);
            return;
        }
        float h = caption.CalcHeight(new GUIContent(line),w) + 12;
        GUI.Box(new Rect((Screen.width-w)/2, Screen.height-h-20,w,h),line,caption);
    }
#endif
}
