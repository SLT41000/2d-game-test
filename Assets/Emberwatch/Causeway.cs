using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class Island { public float left, width, top; public string art; }
[Serializable] public class EmberSite { public float x, y; }
[Serializable] public class GuardSite { public float x, y, range; }

[Serializable]
public class Causeway
{
    public float spawn, beacon;
    public Island[] islands;
    public EmberSite[] embers;
    public GuardSite[] guards;

    public float GroundAt(float x)
    {
        foreach (Island island in islands)
            if (x >= island.left && x <= island.left + island.width) return island.top;
        throw new ArgumentOutOfRangeException(nameof(x), "Landmark must be on an island.");
    }
}

public class CausewayView
{
    private readonly Transform root;
    public readonly Causeway map;
    public readonly List<SpriteRenderer> embers = new();
    public readonly List<Enemy> guards = new();
    public readonly SpriteRenderer flame;
    public readonly SpriteRenderer bay;

    public CausewayView(Transform root, Action onDefeat)
    {
        this.root = root;
        map = JsonUtility.FromJson<Causeway>(Resources.Load<TextAsset>("Emberwatch/causeway").text);
        bay = Draw("bay", Vector2.zero, -20);
        foreach (Island island in map.islands)
        {
            var art = Draw(island.art, new Vector2(island.left + island.width / 2, island.top - 3.25f), -2);
            var collider = art.gameObject.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(island.width, 6.5f);
        }
        foreach (EmberSite site in map.embers)
            embers.Add(Draw("ember", new Vector2(site.x, site.y), 2));
        foreach (GuardSite site in map.guards)
        {
            var art = Draw("warden", new Vector2(site.x, site.y + .85f), 1);
            art.gameObject.layer = 6;
            var hitbox = art.gameObject.AddComponent<BoxCollider2D>();
            hitbox.size = new Vector2(1.25f, 1.35f);
            hitbox.isTrigger = true;
            var guard = art.gameObject.AddComponent<Enemy>();
            guard.SetPatrol(site.range);
            guard.Defeated += onDefeat;
            guards.Add(guard);
        }
        foreach (float x in new[] { -3f, 26.5f, 49.5f })
            Draw("banner", new Vector2(x, map.GroundAt(x) + .9375f), -3);
        Draw("beacon", new Vector2(map.beacon, map.GroundAt(map.beacon) + 3.5f), -4);
        flame = Draw("ember", new Vector2(map.beacon, map.GroundAt(map.beacon) + 5.15f), -3);
        flame.gameObject.SetActive(false);
    }

    public GameObject BuildOpening()
    {
        var tex = Texture2D.whiteTexture;
        var pixel = Sprite.Create(tex, new Rect(0,0,1,1), new Vector2(.5f,.5f), 1);
        GameObject Mark(string name, float x, float y, float w, float h, Color color)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(root);
            obj.transform.position = new Vector2(x,y);
            obj.transform.localScale = new Vector3(w,h,1);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = pixel; sr.sortingOrder = 0; sr.color = color;
            return obj;
        }
        Color stone = new Color32(207,198,180,255);
        Mark("Jump mark",4.5f,.0625f,.625f,.125f,stone);
        Mark("Near rim",6.75f,.0625f,.5f,.125f,stone);
        Mark("Far rim",9.25f,.6625f,.5f,.125f,stone);
        float x = map.embers[0].x, y = map.GroundAt(x);
        Mark("Checkpoint post",x,y+.25f,.1875f,.5f,stone);
        return Mark("Opening checkpoint light",x,y+.5625f,.3125f,.25f,new Color32(255,176,70,255));
    }

    private SpriteRenderer Draw(string sprite, Vector2 position, int order)
    {
        var obj = new GameObject(sprite);
        obj.transform.SetParent(root);
        obj.transform.position = position;
        var art = obj.AddComponent<SpriteRenderer>();
        art.sprite = Resources.Load<Sprite>("Emberwatch/" + sprite);
        art.sortingOrder = order;
        return art;
    }
}
