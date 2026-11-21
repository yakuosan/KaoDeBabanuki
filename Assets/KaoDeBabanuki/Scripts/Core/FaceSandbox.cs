using UnityEngine;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        Stage stage;
        PlayerFaceInput input;
        FaceRig player;
        FaceState face;
        NervousSystem nerves;
        SpriteRenderer heart;
        const float SweatLineX=100+466*.35f;
        bool sandbox;
        partial void StartGame()
        {
            TouchControls.Init();stage=new Stage(fonts);
            Boot();
        }
        void Sandbox()
        {
            stage.Clear();sandbox=true;CreateWipe();
        }
        void CreateWipe(bool network=false)
        {
            int first=stage.root.childCount;
            input=new PlayerFaceInput{InvertWheel=save.invertWheel};nerves=new NervousSystem();face=default;
            stage.Paper(315,760,570,580,"B5864F",100);
            stage.Paper(315,760,522,532,"5D6B73",102);
            player=new FaceRig(stage,"kaoru",315,760,205,104);player.SweatDrop=()=>sound.Play("SWEAT");player.ClipTo(315,760,522,532);
            // The lower TV bezel clips the puppet at the bottom of the screen.
            stage.Paper(315,1038,570,24,"B5864F",153);
            stage.Paper(261,460,462,56,network?"3E5A7A":"D2462F",154);
            stage.Label("あなたの顔（相手に見えています）",261,460,460,56,25,156,"F3E9D2",1);
            stage.Paper(546,458,92,36,"EDE3C4",154);stage.Label("WIPE",546,458,90,38,20,156);
            stage.Paper(315,1015,510,30,"1E1B18",154);
            heart=stage.Paper(315,1015,466,18,"D2462F",156);
            stage.Label("♥",80,1015,32,32,26,158,"D2462F");
            stage.Paper(SweatLineX,1015,4,40,"F3E9D2",158);
            stage.Paper(SweatLineX,984,14,18,"9CCBE0",159,Shape.Drop);
            wipeGroup=stage.Group("テレビ",315,760);
            for(int i=stage.root.childCount-2;i>=first;i--)stage.root.GetChild(i).SetParent(wipeGroup,true);
        }
        void Update()
        {
            sound.Tick(Time.unscaledDeltaTime);
            var cam=Camera.main;
            float aspect=(float)Screen.width/Screen.height;cam.orthographicSize=Mathf.Max(5.4f,9.6f/aspect);
            TouchControls.Poll();if(OrientationBlocked()){if(OnlineScreen)PumpOnline();return;}
            if(sandbox)TickFace(Time.deltaTime,0,false,1,true);
            GameUpdate();
        }
        partial void GameUpdate();
        void TickFace(float dt,int joker,bool fingerOnJoker,float pressure,bool defense)
        {
            input.Tick(dt,ref face);
            nerves.Tick(dt,NervousSystem.LooksAtJoker(input.Cursor.x,joker),fingerOnJoker,pressure,defense,ref face);
            player.Pose(face,dt);
            Gauge(heart,face.nervous,100,466);
        }
        static void Gauge(SpriteRenderer bar,float fill,float left,float width)
        {
            var s=bar.transform.localScale;
            s.x=Mathf.Max(.001f,width*fill/2.26f);bar.transform.localScale=s;
            var p=bar.transform.localPosition;p.x=left+width*fill/2-(bar.transform.parent.name=="テレビ"?315:0);bar.transform.localPosition=p;
        }
    }
}
