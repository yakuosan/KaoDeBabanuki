using System;
namespace KaoDeBabanuki.Face
{
    [Serializable] public struct FaceState
    {
        public float gazeX,gazeY,expr,mouth,brow,nervous,sweat,blush,open;
        public bool Funny;
    }
    public sealed class NervousSystem
    {
        public float Nervous {get;private set;}
        static float Clamp(float x)=>Math.Min(1,Math.Max(0,x));
        static float Smooth(float x,float a,float b){float t=Clamp((x-a)/(b-a));return t*t*(3-2*t);}
        public static bool LooksAtJoker(float cursorX,int joker)=>joker==0?cursorX<900:cursorX>1020;
        public void Tick(float dt,bool looksAtJoker,bool fingerOnJoker,float pressure,bool defense,ref FaceState f)
        {
            float rate=defense?(looksAtJoker?1f:-1f)+(fingerOnJoker?.20f*pressure:0f):-.30f;
            Nervous=Clamp(Nervous+rate*dt);
            f.nervous=Nervous;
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
