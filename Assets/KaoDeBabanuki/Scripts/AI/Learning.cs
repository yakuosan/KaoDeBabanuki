using System;
using System.Collections.Generic;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.AI;
namespace KaoDeBabanuki.AI
{
    [Serializable] public sealed class Memory
    {
        public int[] signs,miss;
        public List<int> pending=new List<int>();
    }
    public sealed partial class OpponentBrain
    {
        public void Load(Memory memory)
        {
            if(memory?.signs?.Length!=5||memory.miss?.Length!=5)return;
            Array.Copy(memory.signs,signs,5);Array.Copy(memory.miss,miss,5);
        }
        public void Learn(double[] signals,int joker,Memory memory)
        {
            int truth=joker==0?1:-1;
            foreach(int k in profile.learn){
                if(Math.Abs(signals[k])<=.15)continue;
                miss[k]=Math.Sign(signs[k]*signals[k])!=truth?miss[k]+1:Math.Max(0,miss[k]-1);
                if(miss[k]>=profile.threshold){signs[k]*=-1;miss[k]=0;memory.pending.Add(k);}
            }
            memory.signs=(int[])signs.Clone();memory.miss=(int[])miss.Clone();
        }
    }
    [Serializable] public sealed class PlayerHabitModel
    {
        public int defenses;
        public int Defenses
        {
            get{
                int total=defenses;
                foreach(int samples in n)total=Math.Max(total,samples);
                return total;
            }
        }
        public int Strongest()
        {
            int best=0;
            for(int k=1;k<5;k++)if(Math.Abs(Habit(k))>Math.Abs(Habit(best)))best=k;
            return best;
        }
        public int[] agree=new int[5],n=new int[5];
        public void Record(double[] signals,int joker)
        {
            defenses=Defenses+1;
            for(int i=0;i<5;i++)if(Math.Abs(signals[i])>.15){agree[i]+=Math.Sign(signals[i])*(joker==0?1:-1);n[i]++;}
        }
        public double Habit(int k)=>n[k]==0?0:(double)agree[k]/n[k];
    }
}
namespace KaoDeBabanuki.Core
{
    public sealed partial class SaveData
    {
        public KaoDeBabanuki.AI.Memory takumi=new KaoDeBabanuki.AI.Memory();
        public KaoDeBabanuki.AI.PlayerHabitModel habit=new KaoDeBabanuki.AI.PlayerHabitModel();
        public List<string> titles=new List<string>();
        public List<string> defeated=new List<string>();
        public bool tutorialCompleted,prologueSeen,endingPending,invertWheel;
        public bool shake=true;
        public bool tomeTutorialCompleted;
        public bool NeedsTomeTutorial(string id)=>id=="tome"&&!tomeTutorialCompleted;
        public int bgmVolume=10,seVolume=10,textSpeed=1;
        public int[] losses=new int[6];
        public Memory misaki=new Memory(),gen=new Memory(),mirror=new Memory();
        public Memory Learning(string id)
        {
            switch(id){case "takumi":return takumi;case "misaki":return misaki;case "gen":return gen;case "mirror":return mirror;default:return null;}
        }
        public void ResetLearning()
        {
            takumi=new Memory();misaki=new Memory();gen=new Memory();mirror=new Memory();habit=new PlayerHabitModel();
        }
    }
}
namespace KaoDeBabanuki.Match
{
    public static class Titles
    {
        public static string For(bool win,bool laughed,int given,int taken,int reason)
        {
            if(win){
                if(laughed)return "笑わせて勝った顔";
                if(given>=3)return "何度もだました顔";
                if(given==1&&taken==0)return "一発勝負の顔";
                return "ポーカーフェイス見習い";
            }
            switch(reason){case 0:return "顔に全部書いてある";case 1:return "眉が跳ねた顔";case 2:return "汗は正直";
                case 3:return "動きすぎた顔";case 4:return "目は口ほどにものを言う";default:return "運が悪かった顔";}
        }
    }
}
