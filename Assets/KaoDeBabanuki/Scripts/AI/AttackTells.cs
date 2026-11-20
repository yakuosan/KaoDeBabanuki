using System;
using KaoDeBabanuki.Face;
namespace KaoDeBabanuki.AI
{
    public static class AttackTells
    {
        public static bool LiftGlasses(bool joker,float roll)=>roll<(joker?.8f:.1f);
        public static float BubbleInterval(bool joker)=>.8f/(joker?1.5f:1f);
        public static FaceState Reflect(PlayerHabitModel habit,bool joker,float elapsed,int jokerSide=1)
        {
            int k=habit.Strongest();float direction=(habit.Habit(k)<0?-1:1)*(joker?1:-1);
            var face=new FaceState();
            switch(k){
                case 0:face.mouth=.9f*direction;break;
                case 1:face.brow=.9f*direction;break;
                case 2:face.sweat=face.blush=direction>0?.85f:0;break;
                case 3:if(direction>0)face.mouth=(float)Math.Sin(elapsed*9);break;
                case 4:face.gazeX=direction*(jokerSide==0?-1:1);break;
            }
            return face;
        }
    }
}
