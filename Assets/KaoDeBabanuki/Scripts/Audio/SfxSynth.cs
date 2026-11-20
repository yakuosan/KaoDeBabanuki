using System.Collections.Generic;
using UnityEngine;
namespace KaoDeBabanuki.Audio
{
    public sealed class SfxSynth
    {
        readonly AudioSource source,music;
        string musicId;
        float musicVolume=1;
        bool quiet;
        public float MusicVolume {set{musicVolume=value;UpdateMusicVolume();}}
        public bool Quiet {set{quiet=value;UpdateMusicVolume();}}
        void UpdateMusicVolume()=>music.volume=musicVolume*(quiet?.5f:1);
        public void Music(string id)
        {
            Quiet=false;
            if(musicId==id)return;
            musicId=id;music.Stop();music.clip=Resources.Load<AudioClip>("Audio/"+id);
            music.loop=id.StartsWith("BGM_");
            if(music.clip)music.Play();
        }
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        public float Volume { set=>source.volume=value; }
        public SfxSynth(GameObject owner){source=owner.AddComponent<AudioSource>();source.playOnAwake=false;music=owner.AddComponent<AudioSource>();music.playOnAwake=false;}
        public void Play(string id)
        {
            if(!clips.TryGetValue(id,out var clip))clips[id]=clip=Synthesize(id);
            source.PlayOneShot(clip,id=="FINGER_MOVE"?.3f:.65f);
        }
        static AudioClip Synthesize(string id)
        {
            float length;
            switch(id){
                case "CURSOR":length=.04f;break;case "CLICK":length=.06f;break;case "FINGER_MOVE":length=.08f;break;
                case "TENSION":length=.8f;break;case "DRAW":length=.15f;break;case "PAIR":length=.24f;break;
                case "KACHI":length=.045f;break;case "SHUTTER":length=.045f;break;case "STAMP":length=.12f;break;
                case "PUHA":length=.2f;break;default:length=.4f;break;
            }
            const int rate=44100;var samples=new float[Mathf.RoundToInt(length*rate)];
            var rng=new System.Random(75);float phase=0,low=0;
            float[] notes={523.25f,659.26f,783.99f,1046.5f};
            for(int i=0;i<samples.Length;i++){
                float t=(float)i/rate,u=t/length,f=220,a=1-u;
                float noise=(float)rng.NextDouble()*2-1;low+=.12f*(noise-low);
                switch(id){
                    case "FINGER_MOVE": samples[i]=a*low;continue;
                    case "DRAW": samples[i]=a*Mathf.Lerp(noise,low,u);continue;
                    case "PUHA": samples[i]=(noise-low)*Mathf.Sin(t*5027)*a;continue;
                    case "KACHI": samples[i]=(t<.005f||t>.04f)?noise:0;continue;
                    case "SHUTTER": samples[i]=(t<.02f||t>.035f)?noise:0;continue;
                    case "HEARTBEAT":f=60;a=Mathf.Exp(-28*(t<.16f?t:t-.16f));break;
                    case "STAMP":f=90;break;
                    case "PAIR":f=notes[Mathf.Min(3,(int)(t/.06f))];break;
                    case "LAUGH":f=(int)(t/.05f)%2==0?300:450;break;
                    case "JOKER":f=Mathf.Lerp(880,220,u);break;
                    case "TENSION":f=220+5*Mathf.Sin(t*2*Mathf.PI*8);a=u;break;
                    case "CLICK":f=Mathf.Lerp(600,900,u);break;
                    case "CURSOR":f=1200;break;
                }
                phase+=2*Mathf.PI*f/rate;float v=Mathf.Sin(phase);
                if(id=="CURSOR"||id=="CLICK"||id=="LAUGH")v=Mathf.Sign(v);
                if(id=="JOKER")v=2*Mathf.Asin(v)/Mathf.PI;
                samples[i]=v*a*.4f;
            }
            var clip=AudioClip.Create("SE_"+id,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
    }
}
