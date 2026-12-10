using System;
using UnityEngine;

public class EmberwatchHUD
{
    private readonly Texture2D wordmark = Resources.Load<Texture2D>("Emberwatch/wordmark");
    private readonly Color ink = new Color32(29, 29, 50, 245);
    private readonly Color gold = new Color32(255, 204, 138, 255);
    private readonly Color paper = new Color32(255, 236, 206, 255);
    private GUIStyle text;
    readonly Texture2D heart=Resources.Load<Texture2D>("Emberwatch/hud-heart"), ember=Resources.Load<Texture2D>("Emberwatch/hud-ember");
    GUIStyle digits;
    void PortraitCounters(int lives,int count,int total){
        var prev=GUI.matrix;
        float scale=Mathf.Max(1,Screen.width/360f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        Box(new Rect(8,8,146,32),ink);
        digits??=new GUIStyle(GUI.skin.label){font=opts.Font,fontSize=18,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,wordWrap=false,padding=new RectOffset()};
        digits.normal.textColor=paper;
        GUI.DrawTexture(new Rect(14,16,16,16),heart);
        GUI.Label(new Rect(34,8,42,32),$"{lives}/3",digits);
        GUI.DrawTexture(new Rect(82,16,16,16),ember);
        GUI.Label(new Rect(102,8,46,32),$"{count}/{total}",digits);
        GUI.matrix=prev;
    }
    private readonly HarborOptions opts;
    public bool OptionsOpen {get; set;}
    public EmberwatchHUD(HarborOptions opts){this.opts=opts;}
    string T(string key)=>opts.T(key);
    readonly System.Collections.Generic.Dictionary<string,Texture2D> shaped = new();
    void Caption(Rect r,string key,bool center=false) {
        if (!shaped.TryGetValue(key,out var tex)) shaped[key]=tex=Resources.Load<Texture2D>("Emberwatch/SettingsText/"+key);
        float w=tex.width*.5f,h=tex.height*.5f;
        GUI.DrawTexture(new Rect(center?r.center.x-w/2:r.x,r.center.y-h/2,w,h),tex);
    }
    private void Box(Rect area, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void Label(Rect area, string value, int size, Color color, bool bold = false)
    {
        text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, padding = new RectOffset() };
        text.fontSize = size;
        text.font = opts.Font;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.normal.textColor = color;
        GUI.Label(area, T(value), text);
    }

    public static Rect SettingsPanel(int width,int height,out float scale)
    {
        if (height > width) {
            scale = Mathf.Max(1f,width/360f);
            return new Rect(12,(height/scale-244)/2,width/scale-24,244);
        }
        scale = Mathf.Min(width/780f,height/450f);
        return new Rect(28,(height/scale-244)/2,460,244);
    }

    public void Draw(EmberwatchGame.ScreenState state, int lives, int count, int total, float time, string hint, Action primary)
    {
        float scale = Mathf.Min(Screen.width / 780f, Screen.height / 450f);
        float height = Screen.height / scale;
        var oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (OptionsOpen)
        {
            Rect panel = SettingsPanel(Screen.width,Screen.height,out float uiScale);
            GUI.matrix = Matrix4x4.Scale(new Vector3(uiScale,uiScale,1));
            float y=panel.y, left=panel.x+22, inner=panel.width-50;
            Box(panel,ink);
            var title=new Rect(left,y+8,inner,36);
            if(opts.Thai)Caption(title,"title"); else Label(title,"Settings",24,paper,true);
            var style=new GUIStyle(GUI.skin.button){font=opts.Font,fontSize=18};
            var lang=new Rect(left,y+50,inner,35);
            if(GUI.Button(lang,GUIContent.none,style))opts.Set(!opts.Thai,opts.Volume,opts.Guides);
            Caption(lang,opts.Thai?"lang-th":"lang-en",true);
            var volume=new Rect(left,y+90,inner,32);
            if(opts.Thai)Caption(volume,"sound"); else Label(volume,"Sound volume",18,paper);
            Label(new Rect(left+inner-60,volume.y,60,32),Mathf.RoundToInt(opts.Volume*100)+"%",18,paper);
            float v=GUI.HorizontalSlider(new Rect(left,y+124,inner,20),opts.Volume,0,1);
            if(!Mathf.Approximately(v,opts.Volume))opts.Set(opts.Thai,v,opts.Guides);
            bool stacked=inner<280;
            var tips=new Rect(left,y+144,inner,34);
            if(opts.Thai)Caption(tips,"tips");else Label(tips,"Movement tips",18,paper);
            var toggle=new Rect(left+inner-60,y+(stacked?190:144),60,34);
            if(GUI.Button(toggle,opts.Thai?"":T(opts.Guides?"On":"Off"),style))opts.Set(opts.Thai,opts.Volume,!opts.Guides);
            if(opts.Thai)Caption(toggle,opts.Guides?"on":"off",true);
            var back=new Rect(left,y+194,120,34);
            if(GUI.Button(back,opts.Thai?"":"Back [Esc]",style))OptionsOpen=false;
            if(opts.Thai)Caption(back,"back",true);
        }
        else if (state == EmberwatchGame.ScreenState.Playing)
        {
            if(Screen.height>Screen.width) PortraitCounters(lives,count,total);
            else {
            Box(new Rect(16, 16, 260, 38), ink);
            Label(new Rect(26, 16, 110, 38), T("LIFE")+"   " + lives + " / 3", 16, paper, true);
            Label(new Rect(140, 16, 125, 38), T("EMBERS")+"   " + count + " / " + total, 16, gold, true);
            }
            if (!string.IsNullOrEmpty(hint))
            {
                Box(new Rect(16, height - 50, 320, 32), ink);
                Label(new Rect(26, height - 50, 300, 32), hint, 16, paper);
            }
        }
        else
        {
            float y = (height - 244) / 2;
            Box(new Rect(28, y, 416, 244), ink);
            Box(new Rect(28, y, 416, 3), gold);
            Label(new Rect(50, y + 17, 370, 22), "THE  ASHEN  CAUSEWAY", 13, gold, true);
            string detail, button;
            if (state == EmberwatchGame.ScreenState.Title)
            {
                GUI.DrawTexture(new Rect(49, y + 49, 369, 48), wordmark, ScaleMode.ScaleToFit);
                detail = "Gather three embers and relight the lighthouse.";
                button = "BEGIN CROSSING";
            }
            else
            {
                bool won = state == EmberwatchGame.ScreenState.Won;
                bool paused = state == EmberwatchGame.ScreenState.Paused;
                Label(new Rect(49, y + 43, 385, 61), paused ? "Paused" : won ? "Beacon restored" : "The light faded", 37, paper, true);
                detail = paused ? "Your crossing will resume here." : won ? string.Format(T("Three embers returned in {0:0.0} seconds."), time) : "The sea has claimed your last light.";
                button = paused ? "RESUME" : "CROSS AGAIN";
            }
            Label(new Rect(50, y + 105, 380, 29), detail, 16, paper);
            var action = new Rect(50, y + 147, 215, 39);
            Box(action, gold);
            Label(new Rect(action.x + 13, action.y, 200, 39), T(button) + "    [ Enter ]", 14, ink, true);
            if (GUI.Button(action, GUIContent.none, GUIStyle.none)) primary();
            var settings=new Rect(276,y+147,148,39);
            if(GUI.Button(settings,T("Settings"),new GUIStyle(GUI.skin.button){font=opts.Font,fontSize=17})) OptionsOpen=true;
            Label(new Rect(50, y + 198, 385, 28), "A / D   Move       Space   Jump       J   Strike       Esc   Pause", 13, paper);
        }
        GUI.matrix = oldMatrix;
    }
}
