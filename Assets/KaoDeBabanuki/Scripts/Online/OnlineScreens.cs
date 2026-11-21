using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Fx;
using KaoDeBabanuki.Online;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        string serverUrl;
        string ServerUrl
        {
            get {
                if(serverUrl!=null)return serverUrl;
                serverUrl=JsonUtility.FromJson<OnlineConfig>(Resources.Load<TextAsset>("Data/online").text).serverUrl??"";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if(string.IsNullOrWhiteSpace(serverUrl))serverUrl="ws://localhost:8787";
#endif
                return serverUrl;
            }
        }
        bool OnlineScreen=>screen>=ScreenId.OnlineEntry;
        IOnlineSocket socket;
        MatchSession session=new MatchSession();
        Packet request;
        string token="",digits="",waitMessage="",countedMatch="";
        bool connected,peerGone,pickSent,forfeitResult;
        float nextConnect,reconnectEnd,nextPing,nextFace,waitSince,blendTime,nextTitle;
        TextMeshProUGUI onlineText,timerText;
        Transform timerPaper;
        FaceState fromFace,toFace;
        Vector2 remoteCursor;
        int timerSecond=-1,timerTurn=-1;
        int remoteSide=-1,lastPhotoTurn=-1;
        readonly List<RoundRecord> onlinePhotos=new List<RoundRecord>();
        static float Now=>Time.realtimeSinceStartup;
        void DisposeSocket(){socket?.Dispose();socket=null;connected=false;}
        void OnDestroy(){DisposeSocket();}
        void CloseOnline()
        {
            if(connected)Send(new Packet("leave"));
            DisposeSocket();token="";request=null;nextConnect=reconnectEnd=nextTitle=0;
            session=new MatchSession();
        }
        void OnlinePage(ScreenId page,string heading)
        {
            ClearScreen();screen=page;BaseScene(false,false,true);
            stage.Paper(960,530,1640,940,"F3E9D2",94);
            stage.Label(heading,960,170,1470,125,64,98,"1E1B18",3);
            onlineText=stage.Label("",960,319,1450,130,46,100);
        }
        void OnlineEntry(string message="",bool lobby=false)
        {
            Application.runInBackground=true;CloseOnline();waitMessage="";
            // SPEC-QUESTION: Q-008. Let players choose how to find their next opponent.
            OnlinePage(lobby?ScreenId.OnlineWait:ScreenId.OnlineEntry,lobby?"待合室":data.Say("ONLINE_TITLE"));
            onlineText.text=message;
            TagButton(520,595,data.Say("ONLINE_ROOM_CREATE"),()=>Seek("room_create"));
            TagButton(960,595,data.Say("ONLINE_ROOM_JOIN"),CodePage);
            TagButton(1400,595,data.Say("ONLINE_RANDOM"),()=>Seek("queue_join"));
            TagButton(960,877,"タイトルへ",Title);
        }
        void CodePage()
        {
            digits="";OnlinePage(ScreenId.OnlineCode,data.Say("ONLINE_CODE_ENTER"));NumberText();
            for(int i=0;i<10;i++){
                int digit=i;
                TagButton(320+320*(i%5),515+145*(i/5),i.ToString(),()=>Digit(digit));
            }
            TagButton(520,865,"消す",Erase);TagButton(960,865,"決定",JoinCode);
            TagButton(1400,865,data.Say("ONLINE_CANCEL"),()=>OnlineEntry());
        }
        void NumberText()=>onlineText.text=digits.PadRight(4,'＿');
        void Digit(int n){if(digits.Length<4)digits+=n;NumberText();}
        void Erase(){if(digits.Length>0)digits=digits.Substring(0,digits.Length-1);NumberText();}
        void JoinCode(){if(digits.Length==4)Seek("room_join");}
        void Seek(string type)
        {
            CloseOnline();OnlinePage(ScreenId.OnlineWait,data.Say("ONLINE_TITLE"));
            waitMessage=type=="queue_join"?"ONLINE_SEARCHING":"ONLINE_WAITING_ROOM";waitSince=Now;
            request=new Packet(type){code=digits};
            TagButton(960,810,data.Say("ONLINE_CANCEL"),()=>OnlineEntry());
            OpenSocket();
        }
        void OpenSocket(){DisposeSocket();nextConnect=0;socket=new OnlineSocket();socket.Connect(ServerUrl);}
        void Send(Packet message){if(connected)socket.Send(JsonUtility.ToJson(message));}
        void Lost()
        {
            DisposeSocket();
            if(session.State==TurnState.Lobby||string.IsNullOrEmpty(token)){Disconnected();return;}
            if(reconnectEnd==0)reconnectEnd=Now+15;
            session.Waiting=true;nextConnect=Now+1;
            if(onlineText)onlineText.text=data.Say("ONLINE_RECONNECT");
        }
        void Disconnected()
        {
            CloseOnline();OnlinePage(ScreenId.OnlineWait,data.Say("ONLINE_TITLE"));
            waitMessage="";onlineText.text=data.Say("ONLINE_DISCONNECTED");nextTitle=Now+2;
        }
        // SPEC-QUESTION: Q-007. The server clock continues while local controls are paused.
        void PumpOnline()
        {
            if(nextTitle>0&&Now>=nextTitle){nextTitle=0;Title();return;}
            if(reconnectEnd>0&&Now>=reconnectEnd){Disconnected();return;}
            if(nextConnect>0&&Now>=nextConnect)OpenSocket();
            string raw;
            while(socket!=null&&(raw=socket.Poll())!=null){
                if(raw=="open"){connected=true;nextPing=Now+5;Send(new Packet("hello"){version=1,token=token});}
                else if(raw=="close")Lost();
                else HandleOnline(JsonUtility.FromJson<Packet>(raw));
            }
            if(connected&&Now>=nextPing){nextPing=Now+5;Send(new Packet("ping"));}
        }
        void UpdateOnline()
        {
            PumpOnline();
            if(!OnlineScreen)return;
            if(screen==ScreenId.OnlinePlay){
                if(overlay){UpdateTags();return;}
                if(PauseTap||Input.GetKeyDown(KeyCode.Escape)){
                    overlay=stage.Group("対戦中の一時停止",0,0);
                    stage.Paper(960,540,1300,480,"F3E9D2",285,parent:overlay);
                    stage.Label("相手の手番と残り時間は進みます",960,440,1120,90,44,287,parent:overlay);
                    TagButton(730,660,data.Say("PAUSE_RESUME"),()=>{Destroy(overlay.gameObject);overlay=null;tags.Clear();resumeFrame=Time.frameCount;},overlay);
                    TagButton(1200,660,data.Say("ONLINE_CANCEL"),()=>OnlineEntry(),overlay);
                    return;
                }
                OnlinePlayFrame();return;
            }
            if(screen==ScreenId.OnlineCode){
                for(int i=0;i<10;i++)if(Input.GetKeyDown(KeyCode.Alpha0+i)||Input.GetKeyDown(KeyCode.Keypad0+i))Digit(i);
                if(Input.GetKeyDown(KeyCode.Backspace))Erase();
                if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){JoinCode();return;}
            }
            if(screen==ScreenId.OnlineWait&&waitMessage!="")
                onlineText.text=data.Say(waitMessage).Replace("{sec}",Mathf.FloorToInt(Now-waitSince).ToString());
            UpdateTags();
        }
        void HandleOnline(Packet m)
        {
            switch(m.type){
                case "hello":
                    token=m.token;reconnectEnd=0;
                    if(request!=null){Send(request);request=null;}return;
                case "ping":Send(new Packet("pong"));return;
                case "error":
                    if(m.code=="SESSION"){Disconnected();return;}
                    OnlineEntry(data.Say("ONLINE_ERR_"+m.code));return;
                case "room_created":
                    waitMessage="";onlineText.text=data.Say("ONLINE_CODE_SHOW").Replace("{code}",m.code)+"\n"+data.Say("ONLINE_WAITING_ROOM");return;
                case "face":
                    fromFace=rivalFace;toFace=new FaceState{gazeX=m.gazeX,gazeY=m.gazeY,expr=m.expr,mouth=m.expr,
                        brow=m.expr*(m.expr<0?-.9f:.2f),sweat=m.sweat,blush=m.blush};blendTime=Now;return;
                case "cursor":remoteSide=m.side;remoteCursor=new Vector2(m.x,m.y);return;
                case "peer_left":
                    peerGone=true;
                    if(screen==ScreenId.OnlineResult && !forfeitResult)OnlineEntry(lobby:true);
                    return;
                case "matched":
                    sound.Play("MATCHED");timerTurn=-1;
                    onlinePhotos.Clear();lastPhotoTurn=-1;peerGone=false;session.Apply(m,Now);break;
                case "deal":
                    if(screen!=ScreenId.OnlinePlay){
                        ClearScreen();screen=ScreenId.OnlinePlay;sound.Music("BGM_MATCH");
                        BuildMatchStage("kaoru",data.Say("ONLINE_OPPONENT"),0,true);
                        timerPaper=stage.Group("残り秒数",1590,210);
                        stage.Paper(0,0,260,62,"1E1B18",161,parent:timerPaper);
                        timerText=stage.Label("",0,0,250,60,33,163,"F3E9D2",1,timerPaper);
                        onlineText=stage.Label("",960,306,1500,90,45,180,"FBF6EA",1);
                        rivalFace=fromFace=toFace=default;
                    }
                    session.Apply(m,Now);Table(session.Defense);pickSent=false;remoteSide=-1;
                    remoteCursor=new Vector2(1180,375);
                    onlineText.text=m.turn==1?data.Say("ONLINE_MATCHED"):"";
                    Announce(session.Defense?"DEF_START":"ATK_START");return;
                case "waiting_peer":session.Apply(m,Now);onlineText.text=data.Say("ONLINE_RECONNECT");return;
                case "decide":
                    session.Apply(m,Now);remoteSide=hover=m.side;EventFx("DECIDE",m.side);
                    if(session.Defense&&lastPhotoTurn!=session.Turn){
                        onlinePhotos.Add(new RoundRecord{face=face});lastPhotoTurn=session.Turn;EventFx("SNAPSHOT",m.side);
                    }
                    sound.Play("TENSION");return;
                case "result":
                    session.Apply(m,Now);bool joker=m.card=="JOKER";
                    if(session.Defense&&onlinePhotos.Count>0)onlinePhotos[onlinePhotos.Count-1].joker=joker;
                    Announce(session.Defense?(joker?"GOT_JOKER":"GOT_SAFE"):(joker?"YOU_JOKER":"YOU_SAFE"));
                    sound.Play(joker?"JOKER":"PAIR");StartCoroutine(OnlineDraw(m));return;
                case "finished":
                    bool wasPlaying=screen==ScreenId.OnlinePlay;
                    session.Apply(m,Now);
                    if(m.match!=countedMatch){
                        countedMatch=m.match;if(session.Seat==m.winner)save.onlineWins++;else save.onlineLosses++;save.Store();
                    }
                    if(wasPlaying&&!m.forfeit&&!rotateCover)StartCoroutine(DelayedResult(m.forfeit));
                    else OnlineResult(m.forfeit);
                    return;
            }
        }
        IEnumerator OnlineDraw(Packet m)
        {
            yield return Draw(m.side,session.Defense,m.card=="JOKER");
            EventFx(m.pair?"PAIR":"JOKER",m.side);
            if(!m.pair){
                int sounded=0;
                for(float t=0;t<.55f;t+=Time.deltaTime){
                    int count=Mathf.Min(m.swaps,1+(int)(t/.55f*m.swaps));
                    while(sounded<count){sound.Play("SHUFFLE");sounded++;}
                    float angle=t/.55f*m.swaps*Mathf.PI;
                    for(int i=0;i<2;i++)SetCard(i,"BACK",1180+(i==0?-1:1)*120*Mathf.Cos(angle),600+(i==0?-1:1)*45*Mathf.Sin(angle),166,235,0);
                    yield return null;
                }
            }
        }
        IEnumerator DelayedResult(bool forfeit){yield return new WaitForSeconds(.95f);if(peerGone&&!forfeit)OnlineEntry(lobby:true);else OnlineResult(forfeit);}
        static float Hundredths(float n)=>Mathf.Round(n*100)/100;
        void OnlinePlayFrame()
        {
            float dt=Time.deltaTime;
            TickFace(dt,session.Joker,remoteSide==session.Joker,1,session.Defense&&!session.Waiting);
            float k=Mathf.Clamp01((Now-blendTime)/.1f);
            rivalFace.gazeX=Mathf.Lerp(fromFace.gazeX,toFace.gazeX,k);rivalFace.gazeY=Mathf.Lerp(fromFace.gazeY,toFace.gazeY,k);
            rivalFace.mouth=Mathf.Lerp(fromFace.mouth,toFace.mouth,k);rivalFace.brow=Mathf.Lerp(fromFace.brow,toFace.brow,k);
            rivalFace.sweat=Mathf.Lerp(fromFace.sweat,toFace.sweat,k);rivalFace.blush=Mathf.Lerp(fromFace.blush,toFace.blush,k);
            rival.Pose(rivalFace,dt);MobileHud();
            if(Time.time>=subtitleEnd)strip.gameObject.SetActive(false);
            int remaining=session.Remaining(Now);
            timerPaper.gameObject.SetActive(remaining<=5&&!session.Waiting&&session.State==TurnState.Playing);
            if(timerPaper.gameObject.activeSelf&&remaining>0&&(timerTurn!=session.Turn||remaining!=timerSecond)){
                sound.Play("TIMER");timerTurn=session.Turn;timerSecond=remaining;
            }
            timerText.text=data.Say("ONLINE_TIMER").Replace("{sec}",remaining.ToString());
            if(session.Waiting)return;
            if(Now-session.Start>1&&session.State==TurnState.Playing)onlineText.text="";
            if(session.Defense){
                Vector2 tip=remoteSide<0?new Vector2(Mathf.Clamp(remoteCursor.x-220,630,1250),Mathf.Clamp(remoteCursor.y+160,550,765)):Tip(remoteSide);
                Arm(tip);
            }
            if(session.State!=TurnState.Playing)return;
            if(!session.Defense){
                int tap=TouchControls.Tap?CardAt(TouchControls.Point,false):-1;
                bool pick=TouchControls.Active?tap>=0&&hover==tap:Confirm;
                hover=TouchControls.Active?(tap>=0?tap:hover):CardAt(input.Cursor,false);
                Vector2 pt=TouchControls.Active?new Vector2(1060+240*hover,722):input.Cursor;
                hand.gameObject.SetActive(!TouchControls.Active||hover>=0);
                hand.localPosition=new Vector3(pt.x,-pt.y);
                bamboo.gameObject.SetActive(hand.gameObject.activeSelf);Segment(bamboo,new Vector2(pt.x,1080),pt,18);
                for(int i=0;i<2;i++){
                    frames[i].gameObject.SetActive(hover==i);
                    frames[i].transform.localPosition=new Vector3(1060+240*i,-572);
                    SetCard(i,"BACK",1060+240*i,hover==i?572:600,166,235,0);
                }
                if(pick&&!pickSent&&hover>=0&&session.CanPick(Now)){
                    Send(new Packet("pick"){turn=session.Turn,side=hover});pickSent=true;
                }
            }
            if(Now<nextFace)return;
            nextFace=Now+1f/15;
            Send(new Packet("face"){turn=session.Turn,gazeX=Hundredths(face.gazeX),gazeY=Hundredths(face.gazeY),
                expr=Hundredths(face.expr),sweat=Hundredths(face.sweat),blush=Hundredths(face.blush)});
            if(!session.Defense)Send(new Packet("cursor"){turn=session.Turn,side=hover,x=input.Cursor.x,y=input.Cursor.y});
        }
        void OnlineResult(bool forfeit)
        {
            forfeitResult=forfeit;
            bool win=session.Winner==session.Seat;
            if(screen!=ScreenId.OnlineResult)sound.Music(win?"JINGLE_WIN":"JINGLE_LOSE");
            OnlinePage(ScreenId.OnlineResult,win?"勝ち":"負け");
            string result=win?"勝ち":"負け";
            onlineText.text=(forfeit&&win?data.Say("ONLINE_OPPONENT_LEFT")+"\n":"")+"ジョーカーを引かせた "+session.Given+"回";
            stage.Label(data.Say("ONLINE_RECORD").Replace("{win}",save.onlineWins.ToString()).Replace("{lose}",save.onlineLosses.ToString()),960,420,1100,80,46,120);
            int start=Math.Max(0,onlinePhotos.Count-5);
            for(int i=start;i<onlinePhotos.Count;i++){
                var photo=stage.Group("勝負顔",450+250*(i-start),620);
                stage.Paper(0,0,220,225,"FBF6EA",125,parent:photo);
                Photo(onlinePhotos[i].face,"kaoru",0,-18,55,128,67,photo);
                stage.Label(onlinePhotos[i].joker?"JOKER":"♥7",0,90,180,32,24,185,parent:photo);
            }
            TagButton(400,870,data.Say("BTN_RETRY"),()=>{
                if(peerGone){OnlineEntry(lobby:true);return;}
                Send(new Packet("rematch"));onlineText.text=data.Say("ONLINE_REMATCH_WAIT");
            });
            TagButton(760,870,data.Say("ONLINE_CANCEL"),()=>OnlineEntry(lobby:true));
            if(!TouchControls.Mobile)TagButton(1120,870,data.Say("BTN_SAVE"),SaveShot);
            TagButton(1480,870,data.Say("BTN_POST"),()=>{
                var message=data.Say("ONLINE_SHARE_TEXT").Replace("{result}",result).Replace("{n}",session.Given.ToString());
                Application.OpenURL("https://twitter.com/intent/tweet?text="+Uri.EscapeDataString(message));
            });
        }
    }
}
