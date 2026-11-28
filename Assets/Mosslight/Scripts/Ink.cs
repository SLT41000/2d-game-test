using System.Collections.Generic;
using UnityEngine;

namespace Mosslight
{
    // Small vector-art vocabulary: all art shares one palette and an ink outline.
    public static class Ink
    {
        public static readonly Color Dark = Hex("182D38"), Cream = Hex("FFF0C4"), Mint = Hex("9FE3BD"),
            Green = Hex("4E9D86"), Gold = Hex("F9C875"), Coral = Hex("ED907C"), Blue = Hex("527D91");
        static Material material;
        public static Material Material => material ? material : material = Resources.Load<Material>("MosslightInk") ?? new Material(Shader.Find("Sprites/Default"));
        public static Color Hex(string value) { ColorUtility.TryParseHtmlString("#" + value, out var c); return c; }
        public static Transform Group(string name, Transform parent, Vector2 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false); t.localPosition = position; return t;
        }
        public static GameObject Polygon(Transform parent, string name, Vector2[] points, Color color, int order, float outline = .045f)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            var verts = new Vector3[points.Length]; var colors = new Color[points.Length];
            for (int i = 0; i < points.Length; i++) { verts[i] = points[i]; colors[i] = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color; }
            var indices = new List<int>(); var remaining = new List<int>();
            float area = 0;
            for (int i = 0; i < points.Length; i++) { remaining.Add(i); var a = points[i]; var b = points[(i + 1) % points.Length]; area += a.x * b.y - b.x * a.y; }
            if (area < 0) remaining.Reverse();
            int guard = points.Length * points.Length;
            while (remaining.Count > 2 && guard-- > 0)
            {
                bool clipped = false;
                for (int i = 0; i < remaining.Count; i++)
                {
                    int a = remaining[(i + remaining.Count - 1) % remaining.Count], b = remaining[i], c = remaining[(i + 1) % remaining.Count];
                    if (Cross(points[b] - points[a], points[c] - points[b]) <= 0) continue;
                    bool inside = false;
                    foreach (int p in remaining)
                        if (p != a && p != b && p != c && Cross(points[b]-points[a], points[p]-points[a]) >= 0 && Cross(points[c]-points[b], points[p]-points[b]) >= 0 && Cross(points[a]-points[c], points[p]-points[c]) >= 0) { inside = true; break; }
                    if (inside) continue;
                    indices.Add(a); indices.Add(b); indices.Add(c); remaining.RemoveAt(i); clipped = true; break;
                }
                if (!clipped) break;
            }
            var mesh = new Mesh { name = name, vertices = verts, colors = colors, triangles = indices.ToArray() };
            mesh.RecalculateBounds(); go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<OwnedMesh>().Mesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>(); renderer.sharedMaterial = Material; renderer.sortingOrder = order;
            if (outline > 0) Stroke(go.transform, points, Dark, outline, order + 1, true);
            return go;
        }
        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        public static GameObject Oval(Transform parent, string name, Vector2 pos, Vector2 radius, Color color, int order, float outline = .04f)
        {
            var p = new Vector2[36];
            for (int i = 0; i < p.Length; i++) { float a = i * Mathf.PI * 2 / p.Length; p[i] = pos + new Vector2(Mathf.Cos(a)*radius.x, Mathf.Sin(a)*radius.y); }
            return Polygon(parent, name, p, color, order, outline);
        }
        public static GameObject Box(Transform p, string n, Vector2 center, Vector2 size, Color c, int order, float outline = .04f)
        {
            Vector2 h = size / 2;
            return Polygon(p,n,new[]{center+new Vector2(-h.x,-h.y),center+new Vector2(h.x,-h.y),center+h,center+new Vector2(-h.x,h.y)},c,order,outline);
        }
        public static LineRenderer Stroke(Transform parent, Vector2[] points, Color color, float width, int order, bool loop = false)
        {
            var go = new GameObject("Ink line"); go.transform.SetParent(parent,false);
            var lr = go.AddComponent<LineRenderer>(); lr.sharedMaterial = Material; lr.useWorldSpace = false;
            lr.positionCount = points.Length; for(int i=0;i<points.Length;i++) lr.SetPosition(i, points[i]);
            lr.startColor = lr.endColor = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color; lr.startWidth = lr.endWidth = width; lr.loop=loop;
            lr.numCornerVertices=4; lr.numCapVertices=4; lr.sortingOrder=order; return lr;
        }
        public static void Leaf(Transform p, Vector2 pos, float size, float angle, Color color, int order)
        {
            var t = Group("Leaf",p,pos); t.localRotation=Quaternion.Euler(0,0,angle); t.localScale=Vector3.one*size;
            Polygon(t,"Leaf blade",new[]{new Vector2(0,0),new Vector2(-.24f,.28f),new Vector2(-.2f,.65f),new Vector2(0,1),new Vector2(.25f,.6f),new Vector2(.23f,.24f)},color,order,.025f);
            Stroke(t,new[]{Vector2.zero,new Vector2(0,.8f)},Dark,.018f,order+2);
        }
        public static Transform Hero(Transform p)
        {
            var t = Group("Leaf knight artwork",p,Vector2.zero);
            Oval(t,"Left boot",new Vector2(-.23f,-.48f),new Vector2(.18f,.12f),Dark,32,0);
            Oval(t,"Right boot",new Vector2(.2f,-.48f),new Vector2(.18f,.12f),Dark,32,0);
            Polygon(t,"Leaf cloak",new[]{new Vector2(-.23f,.3f),new Vector2(-.65f,-.43f),new Vector2(-.22f,-.35f),new Vector2(.02f,-.57f),new Vector2(.28f,-.36f),new Vector2(.5f,-.46f),new Vector2(.3f,.32f)},Green,34,.065f);
            Stroke(t,new[]{new Vector2(0,.18f),new Vector2(-.05f,-.38f)},Mint,.035f,36);
            Oval(t,"Acorn face",new Vector2(0,.42f),new Vector2(.42f,.39f),Cream,38,.065f);
            Polygon(t,"Acorn cap",new[]{new Vector2(-.46f,.59f),new Vector2(-.32f,.87f),new Vector2(0,.98f),new Vector2(.34f,.84f),new Vector2(.46f,.6f),new Vector2(.1f,.68f)},Gold,40,.055f);
            Leaf(t,new Vector2(.03f,.89f),.52f,-25,Mint,42);
            Oval(t,"Eye",new Vector2(.19f,.43f),new Vector2(.055f,.1f),Dark,43,0);
            Oval(t,"Eye",new Vector2(-.12f,.43f),new Vector2(.055f,.1f),Dark,43,0);
            Oval(t,"Cheek",new Vector2(.3f,.28f),new Vector2(.07f,.035f),Coral,43,0);
            var sword = Group("Thorn sword",t,new Vector2(.4f,-.1f)); sword.localRotation=Quaternion.Euler(0,0,-32);
            Polygon(sword,"Blade",new[]{new Vector2(-.07f,0),new Vector2(-.065f,.55f),new Vector2(0,.83f),new Vector2(.065f,.55f),new Vector2(.07f,0)},Cream,45,.035f);
            Stroke(sword,new[]{new Vector2(-.16f,.02f),new Vector2(.16f,.02f)},Gold,.09f,47);
            return t;
        }
        public static Transform Beetle(Transform p, bool boss)
        {
            var t=Group(boss ? "Briar guardian artwork" : "Bramble beetle artwork",p,Vector2.zero);
            for(int i=-1;i<=1;i++) Stroke(t,new[]{new Vector2(i*.32f,-.2f),new Vector2(i*.4f-.12f,-.5f)},Dark,.1f,31);
            Oval(t,"Shell",Vector2.zero,new Vector2(.61f,.43f),boss?Blue:Coral,33,.07f);
            Stroke(t,new[]{new Vector2(-.45f,.17f),new Vector2(0,.3f),new Vector2(.4f,.14f)},boss?Mint:Gold,.05f,35);
            Oval(t,"Face",new Vector2(.4f,-.03f),new Vector2(.26f,.28f),Dark,37,.03f);
            Oval(t,"Eye",new Vector2(.49f,.04f),new Vector2(.055f,.075f),Gold,39,0);
            Leaf(t,new Vector2(-.15f,.34f),boss?.7f:.42f,25,Green,36);
            if(boss) { Leaf(t,new Vector2(.22f,.35f),.7f,-22,Gold,36); t.localScale=Vector3.one*2.1f; }
            return t;
        }
    }
    public sealed class OwnedMesh : MonoBehaviour
    {
        public Mesh Mesh;
        void OnDestroy() { if(Mesh) Destroy(Mesh); }
    }
}
