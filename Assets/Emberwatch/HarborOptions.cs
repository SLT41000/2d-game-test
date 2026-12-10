using System.Collections.Generic;
using UnityEngine;

public sealed class HarborOptions {
 readonly string prefix;
 public bool Thai {get; private set;}
 public bool Guides {get; private set;}
 public float Volume {get; private set;}
 public HarborOptions(string prefix){this.prefix=prefix; Thai=PlayerPrefs.GetInt(prefix+"th",Application.systemLanguage==SystemLanguage.Thai?1:0)!=0; Volume=Mathf.Clamp01(PlayerPrefs.GetFloat(prefix+"volume",1)); Guides=PlayerPrefs.GetInt(prefix+"guides",1)!=0;}
 public void Set(bool thai,float volume,bool guides){Thai=thai;Volume=Mathf.Clamp01(volume);Guides=guides;PlayerPrefs.SetInt(prefix+"th",thai?1:0);PlayerPrefs.SetFloat(prefix+"volume",Volume);PlayerPrefs.SetInt(prefix+"guides",guides?1:0);PlayerPrefs.Save();}
 static readonly Dictionary<string,string> th=new(){
 {"LIFE","ชีวิต"},{"EMBERS","ถ่านไฟ"},{"THE  ASHEN  CAUSEWAY","ทางหินเถ้าถ่าน"},{"Gather three embers and relight the lighthouse.","เก็บถ่านไฟสามก้อน แล้วจุดประภาคารอีกครั้ง"},{"BEGIN CROSSING","เริ่มเดินทาง"},{"Paused","พักเกม"},{"Beacon restored","ประภาคารสว่างแล้ว"},{"The light faded","แสงไฟดับลง"},{"Your crossing will resume here.","เดินทางต่อจากจุดที่พักไว้"},{"Three embers returned in {0:0.0} seconds.","นำถ่านไฟกลับมาครบใน {0:0.0} วินาที"},{"The sea has claimed your last light.","แสงสุดท้ายลับหายไปกับทะเล"},{"RESUME","เล่นต่อ"},{"CROSS AGAIN","เริ่มใหม่"},{"A / D   Move       Space   Jump       J   Strike       Esc   Pause","A / D  เดิน     Space  กระโดด     J  ฟัน     Esc  พัก"},{"Ember recovered  /  Checkpoint lit","เก็บถ่านไฟแล้ว · จุดเช็กพอยต์ติดแล้ว"},{"The beacon needs all three embers","ต้องมีถ่านไฟครบสามก้อนจึงจะจุดประภาคารได้"},{"Returned to the last light","กลับมาที่ไฟดวงล่าสุด"},{"Settings","ตั้งค่า"},{"Sound volume","ระดับเสียง"},{"Movement tips","คำแนะนำการเดินและกระโดด"},{"On","เปิด"},{"Off","ปิด"},{"Back","กลับ"}
 };
 static readonly Dictionary<string,string> en=new(){
 {"[ E ]  คุยกับยายพุด","[ E ]  Talk to Grandma Pud"},{"ได้ยินไหมริน? ระฆังเสียงแหบนั่นเรือตาเอ็ง","Hear that, Rin? That hoarse bell is your grandpa’s boat."},{"เสียงคนอื่นยังมาไม่ครบ อย่าเพิ่งตอบไฟแทนเขา","Not all the bells have sounded. Don’t answer the light for them yet."}
 };
 public string T(string key)=>(Thai?th:en).TryGetValue(key,out var s)?s:key;
 Font font; public Font Font => font ? font : (font=UnityEngine.Font.CreateDynamicFontFromOSFont(new[]{"Thonburi","Tahoma","Noto Sans Thai","Arial"},20));
}
