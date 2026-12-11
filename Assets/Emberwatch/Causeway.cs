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
    readonly SpriteRenderer wharf, reeds, reedsNext;
    readonly SpriteRenderer[] boats=new SpriteRenderer[3], lamps=new SpriteRenderer[3];
    readonly SpriteRenderer[] glints=new SpriteRenderer[3];
    readonly float[] answerAt=new float[3];
    int signalled;

    public CausewayView(Transform root, Action onDefeat)
    {
        this.root = root;
        map = JsonUtility.FromJson<Causeway>(Resources.Load<TextAsset>("Emberwatch/causeway").text);
        bay = Draw("story-sky", Vector2.zero, -20);
        wharf=Draw("story-wharves",Vector2.zero,-16);
        reeds=Draw("story-reeds",Vector2.zero,6);
        reedsNext=Draw("story-reeds",Vector2.zero,6);
        for(int i=0;i<boats.Length;i++) {
            boats[i]=Draw("story-boat",Vector2.zero,-12);
            lamps[i]=Draw("story-lamp",Vector2.zero,-11);
            glints[i]=Draw("story-lamp",Vector2.zero,-11);
            glints[i].name="Boat reflection";
            glints[i].transform.localScale=new Vector3(1.4f,.18f,1);
        }
        SignalFleet(0);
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

    public void SignalFleet(int lights,float time=0) {
        for(int i=0;i<lamps.Length;i++) {
            if(i>=lights){ lamps[i].gameObject.SetActive(false); glints[i].gameObject.SetActive(false); }
            else if(i>=signalled) answerAt[i]=time+.4f;
        }
        signalled=lights;
    }

    public void FrameBay(float cameraX,float halfHeight,float time) {
        static float Snap(float n)=>Mathf.Round(n*16)/16;
        bay.transform.position=new Vector3(Snap(cameraX-(cameraX-25)*.08f),3.8f,0);
        // Keep the waterline behind the wharf, including tall phone viewports.
        bay.transform.localScale=Vector3.one*Mathf.Max(1,halfHeight/14.5f);
        wharf.transform.position=new Vector3(Snap(cameraX+(25-cameraX)*.42f),2.25f,0);
        for(int i=0;i<boats.Length;i++) {
            float x=Snap(cameraX+(16+i*17-cameraX)*.63f);
            float y=Snap(2.3f+i*.15f+.07f*Mathf.Sin(time*1.8f+i));
            boats[i].transform.position=new Vector3(x,y,0);
            lamps[i].transform.position=new Vector3(x,y-.5f,0);
            glints[i].transform.position=new Vector3(x,y-1.55f,0);
            if(i>=signalled || time<answerAt[i]) continue;
            float age=time-answerAt[i];
            float pulse=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.35f,age));
            lamps[i].gameObject.SetActive(true);
            lamps[i].color=new Color(1,1,1,.68f+.32f*pulse);
            lamps[i].transform.localScale=Vector3.one*(1+.6f*pulse);
            glints[i].gameObject.SetActive(pulse>0);
            glints[i].color=new Color(1,1,1,.7f*pulse);
        }
        float strip=28f,edge=cameraX-Mathf.Repeat(cameraX*1.18f,strip);
        float baseY=3.8f-halfHeight+.45f;
        reeds.transform.position=new Vector3(Snap(edge),baseY,0);
        reedsNext.transform.position=new Vector3(Snap(edge+strip),baseY,0);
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
