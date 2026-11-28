using UnityEngine;

namespace Mosslight
{
    public static class MossWorld
    {
        public static void Build(MossGame game)
        {
            var randomState=Random.state; Random.InitState(426);
            var root=Ink.Group("The Lantern Grove",game.transform,Vector2.zero);
            for(int layer=0;layer<3;layer++)
            {
                var back=Ink.Group("Parallax forest "+layer,root,Vector2.zero);
                var parallax=back.gameObject.AddComponent<ForestParallax>(); parallax.Factor=.12f*(3-layer);
                Color c=layer==0?Ink.Hex("284957"):layer==1?Ink.Hex("2D5961"):Ink.Hex("35666A");
                for(int i=-3;i<19;i++)
                {
                    float x=i*8+Random.Range(-2f,2f), w=Random.Range(.6f,1.4f), height=Random.Range(9f,15f);
                    var tree=Ink.Group("Ancient tree",back,new Vector2(x,-4));
                    Ink.Polygon(tree,"Trunk",new[]{new Vector2(-w,0),new Vector2(w,0),new Vector2(w*.3f,height),new Vector2(-w*.35f,height+1)},c,-90+layer*15,0);
                    for(int b=2;b<4;b++)
                    {
                        float y=3+b*2.5f, direction=b%2==0?1:-1;
                        Ink.Stroke(tree,new[]{new Vector2(0,y),new Vector2(direction*2,y+1.1f),new Vector2(direction*3.5f,y+2.7f)},c,.23f,-89+layer*15);
                        Ink.Oval(tree,"Canopy",new Vector2(direction*2.5f,y+2.5f),new Vector2(3,1.5f),c,-88+layer*15,0);
                    }
                }
            }
            var moon=Ink.Group("Moon through the leaves",root,new Vector2(8,6));
            Ink.Oval(moon,"Halo",Vector2.zero,new Vector2(2.3f,2.3f),new Color(.7f,.9f,.77f,.06f),-55,0);
            Ink.Oval(moon,"Moon",Vector2.zero,new Vector2(1.15f,1.15f),Ink.Hex("A2C6AC"),-54,0);
            moon.gameObject.AddComponent<ForestParallax>().Factor=.6f;
            for(int i=0;i<11;i++) Ruin(root,new Vector2(i*9+3,-1),Random.Range(2.3f,4.8f));
            Ground(root,-10,20,-1); Ground(root,23,43,-1); Ground(root,47,64,-1); Ground(root,66,94,-1);
            Platform(root,new Vector2(9,.55f),new Vector2(3,.6f));
            Platform(root,new Vector2(16,1.8f),new Vector2(5,.65f));
            Platform(root,new Vector2(29,.6f),new Vector2(3,.65f));
            Platform(root,new Vector2(34,2.1f),new Vector2(3,.65f));
            Platform(root,new Vector2(39,3.55f),new Vector2(4,.65f));
            Platform(root,new Vector2(51,.5f),new Vector2(3,.65f));
            Platform(root,new Vector2(57,2),new Vector2(5,.65f));
            Wall(root,new Vector2(-10,3),new Vector2(1,15)); Wall(root,new Vector2(94,3),new Vector2(1,15));
            for(int i=0;i<100;i++)
            {
                float x=Random.Range(-8,93);
                if((x>19&&x<24)||(x>42&&x<48)||(x>63&&x<67)) continue;
                if(i%3==0) Mushroom(root,new Vector2(x,-.95f),Random.Range(.35f,1.1f));
                else for(int l=0;l<3;l++) Ink.Leaf(root,new Vector2(x,-.95f),Random.Range(.22f,.55f),(l-1)*36, l==1?Ink.Green:Ink.Hex("437C70"),24);
            }
            Lantern(root,new Vector2(3,-.9f)); Lantern(root,new Vector2(49,-.9f));
            game.Checkpoint=new Vector2(0,0);
            Seed(game,new Vector2(16,3.05f)); Seed(game,new Vector2(39,4.75f)); Seed(game,new Vector2(57,3.25f));
            SpawnEnemy(game,new Vector2(12,0),false,3); SpawnEnemy(game,new Vector2(28,0),false,3);
            SpawnEnemy(game,new Vector2(37,0),false,3); SpawnEnemy(game,new Vector2(54,0),false,3);
            SpawnEnemy(game,new Vector2(61,0),false,1.8f); SpawnEnemy(game,new Vector2(75,.3f),true,7);
            var gate=Ink.Group("Lantern gate",root,new Vector2(88,-1));
            Ink.Box(gate,"Left pillar",new Vector2(-1.1f,1.7f),new Vector2(.6f,3.4f),Ink.Blue,15,.07f);
            Ink.Box(gate,"Right pillar",new Vector2(1.1f,1.7f),new Vector2(.6f,3.4f),Ink.Blue,15,.07f);
            Ink.Oval(gate,"Crown",new Vector2(0,3.4f),new Vector2(1.4f,.7f),Ink.Green,14,.07f);
            Ink.Oval(gate,"Light",new Vector2(0,1.6f),new Vector2(.8f,1.5f),new Color(.6f,1,.75f,.25f),13,0);
            Ink.Leaf(gate,new Vector2(0,3.8f),.7f,0,Ink.Gold,16);
            for(int i=0;i<55;i++)
            {
                var firefly=Ink.Group("Drifting firefly",root,new Vector2(Random.Range(-9,95),Random.Range(-.1f,8)));
                Ink.Oval(firefly,"Glow",Vector2.zero,Vector2.one*.12f,new Color(.95f,.85f,.45f,.12f),25,0);
                Ink.Oval(firefly,"Spark",Vector2.zero,Vector2.one*.025f,Ink.Gold,26,0);
                firefly.gameObject.AddComponent<ForestFloat>().Phase=Random.value*10;
            }
            Random.state=randomState;
        }
        static void Ground(Transform root,float left,float right,float top)
        {
            var t=Ink.Group("Moss bank",root,new Vector2((left+right)/2,top)); float width=right-left;
            Ink.Box(t,"Earth",new Vector2(0,-3),new Vector2(width,6),Ink.Hex("263D44"),10,.07f);
            for(int i=0;i<width;i++)
            {
                float x=-width/2+i+.5f;
                Ink.Oval(t,"Moss scallop",new Vector2(x,-.05f),new Vector2(.65f,.16f),Ink.Green,14,.03f);
                if(i%2==0) Ink.Stroke(t,new[]{new Vector2(x,-.5f),new Vector2(x+.4f,-1.1f),new Vector2(x+.2f,-2)},Ink.Hex("38535A"),.06f,12);
                Ink.Oval(t,"Pebble",new Vector2(x+Random.Range(-.3f,.3f),Random.Range(-2.5f,-.5f)),new Vector2(.15f,.08f),Ink.Hex("3C555A"),12,0);
            }
            var col=t.gameObject.AddComponent<BoxCollider2D>(); col.size=new Vector2(width,6); col.offset=new Vector2(0,-3); t.gameObject.layer=8;
        }
        static void Platform(Transform root,Vector2 pos,Vector2 size)
        {
            var t=Ink.Group("Floating ruin",root,pos);
            Ink.Box(t,"Carved stone",Vector2.zero,size,Ink.Blue,18,.06f);
            Ink.Box(t,"Moss lip",new Vector2(0,size.y/2),new Vector2(size.x+.1f,.17f),Ink.Mint,20,.03f);
            for(int i=0;i<3;i++) Ink.Stroke(t,new[]{new Vector2(i*.45f-.4f,-.3f),new Vector2(i*.45f-.5f,-.8f),new Vector2(i*.45f-.35f,-1.1f)},Ink.Green,.05f,17);
            t.gameObject.layer=8; t.gameObject.AddComponent<BoxCollider2D>().size=size;
        }
        static void Wall(Transform root,Vector2 p,Vector2 size) { var t=Ink.Group("World boundary",root,p); t.gameObject.layer=8; t.gameObject.AddComponent<BoxCollider2D>().size=size; }
        static void Ruin(Transform root,Vector2 p,float h)
        {
            var t=Ink.Group("Forgotten arch",root,p); Color stone=Ink.Hex("3D6269");
            Ink.Box(t,"Pillar",new Vector2(-.9f,h/2),new Vector2(.55f,h),stone,-25,.035f);
            Ink.Box(t,"Pillar",new Vector2(.9f,h/2),new Vector2(.55f,h),stone,-25,.035f);
            Ink.Stroke(t,new[]{new Vector2(-.9f,h),new Vector2(-.65f,h+.65f),new Vector2(0,h+.95f),new Vector2(.65f,h+.65f),new Vector2(.9f,h)},stone,.55f,-25);
            for(int j=0;j<4;j++) Ink.Stroke(t,new[]{new Vector2(-1.14f,j*h/4),new Vector2(-.65f,j*h/4)},Ink.Hex("294A55"),.035f,-23);
        }
        static void Mushroom(Transform root,Vector2 p,float scale)
        {
            var t=Ink.Group("Toadstool",root,p); t.localScale=Vector3.one*scale;
            Ink.Box(t,"Stem",new Vector2(0,.3f),new Vector2(.18f,.6f),Ink.Cream,25,.03f);
            Ink.Polygon(t,"Cap",new[]{new Vector2(-.55f,.45f),new Vector2(-.35f,.8f),new Vector2(0,.98f),new Vector2(.35f,.8f),new Vector2(.55f,.45f)},Ink.Coral,27,.045f);
            Ink.Oval(t,"Spot",new Vector2(-.18f,.7f),new Vector2(.09f,.06f),Ink.Cream,29,0);
            Ink.Oval(t,"Spot",new Vector2(.18f,.6f),new Vector2(.065f,.045f),Ink.Cream,29,0);
        }
        static void Lantern(Transform root,Vector2 p)
        {
            var t=Ink.Group("Resting lantern",root,p);
            Ink.Stroke(t,new[]{Vector2.zero,new Vector2(0,2.3f),new Vector2(.6f,2.3f),new Vector2(.6f,1.9f)},Ink.Dark,.12f,24);
            Ink.Oval(t,"Lantern aura",new Vector2(.6f,1.65f),new Vector2(.65f,.8f),new Color(1,.75f,.35f,.09f),23,0);
            Ink.Box(t,"Lantern",new Vector2(.6f,1.65f),new Vector2(.4f,.55f),Ink.Gold,25,.06f);
            Ink.Box(t,"Bench",new Vector2(.8f,.2f),new Vector2(1.7f,.18f),Ink.Blue,26,.04f);
            Ink.Stroke(t,new[]{new Vector2(.2f,0),new Vector2(.2f,.2f)},Ink.Dark,.1f,27);
            Ink.Stroke(t,new[]{new Vector2(1.4f,0),new Vector2(1.4f,.2f)},Ink.Dark,.1f,27);
        }
        static void Seed(MossGame game,Vector2 p)
        {
            var t=Ink.Group("Light seed",game.transform,p);
            Ink.Oval(t,"Aura",Vector2.zero,Vector2.one*.6f,new Color(.95f,.8f,.4f,.1f),39,0);
            Ink.Oval(t,"Seed",Vector2.zero,new Vector2(.22f,.3f),Ink.Gold,40,.04f);
            Ink.Leaf(t,new Vector2(0,.2f),.35f,-35,Ink.Mint,42);
            t.gameObject.AddComponent<LightSeed>();
        }
        static void SpawnEnemy(MossGame game,Vector2 p,bool boss,float radius)
        {
            var t=Ink.Group(boss?"Briar Guardian":"Bramble beetle",game.transform,p);
            var e=t.gameObject.AddComponent<MossEnemy>(); e.Setup(boss,radius); game.Enemies.Add(e); if(boss) game.Boss=e;
        }
    }
    public sealed class ForestParallax:MonoBehaviour
    {
        public float Factor; Vector3 initial;
        void Start() {initial=transform.position;}
        void LateUpdate() {if(Camera.main) transform.position=initial+new Vector3(Camera.main.transform.position.x*Factor,0,0);}
    }
    public sealed class ForestFloat:MonoBehaviour
    {
        public float Phase; Vector3 initial;
        void Start() {initial=transform.localPosition;}
        void Update() { transform.localPosition=initial+new Vector3(Mathf.Sin(Time.time*.5f+Phase)*.35f,Mathf.Sin(Time.time+Phase)*.18f,0); }
    }
    public sealed class LightSeed:MonoBehaviour
    {
        Vector3 initial;
        void Start(){initial=transform.position;}
        void Update()
        {
            var g=MossGame.Instance; transform.position=initial+Vector3.up*Mathf.Sin(Time.time*2.4f)*.12f;
            if(g.State==RunState.Playing && Vector2.Distance(g.Hero.transform.position,transform.position)<.85f)
            { g.Seeds++; g.Burst(transform.position,Ink.Gold,20); g.Sound.Play("seed"); g.Toast("LIGHT SEED FOUND  •  "+g.Seeds+" / 3"); Destroy(gameObject); }
        }
    }
}
