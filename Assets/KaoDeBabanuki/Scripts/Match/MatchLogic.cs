using System;
using System.Linq;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Core;

namespace KaoDeBabanuki.Match
{
    public enum Phase { Defense,Attack,Win,Lose }
    public sealed class MatchRules
    {
        public Phase Phase {get;private set;}=Phase.Defense;
        public int Joker {get;private set;}
        public int Given {get;private set;}
        public int Taken {get;private set;}
        public MatchRules(int joker){Joker=joker;}
        public void Draw(int side,int shuffledJoker)
        {
            if(side<0||side>1||shuffledJoker<0||shuffledJoker>1)throw new ArgumentOutOfRangeException();
            bool joker=side==Joker;
            switch(Phase){
                case Phase.Defense:Phase=joker?Phase.Attack:Phase.Lose;if(joker)Given++;break;
                case Phase.Attack:Phase=joker?Phase.Defense:Phase.Win;if(joker)Taken++;break;
                default:throw new InvalidOperationException("Match has ended");
            }
            Joker=shuffledJoker;
        }
    }
}

namespace KaoDeBabanuki.Face
{
    public sealed class FeatureSampler
    {
        public readonly double[,] sums=new double[2,5];
        readonly int[] count=new int[2];
        FaceState previous;bool started;int frames;double gaze;
        double mouthTotal,browTotal,mouthSquares,browSquares,changeTotal;
        public bool PokerFace => frames>0 && mouthSquares/frames-Math.Pow(mouthTotal/frames,2)<.0025
            && browSquares/frames-Math.Pow(browTotal/frames,2)<.0025 && changeTotal/frames<.1;
        public double G=>frames==0?0:gaze/frames;
        public double Mean(int side,int k)=>count[side]==0?0:sums[side,k]/count[side];
        public void Tick(float dt,int side,bool record,float cursorX,FaceState f)
        {
            gaze+=Math.Max(-1,Math.Min(1,(cursorX-960)/240));frames++;
            mouthTotal+=f.mouth;browTotal+=f.brow;mouthSquares+=f.mouth*f.mouth;browSquares+=f.brow*f.brow;
            double speed=started&&dt>0?(Math.Abs(f.mouth-previous.mouth)+Math.Abs(f.brow-previous.brow)+Math.Abs(f.gazeX-previous.gazeX)+Math.Abs(f.gazeY-previous.gazeY))/dt/4:0;
            changeTotal+=speed;
            if(record&&side>=0&&dt>0)
            {
                count[side]++;sums[side,0]+=f.mouth;sums[side,1]+=f.brow;
                sums[side,2]+=.5*f.sweat+.5*f.blush+.6*f.nostril;sums[side,3]+=speed;sums[side,4]+=f.nostril;
            }
            previous=f;started=true;
        }
        public double[] Signals()=>new[]{Mean(0,0)-Mean(1,0),Mean(0,1)-Mean(1,1),Mean(0,2)-Mean(1,2),
            Math.Min(1,Mean(0,3))-Math.Min(1,Mean(1,3)),-G};
    }
}

namespace KaoDeBabanuki.AI
{
    [Serializable] public sealed class OpponentProfile
    {
        public string id,name,tell;public float[] weights;public int[] signs,learn;
        public OpponentProfile ForMatch(PlayerHabitModel habit)
        {
            var p=(OpponentProfile)MemberwiseClone();
            p.weights=(float[])weights.Clone();p.signs=(int[])signs.Clone();
            if(id=="mirror" && habit.Defenses>=10){
                for(int i=0;i<5;i++){
                    double h=habit.Habit(i);p.weights[i]=.3f+.7f*(float)Math.Abs(h);p.signs[i]=h<0?-1:1;
                }
            }
            return p;
        }
        public string ReadingTag()
        {
            if(id=="mirror")return "見ている：あなたの癖";
            string[] names={"口","眉","汗と鼻","顔の動き","目線"};
            var features=Enumerable.Range(0,names.Length)
                .Where(i=>weights[i]>=.3f).OrderByDescending(i=>weights[i]).Select(i=>names[i]).ToArray();
            return "見ている："+(features.Length==names.Length?"ぜんぶ":string.Join("・",features));
        }
        public int threshold; public float laughWeak,pressure,epsilon;
    }
    public sealed class Decision
    {
        internal static readonly string[] Features={"MOUTH","BROW","PHYS","CHANGE","GAZE"};
        public string ReasonId(string opponentId,bool nose)
        {
            string prefix=opponentId+"_REASON_";
            if(reason<0)return prefix+"GUESS";
            if(opponentId=="mirror")return prefix+"ANY";
            string id=prefix+Features[reason]+(sign>0?"_POS":"_NEG");
            return nose && reason==2?id+"_NOSE":id;
        }

        public double evidence,pLeft,pRight;
        public double[] contributions=new double[5];
        public int reason=-1,side,sign;
    }
    public sealed partial class OpponentBrain
    {
        readonly Rng rng;
        public readonly OpponentProfile profile;
        public readonly int[] signs,miss=new int[5];
        public float Laugh{get;private set;}
        public bool Laughed{get;private set;}
        public OpponentBrain(OpponentProfile profile,Rng rng)
        {
            this.profile=profile;this.rng=rng;signs=(int[])profile.signs.Clone();
        }
        public Decision Decide(double[] signals,bool pokerFace=false)
        {
            var d=new Decision();double max=0;
            for(int k=0;k<5;k++){
                double c=profile.weights[k]*signs[k]*signals[k];if(pokerFace&&profile.id=="gen"&&k==2)c*=2;d.contributions[k]=c;d.evidence+=c;
                if(Math.Abs(c)>=.05&&Math.Abs(c)>max){max=Math.Abs(c);d.reason=k;d.sign=signs[k];}
            }
            d.pLeft=1/(1+Math.Exp(-6*d.evidence));d.pRight=(1-profile.epsilon)*d.pLeft+profile.epsilon*.5;
            d.side=rng.Value()<d.pRight?1:0;return d;
        }
        public bool TickLaugh(float dt,bool funny,bool touching)
        {
            if(Laughed)return false;
            Laugh=Math.Min(1,Math.Max(0,Laugh+dt*(funny?.9f*profile.laughWeak:-.4f)));
            if(touching&&Laugh>=1){Laughed=true;Laugh=0;return true;}return false;
        }
    }
}
