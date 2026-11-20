using System;
using System.Collections.Generic;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Core;

namespace KaoDeBabanuki.Match
{
    public static class Tournament
    {
        public static string LossHint(string id,int losses)
        {
            return losses>=(id=="tome"?1:2)?"HINT_"+id:null;
        }
        public static int Next(OpponentProfile[] roster,List<string> defeated)
        {
            for(int i=0;i<roster.Length;i++)if(!defeated.Contains(roster[i].id))return i;
            return roster.Length;
        }
        public static void Result(string id,bool won,List<string> defeated,ref int consecutiveLosses)
        {
            if(won){if(!defeated.Contains(id))defeated.Add(id);consecutiveLosses=0;}
            else consecutiveLosses++;
        }
    }

    public enum Twist { Gaze,Laugh,Strict }
    public sealed class DailyOpponent
    {
        public readonly int index;
        public readonly Twist twist;
        public DailyOpponent(DateTime date,OpponentProfile[] roster)
        {
            var candidates=new List<int>();
            for(int i=0;i<roster.Length;i++)if(roster[i].id!="mirror")candidates.Add(i);
            var draw=new Rng(date.Year*10000+date.Month*100+date.Day);
            index=candidates[draw.Next(0,candidates.Count)];twist=(Twist)draw.Next(0,3);
        }
        public void Apply(OpponentProfile p)
        {
            if(twist==Twist.Gaze)p.weights[4]+=.5f;
            if(twist==Twist.Laugh)p.laughWeak*=2;
            if(twist==Twist.Strict)p.epsilon*=.5f;
        }
    }
}
