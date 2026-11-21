using System.Collections.Generic;
using UnityEngine;
namespace KaoDeBabanuki.Audio
{
    public sealed class SfxSynth
    {
        sealed class Track
        {
            public AudioSource source,alternate;
            public double seam;
            public float loopStart,loopEnd;
            public bool scheduled,waitingForLoad;
            public string id;
            public float start,gain;
        }
        readonly GameObject owner;
        readonly AudioSource effects;
        readonly List<Track> tracks=new List<Track>();
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,float> gains=new Dictionary<string,float>();
        Track current;
        string musicId;
        float fade,duck=1,musicVolume=1;
        public bool Quiet {get;set;}
        public float Volume {set=>effects.volume=value;}
        public float MusicVolume {set{musicVolume=Mathf.Clamp01(value);ApplyMusicVolumes();}}

        readonly bool useTitleLoop;
#if UNITY_EDITOR
        public static bool IsBonDanceRecording()
        {
            const string path="Assets/KaoDeBabanuki/Resources/Audio/BGM_TITLE.mp3";
            if(!System.IO.File.Exists(path))return false;
            using(var stream=System.IO.File.OpenRead(path))
            using(var sha=System.Security.Cryptography.SHA256.Create())
                return System.BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant()
                    =="3506f023f475fd7dbdd70dbfc59f5dba33f7e37b5726605129b14f151a68c23c";
        }
#endif
        readonly System.Func<string,AudioClip> loadClip;
        public SfxSynth(GameObject owner,bool useTitleLoop=false,System.Func<string,AudioClip> loadClip=null)
        {
            this.loadClip=loadClip??Resources.Load<AudioClip>;
            this.owner=owner;this.useTitleLoop=useTitleLoop;
            effects=AddSource();
            var config=Resources.Load<TextAsset>("Data/audio");
            if(config!=null){
                // The config is a flat JSON object with numeric gains and ASCII audio IDs.
                foreach(System.Text.RegularExpressions.Match entry in System.Text.RegularExpressions.Regex.Matches(
                    config.text,@"""(\w+)""\s*:\s*(-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)")){
                    if(float.TryParse(entry.Groups[2].Value,System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,out var gain))
                        gains[entry.Groups[1].Value]=Mathf.Clamp01(gain);
                }
            }
        }
        AudioSource AddSource()
        {
            var source=owner.AddComponent<AudioSource>();
            source.playOnAwake=false;return source;
        }
        public float Gain(string id)=>gains.TryGetValue(id,out var gain)?gain:1f;
        public AudioClip Resolve(string id)
        {
            if(!gains.ContainsKey(id))return null;
            if(clips.TryGetValue(id,out var clip))return clip;
            clip=loadClip("Audio/"+id);
            if(!clip && id.StartsWith("SE_",System.StringComparison.Ordinal))clip=Synthesize(id.Substring(3));
            clips[id]=clip;return clip;
        }
        public void Play(string id)
        {
            string key="SE_"+id;
            var clip=Resolve(key);
            if(clip)effects.PlayOneShot(clip,Gain(key));
        }
        public void Music(string id)
        {
            if(id==musicId || !gains.ContainsKey(id))return;
            Quiet=false;
            bool loop=id.StartsWith("BGM_",System.StringComparison.Ordinal);
            bool resultTransition=!loop || (musicId!=null && musicId.StartsWith("JINGLE_",System.StringComparison.Ordinal));
            if(resultTransition){
                foreach(var track in tracks)StopTrack(track);
                duck=1;
            }
            musicId=id;
            foreach(var track in tracks)track.start=track.gain;
            current=null;fade=0;
            var clip=Resolve(id);
            if(!clip)return;
            current=tracks.Find(track=>track.id==id);
            if(current==null){
                current=tracks.Find(track=>track.id==null);
                if(current==null){current=new Track{source=AddSource()};tracks.Add(current);}
                current.id=id;current.source.clip=clip;
            }
            if(!loop)current.start=current.gain=1;
            current.source.loop=loop && current.loopEnd==0;
            current.source.volume=musicVolume*duck*current.gain*Gain(id);
            if(!loop||!current.source.isPlaying){
                if(clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
                current.waitingForLoad=clip.loadState!=AudioDataLoadState.Loaded;
                if(!current.waitingForLoad)StartTrack(current);
            }
        }
        void StartTrack(Track track)
        {
            string id=track.id;
            // These boundaries apply only to the supplied recordings. Replacement songs loop in full.
            track.loopEnd=0;
            if(id=="BGM_TITLE"&&useTitleLoop){track.loopStart=21.7f;track.loopEnd=83.7f;}
#if UNITY_WEBGL && !UNITY_EDITOR
            // The browser streams these tracks through media elements. A scheduled seek
            // can restart the element early, so keep a single playing source and its phase.
            track.source.Play();
            track.seam=AudioSettings.dspTime+track.loopEnd;
#else
            if(track.loopEnd>0){
                if(!track.alternate)track.alternate=AddSource();
                track.alternate.clip=track.source.clip;track.source.loop=false;
                double start=AudioSettings.dspTime+.1;
                track.source.PlayScheduled(start);
                track.seam=start+track.loopEnd;
                track.scheduled=false;
            }else track.source.Play();
#endif
        }
        public void Tick(float dt)
        {
            fade=Mathf.Min(1,fade+dt/.5f);
            duck=Mathf.MoveTowards(duck,Quiet?.5f:1,dt*(Quiet?2.5f:1.25f));
            foreach(var track in tracks){
                if(track.id==null)continue;
                if(track==current && track.waitingForLoad && track.source.clip.loadState==AudioDataLoadState.Loaded){
                    track.waitingForLoad=false;StartTrack(track);
                }
                if(track.loopEnd>0)ScheduleLoop(track);
                track.gain=Mathf.Lerp(track.start,track==current?1:0,fade);
                if(track!=current&&fade>=1)StopTrack(track);
            }
            ApplyMusicVolumes();
        }
        static void StopTrack(Track track)
        {
            track.source.Stop();track.source.clip=null;
            if(track.alternate){track.alternate.Stop();track.alternate.clip=null;}
            track.id=null;track.loopEnd=0;track.start=track.gain=0;
        }
        static void ScheduleLoop(Track track)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            double now=AudioSettings.dspTime;
            if(now<track.seam)return;
            double interval=track.loopEnd-track.loopStart;
            double late=(now-track.seam)%interval;
            track.source.time=track.loopStart+(float)late;
            track.seam=now+interval-late;
#else
            double now=AudioSettings.dspTime;
            if(!track.scheduled && now>=track.seam-1){
                track.alternate.time=track.loopStart;
                track.alternate.volume=track.source.volume;
                track.alternate.PlayScheduled(track.seam);
                track.source.SetScheduledEndTime(track.seam);
                track.scheduled=true;
            }
            if(track.scheduled && now>=track.seam){
                var previous=track.source;track.source=track.alternate;track.alternate=previous;
                track.seam+=track.loopEnd-track.loopStart;
                track.scheduled=false;
            }
#endif
        }
        void ApplyMusicVolumes()
        {
            foreach(var track in tracks)if(track.id!=null){
                track.source.volume=musicVolume*duck*track.gain*Gain(track.id);
                if(track.alternate)track.alternate.volume=track.source.volume;
            }
        }
        static AudioClip Synthesize(string id)
        {
            float length;
            switch(id){
                case "CLICK":length=.06f;break;
                case "DRAW":length=.15f;break;
                case "MATCHED":case "PAIR":length=.24f;break;
                case "TIMER":length=.03f;break;
                case "JOKER":case "LAUGH":length=.4f;break;
                default:return null;
            }
            const int rate=44100;var samples=new float[Mathf.RoundToInt(length*rate)];
            var rng=new System.Random(75);float phase=0,low=0;
            float[] notes={523.25f,659.26f,783.99f,1046.5f};
            for(int i=0;i<samples.Length;i++){
                float t=(float)i/rate,u=t/length,f=220,a=1-u;
                float noise=(float)rng.NextDouble()*2-1;low+=.12f*(noise-low);
                switch(id){
                    case "TIMER":f=900;break;
                    case "DRAW":samples[i]=a*Mathf.Lerp(noise,low,u);continue;
                    case "MATCHED":case "PAIR":f=(id=="MATCHED"?.5f:1)*notes[Mathf.Min(3,(int)(t/.06f))];break;
                    case "LAUGH":f=(int)(t/.05f)%2==0?300:450;break;
                    case "JOKER":f=Mathf.Lerp(880,220,u);break;
                    case "CLICK":f=Mathf.Lerp(600,900,u);break;
                }
                phase+=2*Mathf.PI*f/rate;float v=Mathf.Sin(phase);
                if(id=="CLICK"||id=="LAUGH"||id=="TIMER")v=Mathf.Sign(v);
                if(id=="JOKER")v=2*Mathf.Asin(v)/Mathf.PI;
                samples[i]=v*a*.4f;
            }
            var clip=AudioClip.Create("SE_"+id,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
    }
}
