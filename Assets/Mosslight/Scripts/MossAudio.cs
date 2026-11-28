using System.Collections.Generic;
using UnityEngine;

namespace Mosslight
{
    public sealed class MossAudio:MonoBehaviour
    {
        public float MusicVolume=.3f, SfxVolume=.65f;
        public bool Ducked;
        AudioSource music,sfx;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        void Awake()
        {
            music=gameObject.AddComponent<AudioSource>(); sfx=gameObject.AddComponent<AudioSource>();
            music.loop=true; music.playOnAwake=false; sfx.playOnAwake=false;
            MusicVolume=PlayerPrefs.GetFloat("Mosslight.Music",.3f); SfxVolume=PlayerPrefs.GetFloat("Mosslight.Sfx",.65f);
            foreach(var key in new[]{"jump","dash","slash","hit","hurt","seed","win","click"}) clips[key]=Make(key);
            music.clip=Make("music"); music.Play();
        }
        void Update(){ music.volume=MusicVolume*(Ducked?.45f:1); sfx.volume=SfxVolume; }
        public void Play(string name) {if(clips.TryGetValue(name,out var c)) sfx.PlayOneShot(c);}
        public void Save(){PlayerPrefs.SetFloat("Mosslight.Music",MusicVolume);PlayerPrefs.SetFloat("Mosslight.Sfx",SfxVolume);PlayerPrefs.Save();}
        AudioClip Make(string key)
        {
            const int rate=22050;
            float duration=key=="music"?16:key=="win"?.75f:key=="seed"?.35f:.16f;
            var data=new float[(int)(rate*duration)]; var rng=new System.Random(12);
            float[] melody={523.25f,659.25f,783.99f,987.77f,783.99f,659.25f,587.33f,440};
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)rate, u=t/duration, sample;
                if(key=="music")
                {
                    float local=t%2; float freq=melody[(int)(t/2)%melody.Length];
                    sample=Mathf.Sin(2*Mathf.PI*freq*local)*Mathf.Exp(-local*2)*.13f;
                    sample+=Mathf.Sin(2*Mathf.PI*130.8125f*t)*.035f+Mathf.Sin(2*Mathf.PI*196*t)*.022f;
                    sample*=Mathf.Min(1,t/.08f,(duration-t)/.08f);
                }
                else
                {
                    float f=key=="seed"?880+u*440:key=="jump"?280+u*500:key=="hurt"?150-u*90:key=="hit"?220-u*120:600-u*350;
                    if(key=="win") f=melody[Mathf.Min(3,(int)(u*4))];
                    sample=Mathf.Sin(2*Mathf.PI*f*t)*.4f;
                    if(key=="slash"||key=="dash"||key=="hit"||key=="click") sample=sample*.2f+((float)rng.NextDouble()*2-1)*.25f;
                    sample*=Mathf.Pow(1-u,2)*Mathf.Min(1,t/.005f);
                }
                data[i]=sample;
            }
            var clip=AudioClip.Create("Mosslight "+key,data.Length,1,rate,false); clip.SetData(data,0); return clip;
        }
        void OnDestroy(){foreach(var c in clips.Values) Destroy(c); if(music&&music.clip) Destroy(music.clip);}
    }
}
