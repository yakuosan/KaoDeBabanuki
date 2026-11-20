using UnityEngine;
using KaoDeBabanuki.Core;
namespace KaoDeBabanuki.Face
{
    public sealed class PlayerFaceInput
    {
        public bool InvertBrow;
        public Vector2 Cursor{get;private set;}=new Vector2(960,540);
        Vector2 previous=Stage.CursorPixel();float mouthTarget,wheelTime;
        public void Tick(float dt,ref FaceState state)
        {
            var mouse=Stage.CursorPixel();var delta=mouse-previous;previous=mouse;
            if(delta.sqrMagnitude>.01f)Cursor=mouse;
            var arrows=new Vector2(Axis(KeyCode.RightArrow,KeyCode.LeftArrow),Axis(KeyCode.DownArrow,KeyCode.UpArrow));
            Cursor+=arrows.normalized*900*dt;Cursor=new Vector2(Mathf.Clamp(Cursor.x,0,1920),Mathf.Clamp(Cursor.y,0,1080));
            state.gazeX=Mathf.Clamp((Cursor.x-960)/240,-1,1);state.gazeY=Mathf.Clamp((540-Cursor.y)/240,-1,1);
            float keyStep=Axis(KeyCode.Q,KeyCode.A)*1.6f*dt;
            float wheel=Input.mouseScrollDelta.y;
            state.mouth=Mathf.Clamp(state.mouth+keyStep,-1,1);
            mouthTarget=Mathf.Clamp(mouthTarget+keyStep+wheel*.12f,-1,1);
            if(wheel!=0)wheelTime=.08f;
            state.mouth=wheelTime>0?Mathf.Lerp(state.mouth,mouthTarget,dt/wheelTime):mouthTarget;
            wheelTime=Mathf.Max(0,wheelTime-dt);
            state.brow=Mathf.Clamp(state.brow+Axis(KeyCode.W,KeyCode.S)*1.6f*dt-(Input.GetMouseButton(1)?delta.y*(InvertBrow?-1:1)/100:0),-1,1);
        }
        static int Axis(KeyCode positive,KeyCode negative)=>(Input.GetKey(positive)?1:0)-(Input.GetKey(negative)?1:0);
    }
}
