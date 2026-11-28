using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using UnityEngine.Rendering.Universal;

namespace Mosslight
{
    public enum RunState { Title, Playing, Paused, Lost, Won }
    public sealed class MossGame : MonoBehaviour
    {
        public static MossGame Instance {get;private set;}
        public RunState State {get;private set;}=RunState.Title;
        public MossHero Hero {get;private set;}
        public MossAudio Sound {get;private set;}
        public MossEnemy Boss;
        public readonly List<MossEnemy> Enemies=new List<MossEnemy>();
        public int Seeds, Spores;
        public bool BossDefeated;
        public Vector2 Checkpoint;
        public string Message {get;private set;}
        public float MessageUntil {get;private set;}
        public float PlayTime {get;private set;}
        Transform cameraTarget;
        CinemachineImpulseSource impulse;
        void Awake()
        {
            Instance=this; Time.timeScale=1; Application.targetFrameRate=120;
            Sound=gameObject.AddComponent<MossAudio>();
            MossWorld.Build(this);
            Hero=Ink.Group("Sprig • leaf knight",transform,new Vector2(0,0)).gameObject.AddComponent<MossHero>();
            var camGo=new GameObject("Mosslight camera",typeof(Camera),typeof(AudioListener),typeof(CinemachineBrain));
            camGo.transform.SetParent(transform); camGo.tag="MainCamera";
            var cam=camGo.GetComponent<Camera>(); cam.orthographic=true; cam.orthographicSize=5.6f;
            camGo.AddComponent<UniversalAdditionalCameraData>();
            cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=Ink.Hex("203C4B"); cam.transform.position=new Vector3(5,2.8f,-10);
            cameraTarget=Ink.Group("Camera focus",transform,new Vector2(5,2.8f));
            var rig=Ink.Group("Grove camera rig",transform,Vector2.zero).gameObject.AddComponent<CinemachineCamera>();
            rig.Follow=cameraTarget; rig.Lens.OrthographicSize=5.6f; rig.Lens.ModeOverride=LensSettings.OverrideModes.Orthographic;
            var composer=rig.gameObject.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance=10; composer.Damping=new Vector3(.25f,.18f,0);
            rig.gameObject.AddComponent<CinemachineImpulseListener>();
            impulse=gameObject.AddComponent<CinemachineImpulseSource>();
            impulse.ImpulseDefinition.ImpulseDuration=.15f;
            gameObject.AddComponent<MossHUD>();
            SetState(RunState.Title);
        }
        void Update()
        {
            var k=Keyboard.current; var pad=Gamepad.current;
            bool confirm=(k!=null&&k.enterKey.wasPressedThisFrame)||(pad!=null&&pad.startButton.wasPressedThisFrame);
            bool escape=(k!=null&&k.escapeKey.wasPressedThisFrame);
            if(State==RunState.Title&&confirm) Begin();
            else if((State==RunState.Lost||State==RunState.Won)&&confirm) Restart(State==RunState.Lost);
            else if(State==RunState.Playing&&(escape||confirm)) SetState(RunState.Paused);
            else if(State==RunState.Paused&&(escape||confirm)) SetState(RunState.Playing);
            if(State!=RunState.Playing) return;
            PlayTime+=Time.deltaTime;
            if(Hero.transform.position.x>86)
            {
                if(Seeds==3&&BossDefeated) { Sound.Play("win"); SetState(RunState.Won); }
                else Toast(Seeds<3?"The gate needs all three light seeds.":"Defeat the Briar Guardian to open the gate.");
            }
        }
        void LateUpdate()
        {
            if(!Hero) return;
            float x=State==RunState.Title?5+Mathf.Sin(Time.unscaledTime*.15f)*.5f:Mathf.Clamp(Hero.transform.position.x+Hero.Facing*1.5f,3,85);
            cameraTarget.position=new Vector3(x,Mathf.Clamp(Hero.transform.position.y+2.2f,2.4f,5.5f),0);
        }
        public void Begin() { SetState(RunState.Playing); Toast("Find 3 light seeds. Free the grove from the Briar Guardian."); Sound.Play("seed"); }
        public void SetState(RunState state)
        {
            State=state; Time.timeScale=state==RunState.Playing?1:0;
            if(Sound) Sound.Ducked=state!=RunState.Playing;
        }
        public void Restart(bool checkpoint)
        {
            if(checkpoint)
            {
                Hero.transform.position=Checkpoint; Hero.Body.linearVelocity=Vector2.zero; Hero.Heal();
                SetState(RunState.Playing); Toast("A little light goes a long way. Try again.");
            }
            else { Time.timeScale=1; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
        }
        public void ToTitle() { Time.timeScale=1; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
        public void Interact()
        {
            foreach(float x in new[]{3f,49f})
                if(Mathf.Abs(Hero.transform.position.x-x)<2.5f && Hero.Grounded)
                { Checkpoint=new Vector2(x,-.3f); Hero.Heal(); Sound.Play("seed"); Burst(Hero.transform.position,Ink.Mint,20); Toast("LANTERN LIT  •  Health restored & checkpoint set"); return; }
            Toast("Rest beside a lantern with E / Y to restore health.");
        }
        public void Toast(string message) { Message=message; MessageUntil=Time.unscaledTime+4; }
        public void Impact(float strength) { impulse.GenerateImpulseWithVelocity(new Vector3(strength,strength*.5f,0)); }
        public void Burst(Vector3 position,Color color,int count)
        {
            for(int i=0;i<count;i++)
            {
                var t=Ink.Group("Leaf mote",transform,position);
                Ink.Oval(t,"Mote",Vector2.zero,Vector2.one*Random.Range(.025f,.075f),color,75,0);
                var fx=t.gameObject.AddComponent<MossMote>(); fx.Velocity=Random.insideUnitCircle*4+Vector2.up*2;
            }
        }
        void OnDestroy() {Time.timeScale=1; if(Instance==this) Instance=null;}
    }
    public sealed class MossMote:MonoBehaviour
    {
        public Vector2 Velocity; float life=.55f;
        void Update() { life-=Time.deltaTime; Velocity+=Vector2.down*Time.deltaTime*8; transform.position+=(Vector3)Velocity*Time.deltaTime; transform.localScale=Vector3.one*Mathf.Max(0,life/.55f); if(life<=0) Destroy(gameObject); }
    }
}
