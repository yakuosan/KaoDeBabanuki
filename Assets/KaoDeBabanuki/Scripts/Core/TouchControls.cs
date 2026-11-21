using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using KaoDeBabanuki.Fx;

namespace KaoDeBabanuki.Core
{
    public sealed class TouchPad
    {
        int gaze=-1,slider=-1;
        public void Begin(int finger,Vector2 position)
        {
            if(position.x<864 && gaze<0)gaze=finger;
            else if(position.x>=1660 && position.y>=660 && slider<0)slider=finger;
        }
        public void Move(int finger,Vector2 delta,ref Vector2 gazeDelta,ref float expressionDelta)
        {
            if(finger==gaze)gazeDelta+=2*delta;
            if(finger==slider)expressionDelta-=delta.y/160;
        }
        public void End(int finger)
        {
            if(finger==gaze)gaze=-1;
            if(finger==slider)slider=-1;
        }
    }
    public static class TouchControls
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int KaoShortEdge();
        [DllImport("__Internal")] static extern int KaoPortrait();
        public static bool Small=>KaoShortEdge()<600;
        public static bool Portrait=>KaoPortrait()!=0;
#else
        public static bool Small=>Mathf.Min(Screen.width,Screen.height)<600;
        public static bool Portrait=>Screen.height>Screen.width;
#endif
        public static bool Active{get;private set;}
        public static bool Mobile{get;private set;}
        public static bool Tap{get;private set;}
        public static Vector2 Point,GazeDelta;
        public static float ExprDelta;
        static Vector3 mouse;
        static readonly Dictionary<int,Vector2> starts=new Dictionary<int,Vector2>();
        static readonly Dictionary<int,Vector2> previousPoints=new Dictionary<int,Vector2>();
        static TouchPad pad=new TouchPad();
        public static void Init()
        {
            Input.simulateMouseWithTouches=false;
            Active=Mobile=Application.isMobilePlatform;
            Application.targetFrameRate=Mobile?30:60;
            mouse=Input.mousePosition;starts.Clear();previousPoints.Clear();pad=new TouchPad();
        }
        public static void Poll()
        {
            Tap=false;GazeDelta=Vector2.zero;ExprDelta=0;
            if(Input.touchCount>0){
                Active=Mobile=true;Application.targetFrameRate=30;
                for(int i=0;i<Input.touchCount;i++){
                    var t=Input.GetTouch(i);var p=Stage.Pixel(t.position);
                    if(t.phase==TouchPhase.Began){starts[t.fingerId]=previousPoints[t.fingerId]=p;pad.Begin(t.fingerId,p);}
                    if((t.phase==TouchPhase.Moved||t.phase==TouchPhase.Ended)&&previousPoints.TryGetValue(t.fingerId,out var previous)){
                        pad.Move(t.fingerId,p-previous,ref GazeDelta,ref ExprDelta);
                        previousPoints[t.fingerId]=p;
                        if(starts.TryGetValue(t.fingerId,out var start)&&(p-start).sqrMagnitude>28*28)starts.Remove(t.fingerId);
                    }
                    if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){
                        if(t.phase==TouchPhase.Ended&&starts.ContainsKey(t.fingerId)){Tap=true;Point=p;}
                        starts.Remove(t.fingerId);previousPoints.Remove(t.fingerId);pad.End(t.fingerId);
                    }
                }
            }else if(Input.mousePosition!=mouse)Active=false;
            mouse=Input.mousePosition;
        }
    }
    public sealed partial class GameRoot
    {
        Transform mobileHud,eyeDot,knob,rotateCover,phone;
        float beforeRotate;
        bool wasMuted;
        bool OrientationBlocked()
        {
            if(TouchControls.Mobile && TouchControls.Portrait){
                if(!rotateCover){
                    beforeRotate=Time.timeScale;wasMuted=AudioListener.pause;Time.timeScale=0;AudioListener.pause=true;
                    rotateCover=stage.Group("横向き案内",960,540);
                    rotateCover.SetParent(transform,true);
                    stage.Paper(0,0,2600,16000,"B5864F",800,parent:rotateCover);
                    stage.Paper(0,0,1350,540,"F3E9D2",802,parent:rotateCover);
                    stage.Label(data.Say("UI_ROTATE"),0,110,1250,120,78,804,parent:rotateCover);
                    phone=stage.Group("スマホ",0,-80,rotateCover);
                    stage.Paper(0,0,90,170,"1E1B18",804,parent:phone);
                    stage.Paper(0,0,72,132,"9CCBE0",806,parent:phone);
                }
                phone.localRotation=Quaternion.Euler(0,0,90*Mathf.PingPong(Time.unscaledTime,1));
                return true;
            }
            if(rotateCover){Destroy(rotateCover.gameObject);rotateCover=null;Time.timeScale=beforeRotate;AudioListener.pause=wasMuted;resumeFrame=Time.frameCount;}
            return false;
        }
        void MobileHud()
        {
            bool visible=TouchControls.Active;
            if(!mobileHud && visible){
                mobileHud=stage.Group("タッチ操作",0,0);
                eyeDot=stage.Group("目線の点",0,0,mobileHud);
                stage.Paper(0,0,36,36,"F3E9D2",275,Shape.Ellipse,eyeDot,Layer.Pxs);
                stage.Paper(0,0,14,14,"1E1B18",277,Shape.Ellipse,eyeDot,Layer.Pxs);
                stage.Paper(1840,870,80,340,"F3E9D2",270,parent:mobileHud);
                stage.Paper(1840,870,9,300,"B5864F",271,parent:mobileHud);
                stage.Label("笑",1840,718,70,48,28,273,"D2462F",1,mobileHud);
                stage.Label("困",1840,1020,70,48,28,273,"3E5A7A",1,mobileHud);
                knob=stage.Paper(1840,870,72,72,"E0B232",274,Shape.Ellipse,mobileHud).transform;
                stage.Paper(84,52,120,56,"1E1B18",270,parent:mobileHud);
                stage.Label(data.Say("BTN_PAUSE"),84,52,118,55,25,272,"F3E9D2",1,mobileHud);
            }
            if(mobileHud){
                mobileHud.gameObject.SetActive(visible);
                eyeDot.localPosition=new Vector3(input.Cursor.x,-input.Cursor.y);
                knob.localPosition=new Vector3(1840,-870+face.expr*114);
            }
            // SPEC-QUESTION: Q-009. Keep the pause target fixed and move the station logo clear of it.
            if(matchLogo)matchLogo.localPosition=new Vector3(visible?310:180,-70);
            if(readingTag)readingTag.localPosition=new Vector3(visible?1580:1630,readingTag.localPosition.y);
            if(hintPaper)hintPaper.localPosition=new Vector3(visible?1350:1465,-1050);
            if(hint){
                hint.text=data.Say((defending?"HINT_CONTROLS":"HINT_ATTACK")+(visible?"_TOUCH":""));
                hint.transform.parent.localPosition=new Vector3(visible?1350:1465,-1050);
            }
        }
        bool PauseTap=>TouchControls.Tap&&new Rect(24,24,120,56).Contains(TouchControls.Point);
    }
}
