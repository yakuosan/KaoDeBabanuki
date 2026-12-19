using System.Collections.Generic;
using UnityEngine;
namespace KaoDeBabanuki.Core
{
    // Trailer capture only. Lives in the temporary build copy, never in the game repository.
    public static class TrailerInput
    {
        static int active=-1;
        public static bool Active{get{if(active<0)active=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-trailer")>=0?1:0;return active==1;}}
        public static Vector2 Cursor=new Vector2(960,540);
        public static float Wheel;
        public static bool Click;
        public static bool TakeClick(){if(!Click)return false;Click=false;return true;}
        public static readonly Queue<int> Deals=new Queue<int>();
        public static int[] Targets;
        public static float[] Stays;
        public static int DecideSide=-1,Visit=-1;
        public static System.Action<string> Sound;
        public static SaveData MakeSave()
        {
            var s=new SaveData{tutorialCompleted=true,prologueSeen=true,tomeTutorialCompleted=true,textSpeed=2};
            s.defeated.AddRange(new[]{"haru","takumi","tome"});
            s.misaki.pending.Add(3);
            s.habit.agree[2]=10;s.habit.n[2]=12;s.habit.defenses=12;
            return s;
        }
    }
}
