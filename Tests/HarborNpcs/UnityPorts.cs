// Small recording ports for running the actual director outside Unity, not a rendering test.
using System;
using System.Collections.Generic;
public class Causeway { public float spawn = 0; public EmberSite[] embers = { new EmberSite { x = 14 } }; public float GroundAt(float x) => x < 7 ? 0 : .6f; }
public class EmberSite { public float x; }
namespace UnityEngine {
    public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} public static float Distance(Vector2 a, Vector2 b)=>MathF.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y)); }
    public static class Mathf { public static float Abs(float v)=>Math.Abs(v); public static float Min(float a,float b)=>Math.Min(a,b); public static float Max(float a,float b)=>Math.Max(a,b); public static float Lerp(float a,float b,float t)=>a+(b-a)*Math.Clamp(t,0,1); public static int RoundToInt(float a)=>(int)MathF.Round(a); }
    public class Transform { public Vector2 position; public Transform parent; public void SetParent(Transform p,bool keep=true)=>parent=p; }
    public class GameObject { public static Dictionary<string,GameObject> objects=new(); public Transform transform=new(); public bool activeSelf=true; public SpriteRenderer renderer; public GameObject(string name)=>objects.Add(name,this); public SpriteRenderer AddComponent<T>() where T:SpriteRenderer,new()=>renderer=new T { gameObject=this }; public void SetActive(bool active)=>activeSelf=active; }
    public class SpriteRenderer { public bool flipX; public GameObject gameObject; public Transform transform=>gameObject.transform; public Sprite sprite; public int sortingOrder; }
    public class Asset { public string name; } public class Sprite:Asset{} public class AudioClip:Asset{}
    public static class Resources { public static T Load<T>(string path) where T:Asset,new()=>new T{name=path}; }
    public class AudioSource { public List<(string,float)> shots=new(); public void PlayOneShot(AudioClip clip,float volume)=>shots.Add((clip.name,volume)); }
}
