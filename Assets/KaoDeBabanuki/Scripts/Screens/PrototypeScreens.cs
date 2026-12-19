using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Fx;
using KaoDeBabanuki.Match;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        enum ScreenId {Title,Story,Match,Result,Board,Free,Daily,Settings,Credits,OnlineEntry,OnlineCode,OnlineWait,OnlinePlay,OnlineResult}
        ScreenId screen;
        sealed class Tag
        {
            public Transform root;public SpriteRenderer paper;public Rect hit;public Action action;
            public Vector3 shadowOrigin;
        }
        readonly List<Tag> tags=new List<Tag>();
        FaceRig resultFace;
        FaceState resultExpression;
        FaceRig titleFace,storyLeft,storyRight;
        Transform storyArrow;
        TextMeshProUGUI storyText,speakerText,titleHint;
        bool titleTouch;
        int lineNumber;float letters;
        string fullLine;
        void ClearScreen()
        {
            sound.Quiet=false;mobileHud=null;StopAllCoroutines();nextPhoto=null;overlay=null;stage.Clear();tags.Clear();resultFace=null;
            playing=false;screenFx.Focus=screenFx.Heart=screenFx.Blue=0;Camera.main.transform.position=new Vector3(0,0,-10);
        }
        void BaseScene(bool banner,bool table,bool dark)
        {
            if(screen!=ScreenId.OnlineResult)sound.Music("BGM_TITLE");
            stage.Art(banner?"BG_STAGE_BANNER":"BG_STAGE",960,540,1920,1080,0);
            if(table)stage.Art("FG_KOTATSU",960,540,1920,1080,3,shadow:Layer.P);
            stage.Art("FG_CURTAIN",960,540,1920,1080,82);
            stage.Art(dark?"FX_SPOT_TITLE":"FX_SPOT",960,540,1920,1080,84);
            stage.Art("KTV",180,70,360,140,90);
        }
        void TagButton(float x,float y,string label,Action action,Transform parent=null)
        {
            var root=stage.Group(label,x,y,parent);
            var paper=stage.Art("TAG",-20,-20,405,160,296,root,Layer.Pu);
            if(action==null){
                paper.color=Stage.ColorOf("A99F90");
                stage.Paper(-108,-5,15,20,"61594F",297,Shape.Ellipse,root);
                stage.Paper(-108,-4,8,12,"A99F90",298,Shape.Ellipse,root);
                stage.Paper(-108,6,21,16,"61594F",299,Shape.Rect,root);
            }
            stage.Label(label,6,0,305,90,label.Contains("\n")?28:37,298,"1E1B18",1,root);
            tags.Add(new Tag{root=root,paper=paper,hit=new Rect(x-160,y-46,320,92),action=action,
                shadowOrigin=paper.transform.GetChild(0).localPosition});
        }
        void Title()
        {
            ClearScreen();screen=ScreenId.Title;BaseScene(false,true,true);
            stage.Art("UI_LOGO_TITLE",960,280,1920,560,94);
            titleFace=new FaceRig(stage,"kaoru",960,685,140,12);input=new PlayerFaceInput{InvertWheel=save.invertWheel};face=default;
            TagButton(288,925,data.Say("MENU_STORY"),EnterTournament);
            TagButton(624,925,data.Say("MENU_FREE"),()=>Board(true));
            TagButton(960,925,data.Say("MENU_DAILY"),save.defeated.Contains("misaki")?(Action)DailyScreen:null);
            bool available=!string.IsNullOrWhiteSpace(ServerUrl);
            TagButton(1296,925,data.Say(available?"MENU_ONLINE":"ONLINE_NOT_READY"),available?(Action)(()=>OnlineEntry()):null);
            TagButton(1632,925,data.Say("MENU_SETTINGS"),()=>Settings(false));
            foreach(var tag in tags){tag.root.localScale=new Vector3(.9375f,1,1);tag.hit.width=300;tag.hit.x+=10;}
            stage.Paper(1470,1050,840,48,"1E1B18",290);titleTouch=TouchControls.Active;titleHint=stage.Label(data.Say(titleTouch?"HINT_CONTROLS_TOUCH":"HINT_CONTROLS"),1470,1050,832,48,25,292,"F3E9D2");
        }
        void Dialogue(int index,List<string> ids,Action finished)
        {
            ClearScreen();storyIds=ids;afterStory=finished;screen=ScreenId.Story;round=index;profile=data.profiles[index];BaseScene(true,false,false);
            storyLeft=new FaceRig(stage,"kaoru",480,520,190,10);shownOpponent=profile.id;storyRight=new FaceRig(stage,profile.id,1440,520,190,10);
            stage.Paper(960,910,1700,240,"F3E9D2",200);stage.Paper(120,910,18,240,"D2462F",202);
            stage.Paper(295,775,290,66,"1E1B18",204);speakerText=stage.Label("",295,775,280,64,38,206,"F3E9D2",1);
            foreach(int x in new[]{140,1780})stage.Paper(x,812,26,26,"C9A24A",204,Shape.Ellipse);
            storyText=stage.Label("",960,912,1600,205,TouchControls.Small?62.5f:50,204,"1E1B18",1);storyText.alignment=TextAlignmentOptions.MidlineLeft;
            storyArrow=stage.Label("▼",1750,1000,60,55,34,206).transform.parent;lineNumber=0;ReadLine();
        }
        void ReadLine()
        {
            string id=storyIds[lineNumber++];fullLine=data.Say(id);string speaker=data.Speaker(id);
            speakerText.text=speaker=="kaoru"?"カオル":speaker=="ana"?"寿アナ":speaker=="kaicho"?"松田会長":Array.Find(data.profiles,p=>p.id==speaker).name;
            if(speaker!="ana"&&speaker!="kaicho"&&speaker!="kaoru"&&speaker!=shownOpponent){
                storyRight.Remove();storyRight=new FaceRig(stage,speaker,1440,520,190,10);shownOpponent=speaker;
            }
            storyLeft.Dim(speaker!="kaoru");storyRight.Dim(speaker!=shownOpponent);
            storyText.text=fullLine;letters=0;storyText.maxVisibleCharacters=0;
        }
        partial void OtherScreens()
        {
            if(sandbox)return;
            if(screen==ScreenId.Title){
                if(titleTouch!=TouchControls.Active){titleTouch=TouchControls.Active;titleHint.text=data.Say(titleTouch?"HINT_CONTROLS_TOUCH":"HINT_CONTROLS");}
                input.Tick(Time.deltaTime,ref face);titleFace.Pose(face,Time.deltaTime);
#if !UNITY_WEBGL && !UNITY_EDITOR
                // Windows/Mac builds: Esc on the title screen quits (during a match Esc still pauses).
                if(Input.GetKeyDown(KeyCode.Escape))Application.Quit();
#endif
            }
            if(screen==ScreenId.Story){
                storyArrow.localPosition=new Vector3(1750,-1000+8*Mathf.Sin(FxClock.Stepped*Mathf.PI*2/.6f));
                storyLeft.Pose(default,Time.deltaTime);storyRight.Pose(default,Time.deltaTime);
                letters=save.textSpeed==3?fullLine.Length:letters+Time.deltaTime*TextRates[save.textSpeed];storyText.maxVisibleCharacters=(int)letters;
                if(Advance)AdvanceStory();
                return;
            }
            if(resultFace!=null)resultFace.Pose(resultExpression,Time.deltaTime);
            if(nextPhoto)nextPhoto.localScale=Vector3.one*(1.02f-.02f*Mathf.Cos(Time.time*Mathf.PI*2));
            UpdateTags();
        }
        void AdvanceStory()
        {
            sound.Play("CLICK");
            if(letters<fullLine.Length){letters=fullLine.Length;storyText.maxVisibleCharacters=fullLine.Length;}
            else if(lineNumber<storyIds.Count)ReadLine();
            else afterStory();
        }
        void UpdateTags()
        {
            bool enter=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
            Vector2 cursor=TouchControls.Active?TouchControls.Point:Stage.CursorPixel();
            for(int i=0;i<tags.Count;i++){
                var tag=tags[i];if(tag.action==null)continue;
                bool over=tag.hit.Contains(cursor);
                float k=1-Mathf.Exp(-Time.unscaledDeltaTime*24);
                tag.root.localRotation=Quaternion.Lerp(tag.root.localRotation,Quaternion.Euler(0,0,over?2.5f:0),k);
                tag.paper.color=Color.Lerp(tag.paper.color,over?Stage.ColorOf("E0B232"):Color.white,k);
                tag.paper.transform.GetChild(0).localPosition=tag.shadowOrigin*(over&&Input.GetMouseButton(0)?.5f:1);
                if(over&&(Input.GetMouseButtonUp(0)||TouchControls.Tap)||enter&&i==0&&screen!=ScreenId.OnlineCode){sound.Play("CLICK");tag.action();break;}
            }
        }
        FaceRig Photo(FaceState pose,string id,float x,float y,float radius,int z,float bottom,Transform parent=null)
        {
            var rig=new FaceRig(stage,id,x,y,radius,z,parent);rig.TrimBody(bottom-y);rig.Pose(pose,1);rig.Pose(pose,.08f);
            return rig;
        }
        partial void ResultOpened()
        {
            if(mobileHud)mobileHud.gameObject.SetActive(false);
            screen=ScreenId.Result;tags.Clear();screenFx.Focus=screenFx.Heart=screenFx.Blue=0;
            bool win=rules.Phase==Phase.Win;FinishLog(win);sound.Music(win?"JINGLE_WIN":"JINGLE_LOSE");
            string title=Titles.For(win,brain.Laughed,rules.Given,rules.Taken,rounds[rounds.Count-1].decision.reason);
            if(!save.titles.Contains(title))save.titles.Add(title);
            if(mode==GameMode.Story){
                Tournament.Result(profile.id,win,save.defeated,ref save.losses[round]);
                save.stage=Tournament.Next(data.profiles,save.defeated);
                if(round==5&&win)save.endingPending=true;
            }
            save.Store();
            stage.Art("FX_SPOT_TITLE",960,540,1920,1080,190);
            var shade=stage.Paper(960,540,1990,1130,"1E1B18",192);shade.color=new Color(1,1,1,.35f);
            stage.Paper(960,490,1440,820,"FBF6EA",194,layer:Layer.P);
            stage.Paper(960,90,1438,18,"D2462F",196);
            foreach(int x in new[]{264,1656})foreach(int y in new[]{106,872})stage.Paper(x,y,26,26,"C9A24A",198,Shape.Ellipse);
            var seal=stage.Group("落款",390,225);seal.localRotation=Quaternion.Euler(0,0,8);
            stage.Paper(0,0,180,180,win?"D2462F":"1F3557",200,Shape.Rect,seal);
            stage.Label(win?"勝":"負",0,0,180,180,120,202,"F3E9D2",3,seal);
            StartCoroutine(Stamp(seal));
            string[] roles={"（五歳）","（幼なじみ）","（大会十二連覇）","（町内会会計）","（自称・名探偵）","（鏡の間）"};
            var vs=stage.Label("対　"+profile.name+roles[round],975,206,870,74,40,200,"1E1B18",3);vs.alignment=TextAlignmentOptions.MidlineLeft;
            string caption="称号『"+title+"』";
            int[] angles={-4,3,-2,5,-3,2,-5,4,-1,3,-4,2};
            for(int i=0;i<caption.Length;i++){
                var tile=stage.Group("切り文字",571+i*66,291);tile.localRotation=Quaternion.Euler(0,0,angles[i%12]);
                stage.Paper(0,0,62,62,"1E1B18",200,Shape.Rect,tile);
                stage.Label(caption[i].ToString(),0,0,64,68,42,202,"E0B232",2,tile);
            }
            resultExpression=new FaceState{mouth=win?-.6f:.6f,brow=win?.5f:-.2f,sweat=win?.5f:0};
            resultFace=Photo(resultExpression,profile.id,1530,231,85,205,335);
            stage.Label(data.Say("RES_OPP_"+profile.id+(win?"_WIN":"_LOSE")),1510,353,315,54,26,260,"1E1B18",3);
            stage.Label(data.Say("RES_PHOTO_HEADER"),430,386,220,48,30,205,"1E1B18",3);
            int start=Math.Max(0,rounds.Count-5);
            for(int i=start;i<rounds.Count;i++){
                var r=rounds[i];var photo=stage.Group("証拠写真",440+(i-start)*247,535);photo.localRotation=Quaternion.Euler(0,0,(i%3-1)*2.5f);
                stage.Paper(0,0,220,250,"FBF6EA",204,Shape.Rect,photo);
                stage.Paper(0,-14,198,189,"5D6B73",206,Shape.Rect,photo);
                Photo(r.face,"kaoru",0,-14,58,208,78,photo);
                stage.Paper(0,-122,78,26,"EDE3C4",262,Shape.Rect,photo);
                stage.Label($"{i+1}回目　{(r.joker?"JOKER":"♥7")}",0,99,216,48,23,264,"1E1B18",1,photo);
            }
            stage.Paper(960,782,1260,196,"F3E9D2",268);
            var heading=stage.Label(profile.name+"の手帳",960,714,1208,42,32,270,"D2462F",3);heading.alignment=TextAlignmentOptions.MidlineLeft;
            start=Math.Max(0,rounds.Count-4);
            for(int i=start;i<rounds.Count;i++){
                float y=754+(i-start)*32;stage.Paper(960,y+16,1200,1,"C5BCA6",270);
                var line=stage.Label(rounds[i].memo,960,y,1190,40,26,272);line.alignment=TextAlignmentOptions.MidlineLeft;
            }
            TagButton(415,985,data.Say("BTN_NEXT"),()=>AfterResult(win));
            TagButton(795,985,data.Say("BTN_RETRY"),()=>RetryMatch());
            if(!TouchControls.Mobile)TagButton(1175,985,data.Say("BTN_SAVE"),SaveShot);
            TagButton(1555,985,data.Say("BTN_POST"),()=>Share(title));
        }
    }
}
