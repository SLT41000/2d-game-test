using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Mosslight
{
    public sealed class MossHUD:MonoBehaviour
    {
        RectTransform canvas,menu,hud;
        TextMeshProUGUI title,subtitle,primaryLabel,seedText,sporeText,toast,region,elapsed;
        Image[] hearts=new Image[5]; Image dash,bossFill;
        GameObject bossPanel;
        Button primary,secondary;
        RunState previous=(RunState)(-1);
        CanvasGroup menuGroup;
        RectTransform musicSlider,sfxSlider;
        void Start()
        {
            var go=new GameObject("Mosslight interface",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            go.transform.SetParent(transform,false); canvas=go.GetComponent<RectTransform>();
            var c=go.GetComponent<Canvas>(); c.renderMode=RenderMode.ScreenSpaceCamera; c.worldCamera=Camera.main; c.planeDistance=1; c.sortingOrder=200;
            var scaler=go.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1280,720); scaler.matchWidthOrHeight=.5f;
            var es=new GameObject("UI input",typeof(EventSystem),typeof(InputSystemUIInputModule)); es.transform.SetParent(transform);
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            hud=Rect("Adventure HUD",canvas,new Vector2(0,0),new Vector2(1280,720),new Vector2(.5f,.5f));
            Panel(hud,new Vector2(-445,285),new Vector2(330,104),Alpha(Ink.Dark,.9f));
            Label(hud,"M O S S L I G H T",new Vector2(-447,315),new Vector2(286,24),19,Ink.Mint);
            for(int i=0;i<5;i++)
            {
                hearts[i]=Panel(hud,new Vector2(-575+i*32,275),new Vector2(18,18),Ink.Cream);
                hearts[i].rectTransform.localRotation=Quaternion.Euler(0,0,45);
            }
            Panel(hud,new Vector2(-366,275),new Vector2(69,5),Ink.Blue);
            dash=Panel(hud,new Vector2(-366,275),new Vector2(69,5),Ink.Mint);
            Label(hud,"DASH",new Vector2(-366,294),new Vector2(70,16),10,Ink.Mint,TextAlignmentOptions.Center);
            Panel(hud,new Vector2(459,294),new Vector2(300,85),Alpha(Ink.Dark,.9f));
            seedText=Label(hud,"LIGHT SEEDS   0 / 3",new Vector2(463,307),new Vector2(255,25),20,Ink.Gold,TextAlignmentOptions.Right);
            sporeText=Label(hud,"",new Vector2(463,276),new Vector2(255,20),13,Ink.Mint,TextAlignmentOptions.Right);
            region=Label(hud,"01   /   THE LANTERN GROVE",new Vector2(0,310),new Vector2(460,24),13,Ink.Cream,TextAlignmentOptions.Center);
            Panel(hud,new Vector2(0,-329),new Vector2(1216,35),Alpha(Ink.Dark,.87f));
            Label(hud,"A D  MOVE     SPACE  JUMP     J / CLICK  SLASH     SHIFT  DASH     E  REST     ESC  PAUSE",new Vector2(0,-329),new Vector2(1170,30),13,Ink.Cream,TextAlignmentOptions.Center);
            toast=Label(hud,"",new Vector2(0,-259),new Vector2(1130,38),19,Ink.Gold,TextAlignmentOptions.Center);
            bossPanel=Rect("Guardian health",hud,new Vector2(0,-207),new Vector2(480,55)).gameObject;
            Label(bossPanel.transform,"B R I A R   G U A R D I A N",new Vector2(0,15),new Vector2(480,25),14,Ink.Cream,TextAlignmentOptions.Center);
            Panel(bossPanel.transform,new Vector2(0,-12),new Vector2(480,8),Ink.Dark);
            bossFill=Panel(bossPanel.transform,new Vector2(0,-12),new Vector2(480,6),Ink.Coral);
            menu=Rect("Story menu",canvas,Vector2.zero,new Vector2(1280,720));
            menuGroup=menu.gameObject.AddComponent<CanvasGroup>();
            Panel(menu,Vector2.zero,new Vector2(4000,2200),Alpha(Ink.Dark,.53f));
            Panel(menu,new Vector2(-340,0),new Vector2(600,900),Alpha(Ink.Dark,.94f));
            Panel(menu,new Vector2(-30,0),new Vector2(2,570),Alpha(Ink.Mint,.35f));
            Label(menu,"A LITTLE LIGHT. A GREAT ADVENTURE.",new Vector2(-335,248),new Vector2(490,24),12,Ink.Mint);
            title=Label(menu,"Mosslight",new Vector2(-335,177),new Vector2(510,110),77,Ink.Cream);
            title.fontStyle=FontStyles.Bold;
            subtitle=Label(menu,"Beneath the sleeping trees,\na small guardian carries the dawn.",new Vector2(-335,78),new Vector2(490,80),21,Ink.Mint);
            primary=MakeButton(menu,"Enter the grove",new Vector2(-335,-20),()=>Primary()); primaryLabel=primary.GetComponentInChildren<TextMeshProUGUI>();
            secondary=MakeButton(menu,"Return to title",new Vector2(-335,-82),()=>MossGame.Instance.ToTitle());
            musicSlider=MakeSlider(menu,"MUSIC",new Vector2(-335,-162),MossGame.Instance.Sound.MusicVolume,v=>{ MossGame.Instance.Sound.MusicVolume=v; MossGame.Instance.Sound.Save(); });
            sfxSlider=MakeSlider(menu,"SOUND",new Vector2(-335,-209),MossGame.Instance.Sound.SfxVolume,v=>{ MossGame.Instance.Sound.SfxVolume=v; MossGame.Instance.Sound.Save(); });
            elapsed=Label(menu,"",new Vector2(-335,-285),new Vector2(490,55),13,Ink.Mint);
            Label(menu,"THE LANTERN GROVE",new Vector2(310,-240),new Vector2(530,40),22,Ink.Cream,TextAlignmentOptions.Center);
            Label(menu,"An original storybook action adventure",new Vector2(310,-275),new Vector2(530,30),14,Ink.Mint,TextAlignmentOptions.Center);
        }
        void Update()
        {
            if(!canvas) return; var g=MossGame.Instance;
            if(previous!=g.State)
            {
                previous=g.State; bool open=g.State!=RunState.Playing;
                menu.gameObject.SetActive(open); hud.gameObject.SetActive(!open); menuGroup.alpha=0;
                if(open)
                {
                    bool start=g.State==RunState.Title, pause=g.State==RunState.Paused, won=g.State==RunState.Won;
                    title.text=start?"Mosslight":pause?"A quiet\nmoment":won?"Dawn\nreturns.":"Light\nlingers.";
                    title.fontSize=start?77:58;
                    subtitle.text=start?"Beneath the sleeping trees,\na small guardian carries the dawn.":pause?"Take a breath.\nThe grove will wait for you.":won?"The Briar Guardian sleeps.\nYour little light has saved the grove.":"Even the smallest light can rise again.\nReturn to your last lantern.";
                    primaryLabel.text=start?"Enter the grove   →":pause?"Continue   →":won?"Play again   →":"Try again   →";
                    secondary.gameObject.SetActive(!start);
                    elapsed.text=start?"ENTER to begin  •  Keyboard + controller\nFind 3 light seeds. Defeat the guardian.":$"{g.Seeds} / 3 LIGHT SEEDS   •   {g.Spores} SPORES   •   {g.PlayTime/60:0}:{g.PlayTime%60:00}";
                    EventSystem.current.SetSelectedGameObject(primary.gameObject);
                }
            }
            menuGroup.alpha=Mathf.MoveTowards(menuGroup.alpha,1,Time.unscaledDeltaTime*5);
            for(int i=0;i<5;i++) hearts[i].color=i<g.Hero.Health?Ink.Cream:Ink.Blue;
            dash.rectTransform.sizeDelta=new Vector2(69*g.Hero.DashReady,5);
            seedText.text="LIGHT SEEDS   "+g.Seeds+" / 3"; sporeText.text=g.Spores+" SPORES  /  "+(g.BossDefeated?"GATE AWAKENED":"FREE THE GROVE");
            region.text=g.Hero.transform.position.x>65?"03   /   THE BRIAR SANCTUM":g.Hero.transform.position.x>25?"02   /   WHISPERING RUINS":"01   /   THE LANTERN GROVE";
            toast.text=Time.unscaledTime<g.MessageUntil?g.Message:"";
            bossPanel.SetActive(g.Boss&&g.Boss.Engaged&&!g.Boss.Dead&&g.Hero.transform.position.x>65);
            if(g.Boss) bossFill.rectTransform.sizeDelta=new Vector2(Mathf.Lerp(bossFill.rectTransform.sizeDelta.x,480*g.Boss.Health/(float)g.Boss.MaxHealth,Time.unscaledDeltaTime*10),6);
        }
        void Primary()
        {
            var g=MossGame.Instance; g.Sound.Play("click");
            if(g.State==RunState.Title) g.Begin(); else if(g.State==RunState.Paused) g.SetState(RunState.Playing); else if(g.State==RunState.Lost||g.State==RunState.Won) g.Restart(g.State==RunState.Lost);
        }
        static Color Alpha(Color c,float a) {c.a=a;return c;}
        static RectTransform Rect(string name,Transform parent,Vector2 pos,Vector2 size,Vector2? anchor=null)
        {
            var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>(); t.SetParent(parent,false);
            t.anchorMin=t.anchorMax=anchor??new Vector2(.5f,.5f); t.pivot=new Vector2(.5f,.5f); t.anchoredPosition=pos; t.sizeDelta=size; return t;
        }
        static Image Panel(Transform p,Vector2 pos,Vector2 size,Color color)
        {var t=Rect("Panel",p,pos,size);var image=t.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return image;}
        static TextMeshProUGUI Label(Transform p,string text,Vector2 pos,Vector2 size,int fontSize,Color color,TextAlignmentOptions alignment=TextAlignmentOptions.Left)
        {
            var t=Rect(text,p,pos,size); var label=t.gameObject.AddComponent<TextMeshProUGUI>(); label.text=text;
            label.fontSize=fontSize; label.color=color; label.alignment=alignment; label.raycastTarget=false; label.textWrappingMode=TextWrappingModes.Normal;return label;
        }
        static Button MakeButton(Transform p,string text,Vector2 pos,UnityEngine.Events.UnityAction action)
        {
            var bg=Panel(p,pos,new Vector2(490,50),Ink.Mint); bg.raycastTarget=true;
            var b=bg.gameObject.AddComponent<Button>(); b.targetGraphic=bg;
            var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=Ink.Cream;colors.selectedColor=Ink.Cream;colors.pressedColor=Ink.Gold;b.colors=colors;
            Label(bg.transform,text,Vector2.zero,new Vector2(450,44),20,Ink.Dark);
            b.onClick.AddListener(action);return b;
        }
        static RectTransform MakeSlider(Transform p,string label,Vector2 pos,float value,UnityEngine.Events.UnityAction<float> change)
        {
            var root=Rect(label,p,pos,new Vector2(490,32)); Label(root,label,new Vector2(-196,0),new Vector2(96,25),12,Ink.Mint);
            var track=Panel(root,new Vector2(55,0),new Vector2(370,6),Ink.Blue);
            var fill=Panel(track.transform,Vector2.zero,new Vector2(370,6),Ink.Mint);
            fill.rectTransform.anchorMin=Vector2.zero; fill.rectTransform.anchorMax=Vector2.one; fill.rectTransform.sizeDelta=Vector2.zero;
            var handle=Panel(track.transform,Vector2.zero,new Vector2(15,20),Ink.Cream);handle.raycastTarget=true;
            var slider=track.gameObject.AddComponent<Slider>(); slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.value=value;slider.onValueChanged.AddListener(change);
            return root;
        }
    }
}
