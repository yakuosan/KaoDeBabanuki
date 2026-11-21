using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Audio;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Fx;
using KaoDeBabanuki.Match;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        readonly Rng rng=new Rng(Environment.TickCount);
        GameData data;
        SfxSynth sound;
        OpponentProfile profile;
        OpponentBrain brain;
        MatchRules rules;
        FeatureSampler sampler;
        FaceRig rival;
        FaceState rivalFace;
        SpriteRenderer[] cards=new SpriteRenderer[2],arm=new SpriteRenderer[3],pins=new SpriteRenderer[2],frames=new SpriteRenderer[2];
        SpriteRenderer defSign,atkSign,laughBar;
        TextMeshProUGUI speech,score,hint;
        Transform hand,readingTag,matchLogo,hintPaper;
        SpriteRenderer bamboo;float rodX;
        int round,touch=-1,hover=-1;
        bool playing,defending,observe,tutorialDone;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        bool human;
        int forced=-1;
#else
        const bool human=false;
        const int forced=-1;
#endif
        float heartbeat;
        readonly List<RoundRecord> rounds=new List<RoundRecord>();
        sealed class RoundRecord { public FaceState face;public string reason,memo;public Decision decision;public bool joker,laugh; }
        void Boot(){data=new GameData(rng);sound=new SfxSynth(gameObject,productionMusicLoops);save=SaveData.Load();sound.Volume=save.seVolume/10f;sound.MusicVolume=save.bgmVolume/10f;tutorialDone=save.tutorialCompleted;screenFx=Camera.main.gameObject.AddComponent<StageLight>();Title();}
        int Deal()=>forced<0?rng.Next(0,2):forced;
        static string Side(int side)=>side==0?"左":"右";
        bool InputReady=>!rotateCover&&!paused&&Time.frameCount!=resumeFrame;
        bool Confirm=>InputReady&&(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)||Input.GetMouseButtonDown(0));
        bool Advance=>Confirm||(InputReady&&TouchControls.Tap)||(InputReady&&Input.GetKeyDown(KeyCode.Space));
        void StartMatch(int index)
        {
            StopAllCoroutines();ClearScreen();screen=ScreenId.Match;sandbox=false;playing=true;round=index;profile=data.profiles[index].ForMatch(save.habit);
            if(mode==GameMode.Daily)daily.Apply(profile);
            sound.Music(index==5?"BGM_FINAL":"BGM_MATCH");
            brain=new OpponentBrain(profile,rng);RestoreLearning();rules=new MatchRules(Deal());rounds.Clear();rivalFace=default;
            BuildMatchStage(profile.id,profile.name,index,false);StartCoroutine(Play());
        }
        void BuildMatchStage(string avatar,string opponentName,int index,bool network)
        {
            stage.Art("BG_STAGE",960,540,1920,1080,0);
            rival=new FaceRig(stage,avatar,1180,375,140,10);
            rival.SweatDrop=()=>sound.Play("SWEAT");
            if(network)rival.OnlineTie();
            stage.Art("FG_KOTATSU",960,540,1920,1080, 60,shadow:Layer.P);
            for(int i=0;i<2;i++)
            {
                frames[i]=stage.Paper(0,0,178,240,"E0B232",62);
                cards[i]=stage.Art("CARD_BACK",0,0,188,266,72+i*2,shadow:Layer.Pm);
            }
            string cloth=new[]{"E0B232","2B2B30","F3E9D2","7A6A58","A8875A","BFD0E6"}[index];
            string skin=new[]{"F6D6BC","E9C19E","E8C6A8","F0CBAE","D9A982","BFD0E6"}[index];
            for(int i=0;i<3;i++)arm[i]=stage.Paper(0,0,60,40,i==0?cloth:skin,66+i*2,Shape.Rect,layer:Layer.P);
            for(int i=0;i<2;i++)pins[i]=stage.Paper(0,0,26,26,"C9A24A",71,Shape.Ellipse);
            hand=stage.Group("カオルの手",0,0);
            bamboo=stage.Paper(0,0,18,800,"C9A26B",76,Shape.Rect);rodX=960;
            stage.Paper(0,70,68,44,"E7E3D6",78,Shape.Rect,hand);
            stage.Paper(0,45,60,60,"F2CDAE",80,Shape.Ellipse,hand);
            stage.Paper(0,22,18,48,"F2CDAE",82,Shape.Ellipse,hand);
            stage.Art("FG_CURTAIN",960,540,1920,1080,84);
            stage.Art("FX_SPOT",960,540,1920,1080,86);
            CreateWipe(network);matchLogo=stage.Art("KTV",180,70,360,140,160).transform;
            defSign=stage.Art("UI_DEF",960,540,1920,1080,160);
            atkSign=stage.Art("UI_ATK",960,540,1920,1080,160);
            if(!network){
                stage.Art("BUBBLE",1605,245,540,220,160,shadow:Layer.Pu);
                speech=stage.Label("",1635,248,410,145,34,162,"1E1B18",1);
                speech.enableAutoSizing=true;speech.fontSizeMin=25;speech.fontSizeMax=34;
            }
            stage.Paper(1630,591,380,62,"1E1B18",160);
            stage.Paper(1452,591,16,62,"E0B232",162);
            stage.Label(opponentName,1630,591,365,70,TouchControls.Small?46.25f:37,164,"F3E9D2",1);
            if(!network && profile.laughWeak>0){
                stage.Paper(1590,647,300,22,"1E1B18",160);laughBar=stage.Paper(1590,647,300,18,"E0B232",162);
                stage.Label("笑い",1784,647,90,42,24,164,"F3E9D2");
            }else laughBar=null;
            readingTag=null;
            if(!network){
                readingTag=stage.Group("読み札",1630,profile.laughWeak>0?700:660);
                stage.Paper(0,0,380,48,"F3E9D2",160,parent:readingTag);
                stage.Paper(-175,0,16,16,"C9A24A",164,Shape.Ellipse,readingTag);
                stage.Label(profile.ReadingTag(),7,0,350,48,TouchControls.Small?30:24,162,parent:readingTag);
            }
            stage.Paper(1645,109,TouchControls.Small?464:430,TouchControls.Small?90:50,"EDE3C4",160);
            score=stage.Label("",1645,109,450,TouchControls.Small?88:58,TouchControls.Small?32.5f:26,162,"1E1B18",1);
            hintPaper=stage.Paper(1465,1050,844,48,"1E1B18",160).transform;
            hint=stage.Label("",1465,1050,840,48,24,162,"F3E9D2",1);
            MatchOpened();
        }
        partial void RestoreLearning();
        partial void MatchOpened();
        partial void OtherScreens();
        partial void DebugKeys();
        partial void FinishLog(bool win);
        partial void AttackTell(float dt,float elapsed,bool joker);
        partial void RecordDecision(Decision decision,double[] signals,int truth,bool laughed,RoundRecord record);
        partial void LearnBubble();
        partial void EventFx(string id,int side);
        partial void GameUpdate()
        {
            if(OnlineScreen){UpdateOnline();return;}
            if(playing&&(Input.GetKeyDown(KeyCode.Escape)||(!paused&&PauseTap))){if(paused)Resume();else Pause();return;}
            if(paused){UpdateTags();return;}
            DebugKeys();UpdateLaughResponse();
            if(!playing){OtherScreens();return;}
            float dt=Time.deltaTime;
            TickFace(dt,rules.Joker,defending&&touch==rules.Joker,profile.pressure,defending);
            MobileHud();HeartbeatEffect();UpdateBroadcast(dt);rival.Pose(rivalFace,dt);
            if(observe){
                sampler.Tick(dt,touch,sampleDwell,input.Cursor.x,face);
                if(human&&Confirm)manualPick=CardAt(input.Cursor,true);
            }
            if(laughBar)Gauge(laughBar,brain.Laugh,1440,300);
            heartbeat-=dt;if(face.nervous>.7f&&heartbeat<=0){sound.Play("HEARTBEAT");heartbeat=Mathf.Lerp(.9f,.5f,(face.nervous-.7f)/.3f);}
            if(!defending){
                hand.gameObject.SetActive(!TouchControls.Active||hover>=0);bamboo.gameObject.SetActive(hand.gameObject.activeSelf);
            }
            if(hand.gameObject.activeSelf){
                var point=TouchControls.Active?new Vector2(1060+240*hover,725):input.Cursor;
                hand.localPosition=new Vector3(point.x,-point.y);
                rodX=Mathf.Lerp(rodX,point.x,1-Mathf.Exp(-dt/.15f));
                Segment(bamboo,new Vector2(rodX,1080),point+Vector2.up*66,18);
            }
        }
        bool sampleDwell;
        int manualPick=-1;
        void SetCard(int i,string id,float x,float y,float w,float h,float angle)
        {
            var card=cards[i];var sprite=stage.art.Get("CARD_"+id);
            if(card.sprite!=sprite){card.sprite=sprite;card.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite=PaperShadow.Get(sprite,Layer.Pm);}
            card.transform.localPosition=new Vector3(x,-y);
            card.transform.localScale=new Vector3(w/sprite.bounds.size.x,h/sprite.bounds.size.y,1);
            card.transform.localRotation=Quaternion.Euler(0,0,angle);
        }
        void Table(bool defense)
        {
            defending=defense;touch=-1;sampleDwell=false;hover=-1;rivalFace=default;
            defSign.gameObject.SetActive(defense);atkSign.gameObject.SetActive(!defense);
            if(readingTag)readingTag.gameObject.SetActive(defense);
            hand.gameObject.SetActive(!defense);bamboo.gameObject.SetActive(!defense);
            foreach(var r in arm)r.gameObject.SetActive(defense);foreach(var r in pins)r.gameObject.SetActive(defense);
            for(int i=0;i<2;i++){
                frames[i].gameObject.SetActive(false);
                SetCard(i,defense?(i==(OnlineScreen?session.Joker:rules.Joker)?"JOKER":"HEART7"):"BACK",defense?840+i*240:1060+i*240,defense?905:600,defense?188:166,defense?266:235,defense?(i==0?6:-6):0);
            }
            score.text=OnlineScreen?data.Say("ONLINE_TITLE"):$"第{round+1}試合{(TouchControls.Small?"\n":"　")}引かせた {rules.Given}／引いた {rules.Taken}";
            hint.text=data.Say(defense?"HINT_CONTROLS":"HINT_ATTACK");
        }
        void Speak(string key)
        {
            string line=data.Say(profile.id+"_"+key);
            if(line=="（しゃぼん玉を吹く）"){speech.text="";EventFx("BUBBLE",hover);}
            else speech.text=line;
        }
        void Arm(Vector2 tip)
        {
            Vector2 shoulder=new Vector2(1090,540),elbow=Vector2.Lerp(shoulder,tip,.45f)+new Vector2(50,30);
            Vector2 knuckle=Vector2.Lerp(elbow,tip,.78f);
            Segment(arm[0],shoulder,elbow,66);Segment(arm[1],elbow,knuckle,46);Segment(arm[2],knuckle,tip,22);
            pins[0].transform.localPosition=new Vector3(shoulder.x,-shoulder.y);pins[1].transform.localPosition=new Vector3(elbow.x,-elbow.y);
        }
        static void Segment(SpriteRenderer piece,Vector2 a,Vector2 b,float thick)
        {
            Vector2 mid=(a+b)*.5f,d=b-a;
            piece.transform.localPosition=new Vector3(mid.x,-mid.y);
            piece.transform.localScale=new Vector3(d.magnitude/2.26f,thick/2.26f,1);
            piece.transform.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        }
        static Vector2 Tip(int i)=>new Vector2(840+240*i,765);
        IEnumerator Play()
        {
            if(round==5){
                Table(true);Arm(new Vector2(1090,540));Speak("HOVER");
                EventFx("MIRROR_ENTER",0);yield return new WaitForSeconds(1.5f);
            }
            while(true){
                Table(true);Arm(new Vector2(1090,540));sampler=new FeatureSampler();
                if(round==0&&!tutorialDone){yield return Tutorial();tutorialDone=save.tutorialCompleted=true;save.Store();}
                if(save.NeedsTomeTutorial(profile.id)){
                    yield return TomeTutorial();
                    save.tomeTutorialCompleted=true;
                    save.Store();
                }
                yield return Defense();
                if(rules.Phase==Phase.Lose)break;
                yield return Shuffle(false);
                Table(false);yield return Attack();
                if(rules.Phase==Phase.Win)break;
                yield return Shuffle(true);
            }
            playing=false;ShowResult();
        }
        IEnumerator Tutorial()
        {
            for(int step=1;step<=5;step++){
                speech.text=data.Say("TUT_"+step+(TouchControls.Active&&(step==1||step==2||step==4)?"_TOUCH":""));float amount=0;var last=input.Cursor;
                do{
                    yield return null;
                    if(step==1)amount+=Vector2.Distance(last,input.Cursor);
                    if(step==4)amount=face.Funny&&InputReady?amount+Time.deltaTime:0;
                    last=input.Cursor;
                }while(!(step==1&&amount>=300||step==2&&face.expr>.5f||step==3&&face.nervous>.3f||step==4&&amount>=.3f||step==5&&Advance));
            }
        }
        Transform TutorialFrame(string name,float x,float y,float width,float height)
        {
            var frame=stage.Group(name,x-315,y-760,wipeGroup);
            for(int side=-1;side<=1;side+=2){
                stage.Paper(0,side*(height-8)/2,width,8,"E0B232",170,parent:frame);
                stage.Paper(side*(width-8)/2,0,8,height,"E0B232",170,parent:frame);
            }
            return frame;
        }
        IEnumerator TomeTutorial()
        {
            var dropFrame=TutorialFrame("汗の説明枠",500,674,100,100);
            var sweatFrame=TutorialFrame("汗の線の説明枠",SweatLineX,1004,46,86);
            var panel=stage.Group("トメばあちゃん戦の説明",1010,695);
            stage.Paper(0,0,820,132,"F3E9D2",170,parent:panel);
            var text=stage.Label("",0,0,784,126,30,172,parent:panel);
            for(int step=1;step<=2;step++){
                text.text=data.Say("TUT_TOME_"+step);
                do{
                    yield return null;
                    var tilt=Quaternion.Euler(0,0,1.5f*Mathf.Sin(2*Mathf.PI*Time.time/.4f));
                    dropFrame.position=player.TutorialSweatPosition;
                    dropFrame.localRotation=sweatFrame.localRotation=tilt;
                }while(!Advance);
            }
            Destroy(panel.gameObject);
            Destroy(dropFrame.gameObject);
            Destroy(sweatFrame.gameObject);
        }
        IEnumerator Defense()
        {
            Announce("DEF_START");manualPick=-1;observe=true;int target=rng.Next(0,2),visits=rng.Next(3,5);bool laughed=false;
            Vector2 from=new Vector2(1090,540);Speak("HOVER");LearnBubble();
            float nextLine=Time.time+rng.Range(2,3.5f);
            for(int visit=0;visit<visits||human;visit++)
            {
                touch=-1;sampleDwell=false;var to=Tip(target);sound.Play("FINGER_MOVE");
                for(float t=0;t<.35f;t+=Time.deltaTime){if(!human)brain.TickLaugh(Time.deltaTime,face.Funny,false);Arm(Vector2.Lerp(from,to,Tween.Sine(t/.35f))+Vector2.up*(6*Mathf.Sin(t*4*Mathf.PI)));yield return null;}
                touch=target;Arm(to);float stay=rng.Range(1.6f,2.4f);
                bool manual=false;
                for(float t=0;t<stay;t+=Time.deltaTime)
                {
                    sampleDwell=t>=.25f;
                    if(Time.time>=nextLine){Speak("HOVER");nextLine=Time.time+rng.Range(2,3.5f);}
                    if(!human&&brain.TickLaugh(Time.deltaTime,face.Funny,true)){laughed=true;break;}
                    if(human&&manualPick>=0){target=manualPick;manual=true;break;}
                    yield return null;
                }
                if(laughed||manual)break;
                from=to;if(visit+1<visits||human)target=rng.Value()<.75f?1-target:target;
            }
            observe=false;sampleDwell=false;var signals=sampler.Signals();bool poker=profile.id=="gen"&&sampler.PokerFace;
            var d=brain.Decide(signals,poker);
            if(poker){Speak("POKER");yield return new WaitForSeconds(1.2f);}
            if(laughed||human)d.side=target;touch=d.side;var chosen=Tip(d.side);
            if(laughed){Speak("LAUGH");sound.Play("LAUGH");EventFx("LAUGH",d.side);}
            else{Announce("DECIDE");Speak("DECIDE");sound.Play("TENSION");EventFx("DECIDE",d.side);
                for(float t=0;t<.8f;t+=Time.deltaTime){Arm(chosen+Vector2.right*(3*Mathf.Sin(t*Mathf.PI*25)));yield return null;}}
            int truth=rules.Joker;bool joker=d.side==truth;
            string reason=Reason(d);
            var rec=new RoundRecord{face=face,reason=reason,decision=d,joker=joker,laugh=laughed};
            rounds.Add(rec);EventFx("SNAPSHOT",d.side);sound.Play("SHUTTER");touch=-1;
            yield return Draw(d.side,true,joker);speech.text=reason;
            yield return new WaitForSeconds(1.35f);
            rules.Draw(d.side,Deal());RecordDecision(d,signals,truth,laughed,rec);
            Announce(joker?"GOT_JOKER":"GOT_SAFE");Speak(joker?"GOT_JOKER":"GOT_SAFE");rivalFace.open=joker?1:0;rivalFace.brow=joker?1:0;
            EventFx(joker?"JOKER":"PAIR",d.side);sound.Play(joker?"JOKER":"PAIR");
            yield return new WaitForSeconds(joker?.8f:1);
        }
        string Reason(Decision d)
        {
            string id=data.FindReasonId(profile.id,d);
            if(id==null)return MemoReason(d);
            return data.Say(id).Replace("{chosen}",Side(d.side)).Replace("{other}",Side(1-d.side));
        }
        static int CardAt(Vector2 cursor,bool defense)
        {
            float y=defense?905:600,w=defense?85:75,h=defense?120:106;
            for(int i=0;i<2;i++)if(Mathf.Abs(cursor.x-(defense?840:1060)-240*i)<=w&&cursor.y>=y-h-(defense?0:28)&&cursor.y<=y+h)return i;
            return -1;
        }
        IEnumerator Attack()
        {
            Announce("ATK_START");Speak("ATK_IDLE");float elapsed=0,idle=0,bubbleProgress=0;float[] lift={0,0};
            while(true){
                int tapped=TouchControls.Tap&&InputReady?CardAt(TouchControls.Point,false):-1;
                bool pick=TouchControls.Active?tapped>=0&&tapped==hover:Confirm;
                int next=TouchControls.Active?(tapped>=0?tapped:hover):CardAt(input.Cursor,false);
                if(hover!=next){hover=next;elapsed=0;rivalFace=default;if(hover>=0)sound.Play("CURSOR");}
                elapsed+=Time.deltaTime;idle+=Time.deltaTime;
                if(round==4){
                    bubbleProgress+=Time.deltaTime/AttackTells.BubbleInterval(elapsed>=.2f&&hover==rules.Joker);
                    if(bubbleProgress>=1){bubbleProgress-=1;EventFx("BUBBLE",hover);}
                }
                if(idle>=3){Speak("ATK_IDLE");idle=0;}
                for(int i=0;i<2;i++){
                    lift[i]=Mathf.MoveTowards(lift[i],i==hover?1:0,Time.deltaTime/.12f);
                    float x=1060+240*i,y=600-28*lift[i];
                    SetCard(i,"BACK",x,y,166,235,0);
                    frames[i].gameObject.SetActive(i==hover);
                    frames[i].transform.localPosition=new Vector3(x,-y);
                    frames[i].transform.localRotation=Quaternion.Euler(0,0,1.5f*Mathf.Sin(FxClock.Stepped*Mathf.PI*5));
                    cards[i].transform.GetChild(0).localPosition=new Vector3(6*(1+lift[i])/cards[i].transform.localScale.x,-8*(1+lift[i])/cards[i].transform.localScale.y);
                }
                if(hover>=0&&elapsed>=.2f){
                    bool joker=hover==rules.Joker;
                    if(profile.id=="haru")rivalFace=new FaceState{mouth=joker?-.8f:.9f,open=joker?.3f:0,sweat=joker?.8f:0,brow=joker?.7f:0};
                    AttackTell(Time.deltaTime,elapsed,joker);
                }
                if(hover>=0&&pick)break;
                yield return null;
            }
            bool drew=hover==rules.Joker;frames[hover].gameObject.SetActive(false);
            yield return Draw(hover,false,drew);Announce(drew?"YOU_JOKER":"YOU_SAFE");Speak(drew?"YOU_JOKER":"YOU_SAFE");rules.Draw(hover,Deal());
            EventFx(drew?"TRANSFER":"PAIR",hover);sound.Play(drew?"JOKER":"PAIR");yield return new WaitForSeconds(drew?.8f:1);
        }
        IEnumerator Draw(int i,bool defense,bool joker)
        {
            sound.Play("DRAW");var from=cards[i].transform.localPosition;
            Vector3 to=defense?new Vector3(1180,-600):new Vector3(960,-905);
            for(float t=0;t<.45f;t+=Time.deltaTime){
                float u=t/.45f;var p=Vector3.LerpUnclamped(from,to,Tween.Back(u));
                float flip=defense?1:Mathf.Abs(Mathf.Cos(Mathf.PI*Mathf.Clamp01(t/.25f)));
                SetCard(i,defense||t>=.125f?(joker?"JOKER":"HEART7"):"BACK",p.x,-p.y,188*Mathf.Max(.01f,flip),266,0);
                yield return null;
            }
        }
        IEnumerator Shuffle(bool nextDefense)
        {
            int sounded=0,swaps=rng.Next(0,4);int start=rules.Joker^(swaps%2);
            for(float t=0;t<1;t+=Time.deltaTime){
                int step=Mathf.Min(swaps,(int)(t/.3f));
                while(sounded<Mathf.Min(step+1,swaps)){sound.Play("SHUFFLE");sounded++;}
                float a=step<swaps?Tween.Sine((t-step*.3f)/.3f)*Mathf.PI:0;
                for(int i=0;i<2;i++){
                    float sign=((i^start^(step%2))==0?-1:1);
                    SetCard(i,"BACK",(nextDefense?960:1180)+sign*120*Mathf.Cos(a),(nextDefense?905:600)+sign*45*Mathf.Sin(a),166,235,0);
                }
                yield return null;
            }
        }
        void ShowResult()
        {
            speech.text=rules.Phase==Phase.Win?"勝":"負";hint.text="もう一度　Enter";
            ResultOpened();
        }
        partial void ResultOpened();
    }
}
