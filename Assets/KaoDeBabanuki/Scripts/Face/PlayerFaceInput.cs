using UnityEngine;
using KaoDeBabanuki.Core;
namespace KaoDeBabanuki.Face
{
    public sealed class ExpressionControl
    {
        struct Motion
        {
            public double start,end;
            public float change;
        }
        readonly System.Collections.Generic.Queue<Motion> history=new System.Collections.Generic.Queue<Motion>();
        double time;
        float target,wheelTime;

        public void Tick(float dt,int axis,float wheel,ref FaceState state,float touchDelta=0)
        {
            if(dt<=0)return;
            float previous=state.expr;
            if(wheelTime<=0)target=previous;
            float step=axis*2f*dt+touchDelta;
            target=Mathf.Clamp(target+step+wheel*.2f,-1,1);
            if(wheel!=0)wheelTime=.08f;
            state.expr=wheelTime>0?Mathf.Lerp(Mathf.Clamp(previous+step,-1,1),target,dt/wheelTime):target;
            wheelTime=Mathf.Max(0,wheelTime-dt);
            state.mouth=state.expr;
            state.brow=state.expr*(state.expr<0?-.9f:.2f);

            double start=time;
            time+=dt;
            if(state.expr!=previous)
                history.Enqueue(new Motion{start=start,end=time,change=state.expr-previous});
            double cutoff=time-.5;
            while(history.Count>0 && history.Peek().end<=cutoff)history.Dequeue();
            double travel=0;
            int direction=0,reversals=0;
            foreach(var motion in history){
                double fraction=(motion.end-System.Math.Max(motion.start,cutoff))/(motion.end-motion.start);
                travel+=System.Math.Abs(motion.change)*fraction;
                int sign=System.Math.Sign(motion.change);
                if(direction!=0 && direction!=sign)reversals++;
                direction=sign;
            }
            state.Funny=travel>=1-1e-6 && reversals>=2;
        }
    }

    public sealed class PlayerFaceInput
    {
        public bool InvertWheel;
        public Vector2 Cursor{get;private set;}=new Vector2(960,540);
        readonly ExpressionControl expression=new ExpressionControl();
        Vector2 previous=Stage.CursorPixel();
        public void Tick(float dt,ref FaceState state)
        {
            var mouse=Stage.CursorPixel();var delta=mouse-previous;previous=mouse;
            if(TouchControls.Active)Cursor+=TouchControls.GazeDelta;
            else if(delta.sqrMagnitude>.01f)Cursor=mouse;
            var arrows=new Vector2(Axis(KeyCode.RightArrow,KeyCode.LeftArrow),Axis(KeyCode.DownArrow,KeyCode.UpArrow));
            Cursor+=arrows.normalized*900*dt;Cursor=new Vector2(Mathf.Clamp(Cursor.x,0,1920),Mathf.Clamp(Cursor.y,0,1080));
            state.gazeX=Mathf.Clamp((Cursor.x-960)/240,-1,1);state.gazeY=Mathf.Clamp((540-Cursor.y)/240,-1,1);
            float wheel=Input.mouseScrollDelta.y*(InvertWheel?-1:1);
            expression.Tick(dt,Axis(KeyCode.Q,KeyCode.A),wheel,ref state,TouchControls.ExprDelta);
        }
        static int Axis(KeyCode positive,KeyCode negative)=>(Input.GetKey(positive)?1:0)-(Input.GetKey(negative)?1:0);
    }
}
