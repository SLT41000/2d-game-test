using UnityEditor;
using UnityEngine;
using System;
public static class OptionsCheck {
 public static void Run(){
  var t=typeof(EmberwatchGame).Assembly.GetType("HarborOptions");
  if(t==null)throw new Exception("Options unavailable");
  string prefix="check."+Guid.NewGuid()+".";
  object New()=>Activator.CreateInstance(t,prefix);
  void Set(object a,bool th,float vol,bool guides)=>t.GetMethod("Set").Invoke(a,new object[]{th,vol,guides});
  string Translate(object a,string key)=>(string)t.GetMethod("T").Invoke(a,new object[]{key});
  try {Set(New(),true,.3f,false);var b=New();
   if(!(bool)t.GetProperty("Thai").GetValue(b) || Mathf.Abs((float)t.GetProperty("Volume").GetValue(b)-.3f)>.001f || (bool)t.GetProperty("Guides").GetValue(b) || Translate(b,"Paused")!="พักเกม")throw new Exception("Options did not persist");
   Set(b,false,1f,true); if(Translate(b,"Paused")!="Paused" || Translate(b,"[ E ]  คุยกับยายพุด")=="[ E ]  คุยกับยายพุด")throw new Exception("English translation missing");
   var layout=typeof(EmberwatchHUD).GetMethod("SettingsPanel");
   if(layout==null)throw new Exception("No responsive settings layout");
   foreach(var size in new[]{new Vector2Int(360,640),new Vector2Int(780,450)}) {
    object[] args={size.x,size.y,0f}; Rect r=(Rect)layout.Invoke(null,args); float scale=(float)args[2];
    if(size.y>size.x && (r.width*scale<.9f*size.x || 18*scale<16 || r.xMax*scale>size.x))throw new Exception("Portrait panel or controls too small");
    if(size.x>size.y && (r!=new Rect(28,103,460,244)||scale!=1))throw new Exception("Landscape layout changed");
    Debug.Log($"SETTINGS {size}: panel={r.width*scale}px control={18*scale}px heading={24*scale}px");
   }
   Debug.Log("OPTIONS PASS: language, volume, guides, persisted reload");
  }finally{foreach(string k in new[]{"th","volume","guides"})PlayerPrefs.DeleteKey(prefix+k);PlayerPrefs.Save();}
 }
}
