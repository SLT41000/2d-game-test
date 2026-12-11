using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch entry point: -executeMethod OpeningCheck.Run (without -quit).
[InitializeOnLoad]
public static class OpeningCheck {
    const string Key="Emberwatch.OpeningCheck";
    static int phase, frames, trial;
    static readonly float[] aspects={16f/9,9f/16};
    static player p; static EmberwatchGame game; static Camera cam;
    static Rigidbody2D body;
    static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
    static OpeningCheck(){EditorApplication.update+=Tick;}
    public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");SessionState.SetBool(Key,true);EditorApplication.EnterPlaymode();}
    static void Tick(){if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||!Application.isPlaying)return;
        try {
            if(++frames>20000)throw new Exception("opening timed out at phase "+phase+" pos="+p.transform.position+" vx="+body.linearVelocityX);
            if(phase==0){game=UnityEngine.Object.FindFirstObjectByType<EmberwatchGame>(); if(!game||Time.timeScale!=0)return;
                p=UnityEngine.Object.FindFirstObjectByType<player>();body=p.GetComponent<Rigidbody2D>();cam=game.GetComponent<Camera>();phase++;}
            if(phase==1){Time.captureFramerate=60;game.GetType().GetMethod("Primary",flags).Invoke(game,null);cam.aspect=aspects[trial];p.PlaceAt(new Vector2(4.5f,1.42f)); phase++;return;}
            var level=(CausewayView)game.GetType().GetField("level",flags).GetValue(game);
            if(phase==2){if(Time.timeSinceLevelLoad<.4f||Math.Abs(body.linearVelocityY)>.05f)return;
                Need(GameObject.Find("story-wharves"),"Missing harbor story layer");
                Need(GameObject.Find("story-reeds"),"Missing foreground layer");
                Need(!GameObject.Find("story-lamp"),"Fleet must start dark");
                Need(level.map.embers[0].x==14,"Ember not in landing lane");
                Need(GameObject.Find("Grandma Pud"),"grandma missing from harbor");
                Need(!GameObject.Find("Tueng"),"crab appeared before first light or survived restart");
                var patrol = level.map.guards[0];
                float patrolRight = patrol.x + patrol.range + level.guards[0].GetComponent<SpriteRenderer>().bounds.extents.x;
                var platform = GameObject.Find("quay2").GetComponent<BoxCollider2D>().bounds;
                bool clearBanner = false;
                foreach (var art in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                    if (art.name == "banner" && art.bounds.min.x > patrolRight && art.bounds.max.x < platform.max.x - .5f) clearBanner = true;
                Need(clearBanner,"landing banner must clear the entire patrol and the far lip");
                var quay = GameObject.Find("quay1");
                var rock = quay.GetComponent<SpriteRenderer>();
                var floor = quay.GetComponent<BoxCollider2D>();
                Need(Mathf.Approximately(rock.sprite.rect.width / rock.sprite.pixelsPerUnit, floor.size.x),"quay1 artwork needs native-width extension");
                Need(Mathf.Approximately(rock.bounds.min.x,floor.bounds.min.x) && Mathf.Approximately(rock.bounds.max.x,floor.bounds.max.x),"ledge bounds mismatch");
                foreach(float x in new[]{3.5f,7f,9f,14.75f}){float vx=cam.WorldToViewportPoint(new Vector3(x,2,0)).x;Need(vx>0&&vx<1,"Offscreen at "+x);}
                p.PlaceAt(new Vector2(trial==0?4.5f:6f,p.transform.position.y)); phase++;return;}
            if(phase==3){if(Math.Abs(body.linearVelocityY)>.05f)return;
                // Feed the same buffered input that Update normally receives from the keyboard.
                p.GetType().GetField("jumpPressed",flags).SetValue(p,Time.time);
                phase++;}
            if(phase==4){p.GetType().GetField("horizontal",flags).SetValue(p,1f);
                if(p.transform.position.x<9)return;
                if(body.linearVelocityY<-.05f||body.linearVelocityY>.05f)return;
                Need(p.transform.position.y>0&&p.transform.position.x<17,"missed landing");
                if(level.embers[0].gameObject.activeSelf)return;
                var crab=GameObject.Find("Tueng");
                Need(!GameObject.Find("story-lamp"),"Boat answered before checkpoint delay");
                Need(crab && !crab.GetComponentInChildren<Collider2D>(),"checkpoint crab missing or blocks player");
                Debug.Log("OPENING landing/pickup x="+p.transform.position.x+" aspect="+cam.aspect);
                p.PlaceAt(new Vector2(8,-6));phase++;return;}
            if(phase==5){if(p.transform.position.y<0)return;
                Need(Math.Abs(p.transform.position.x-14)<.6f,"wrong checkpoint");Need(GameObject.Find("Opening checkpoint light"),"checkpoint unlit");
                Need(GameObject.Find("Tueng").GetComponentInChildren<SpriteRenderer>().sprite.name=="crab-sleep","crab not sleeping at checkpoint");
                phase++;return;}
            if(phase==6){if((float)game.GetType().GetField("immunity",flags).GetValue(game)>0)return;
                Need(GameObject.Find("story-lamp") && !GameObject.Find("Boat reflection"),"Boat should settle after reply");
                p.GetType().GetField("horizontal",flags).SetValue(p,1f);
                if(body.position.x<16)return;
                Debug.Log("SECOND takeoff x="+body.position.x);
                string capture=Environment.GetEnvironmentVariable("EMBER_PORTRAIT_PNG");
                if(trial==1 && !string.IsNullOrEmpty(capture)) CapturePortrait(capture);
                p.GetType().GetField("jumpPressed",flags).SetValue(p,Time.time);phase++;return;}
            if(phase==7){Need((int)game.GetType().GetField("lives",flags).GetValue(game)==2,"lost life crossing second gap");
                p.GetType().GetField("horizontal",flags).SetValue(p,1f);
                var next = GameObject.Find("quay2").GetComponent<BoxCollider2D>();
                if(!p.GetComponent<Collider2D>().IsTouching(next))return;
                Need(body.position.x<next.bounds.max.x,"overshot second landing");
                Debug.Log("SECOND grounded x="+body.position.x+" aspect="+cam.aspect);
                if(++trial<2){phase=1;frames=0;return;}Debug.Log("OPENING PASS");Finish(0);}
        } catch(Exception e){Debug.LogError(e);Finish(1);}}
    static void CapturePortrait(string path){
        var previous=cam.targetTexture; var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(540,960,24); var pixels=new Texture2D(540,960,TextureFormat.RGB24,false);
        try{cam.targetTexture=rt; cam.Render(); RenderTexture.active=rt;
            pixels.ReadPixels(new Rect(0,0,540,960),0,0); pixels.Apply();
            System.IO.File.WriteAllBytes(path,pixels.EncodeToPNG());
        } finally{cam.targetTexture=previous; RenderTexture.active=active; RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.DestroyImmediate(pixels);}
    }
    static void Finish(int code){SessionState.SetBool(Key,false);EditorApplication.Exit(code);}
}
