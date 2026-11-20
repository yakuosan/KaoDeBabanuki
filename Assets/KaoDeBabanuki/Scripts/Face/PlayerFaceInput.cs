using UnityEngine;
using KaoDeBabanuki.Core;
namespace KaoDeBabanuki.Face
{
    public sealed class ExpressionControl
    {
        static readonly Vector2[] Poses={Vector2.zero,new Vector2(.9f,.2f),new Vector2(-.9f,-.4f),
            new Vector2(0,.9f),Vector2.one};
        int selected;
        float elapsed=.15f,wheelTime,mouthTarget;
        Vector2 start;

        public void Tick(float dt,int pressed,int mouthAxis,int browAxis,float wheel,ref FaceState state)
        {
            if(pressed!=0){
                selected=selected==pressed?0:pressed;
                start=new Vector2(state.mouth,state.brow);
                elapsed=wheelTime=0;
            }
            if(mouthAxis!=0||browAxis!=0||wheel!=0){
                selected=0;
                elapsed=.15f;
            }
            if(elapsed<.15f){
                elapsed=Mathf.Min(.15f,elapsed+dt);
                float remaining=1-elapsed/.15f;
                var pose=Vector2.Lerp(start,Poses[selected],1-remaining*remaining);
                state.mouth=pose.x;state.brow=pose.y;
                return;
            }
            if(wheelTime<=0)mouthTarget=state.mouth;
            float step=mouthAxis*1.6f*dt;
            state.mouth=Mathf.Clamp(state.mouth+step,-1,1);
            mouthTarget=Mathf.Clamp(mouthTarget+step+wheel*.12f,-1,1);
            if(wheel!=0)wheelTime=.08f;
            state.mouth=wheelTime>0?Mathf.Lerp(state.mouth,mouthTarget,dt/wheelTime):mouthTarget;
            wheelTime=Mathf.Max(0,wheelTime-dt);
            state.brow=Mathf.Clamp(state.brow+browAxis*1.6f*dt,-1,1);
        }
    }

    public sealed class PlayerFaceInput
    {
        public bool InvertBrow;
        public int PressedExpression{get;private set;}
        public Vector2 Cursor{get;private set;}=new Vector2(960,540);
        readonly ExpressionControl expression=new ExpressionControl();
        Vector2 previous=Stage.CursorPixel();
        public void Tick(float dt,ref FaceState state)
        {
            var mouse=Stage.CursorPixel();var delta=mouse-previous;previous=mouse;
            if(delta.sqrMagnitude>.01f)Cursor=mouse;
            var arrows=new Vector2(Axis(KeyCode.RightArrow,KeyCode.LeftArrow),Axis(KeyCode.DownArrow,KeyCode.UpArrow));
            Cursor+=arrows.normalized*900*dt;Cursor=new Vector2(Mathf.Clamp(Cursor.x,0,1920),Mathf.Clamp(Cursor.y,0,1080));
            state.gazeX=Mathf.Clamp((Cursor.x-960)/240,-1,1);state.gazeY=Mathf.Clamp((540-Cursor.y)/240,-1,1);
            PressedExpression=0;
            for(int i=0;i<4;i++){
                if(Input.GetKeyDown(KeyCode.Alpha1+i)||Input.GetKeyDown(KeyCode.Keypad1+i))PressedExpression=i+1;
            }
            int brow=Axis(KeyCode.W,KeyCode.S)*(InvertBrow?-1:1);
            expression.Tick(dt,PressedExpression,Axis(KeyCode.Q,KeyCode.A),brow,Input.mouseScrollDelta.y,ref state);
        }
        static int Axis(KeyCode positive,KeyCode negative)=>(Input.GetKey(positive)?1:0)-(Input.GetKey(negative)?1:0);
    }
}
