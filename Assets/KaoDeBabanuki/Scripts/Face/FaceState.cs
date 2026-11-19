using System;
namespace KaoDeBabanuki.Face
{
    [Serializable] public struct FaceState
    {
        public float gazeX,gazeY,mouth,brow,nervous,sweat,blush,nostril,open;
        public bool breath;
        public bool Funny => (Math.Abs(brow)>.8f?1:0)+(Math.Abs(mouth)>.85f?1:0)+(gazeY>.75f?1:0)>=2;
    }
    public sealed class NervousSystem
    {
        public float Air {get;private set;}=3;
        public float Nervous {get;private set;}
        public bool Puha {get;private set;}
        float gasp,lockout;
        static float Clamp(float x)=>Math.Min(1,Math.Max(0,x));
        static float Smooth(float x,float a,float b){float t=Clamp((x-a)/(b-a));return t*t*(3-2*t);}
        public void Tick(float dt,bool onJoker,bool held,float pressure,bool defense,ref FaceState f)
        {
            Puha=false;
            bool breathing=defense&&held&&lockout<=0&&Air>0;
            float used=breathing?Math.Min(dt,Air):0;
            Nervous=Clamp(Nervous+(defense&&onJoker?.45f*pressure:-.30f)*dt-.90f*used);
            lockout=Math.Max(0,lockout-dt);gasp=Math.Max(0,gasp-dt);
            if(breathing)
            {
                Air-=used;
                if(Air<.00001f){Air=0;Puha=true;gasp=.6f;lockout=2.1f;Nervous=Clamp(Nervous+.35f);}
            }
            else if(!held||!defense) Air=Math.Min(3,Air+dt);
            f.nervous=Nervous;f.breath=breathing&&!Puha;f.nostril=f.breath||gasp>0?1:0;
            f.sweat=Smooth(Nervous,.35f,.90f);f.blush=Smooth(Nervous,.20f,.70f);
        }
    }
    public sealed class MouthSwapper
    {
        public int Index {get;private set;}=4;
        int target=4;float elapsed=.08f;
        public float Scale=>Math.Min(1,Math.Abs(elapsed-.04f)/.04f);
        public void Tick(float value,float open,float dt)
        {
            elapsed+=dt;
            if(elapsed>=.04f) Index=target;
            if(elapsed<.08f)return;
            int next=open>.6f?10:open>.15f?9:Math.Max(0,Math.Min(8,(int)Math.Floor((value+1)*4+.5f)));
            if(next==target)return;
            if(next<9&&target<9&&Math.Abs(value-(target-4)*.25f)<=.165f)return;
            target=next;elapsed=0;
        }
    }
}
