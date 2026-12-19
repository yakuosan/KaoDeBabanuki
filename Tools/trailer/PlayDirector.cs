using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        public sealed class PlayDirector : MonoBehaviour
        {
            public GameRoot root;
            string outDir;int frame;bool rec;
            RenderTexture rt;Texture2D tex;
            readonly StringBuilder log=new StringBuilder();
            Transform overlay,caption;
            static float Dt=>1f/30;
            void Start()
            {
                var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-trailerOut");
                outDir=i>=0&&i+1<args.Length?args[i+1]:Path.Combine(Application.temporaryCachePath,"trailer");
                Directory.CreateDirectory(Path.Combine(outDir,"frames"));
                rt=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32){antiAliasing=4};rt.Create();
                tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);
                TrailerInput.Sound=id=>log.Append(frame).Append('\t').Append(id).Append('\t').Append(rec?1:0).Append('\n');
                overlay=new GameObject("TrailerOverlay").transform;
                overlay.position=root.stage.root.position;overlay.localScale=root.stage.root.localScale;
                StartCoroutine(Script());
            }
            void LateUpdate()
            {
                if(!rec)return;
                var cam=Camera.main;float size=cam.orthographicSize;
                cam.orthographicSize=5.4f;cam.targetTexture=rt;cam.Render();cam.targetTexture=null;cam.orthographicSize=size;
                var prev=RenderTexture.active;RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply(false);RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(outDir,"frames",frame.ToString("00000")+".jpg"),tex.EncodeToJPG(94));
                frame++;
            }
            void Mark(string name){log.Append(frame).Append("\tMARK\t").Append(name).Append('\n');}
            // ---------- helpers ----------
            IEnumerator Frames(float sec){int n=Mathf.RoundToInt(sec*30);for(int i=0;i<n;i++)yield return null;}
            IEnumerator Move(Vector2 to,float sec)
            {
                var from=TrailerInput.Cursor;int n=Mathf.Max(1,Mathf.RoundToInt(sec*30));
                for(int i=1;i<=n;i++){float u=(float)i/n;u=u*u*(3-2*u);TrailerInput.Cursor=Vector2.Lerp(from,to,u);yield return null;}
            }
            IEnumerator Expr(float target)
            {
                for(int guard=0;guard<40&&Mathf.Abs(root.face.expr-target)>.1f;guard++){
                    TrailerInput.Wheel=Mathf.Sign(target-root.face.expr);yield return null;yield return null;
                }
            }
            IEnumerator Funny(float sec,Func<bool> stop=null)
            {
                int n=Mathf.RoundToInt(sec*30);
                for(int i=0;i<n;i++){if(stop!=null&&stop())yield break;TrailerInput.Wheel=(i/2)%2==0?3:-3;yield return null;}
            }
            IEnumerator Until(Func<bool> c,float max=40){float t=0;while(!c()&&t<max){t+=Dt;yield return null;}}
            IEnumerator UntilReal(Func<bool> c,float max){float end=Time.realtimeSinceStartup+max;while(!c()&&Time.realtimeSinceStartup<end)yield return null;}
            void Caption(string text,float x=1540,float y=1000,float w=700,float size=44)
            {
                HideCaption();
                bool two=text.Contains("\n");float h=two?150:104;
                caption=root.stage.Group("字幕",x,y-(two?24:0),overlay);
                root.stage.Paper(0,0,w,h,"1E1B18",400,Shape.Rect,caption);
                root.stage.Paper(-w/2+10,0,14,h,"E0B232",402,Shape.Rect,caption);
                var label=root.stage.Label(text,10,0,w-56,h-8,two?size*.9f:size,404,"F3E9D2",1,caption);
                label.enableAutoSizing=true;label.fontSizeMin=26;label.fontSizeMax=two?size*.9f:size;
                StartCoroutine(Drop(caption));
            }
            IEnumerator Drop(Transform t)
            {
                var home=t.localPosition;
                for(int i=0;i<6;i++){
                    if(!t)yield break;
                    float u=Mathf.Floor(i/2f)*2/6f;t.localPosition=home+new Vector3(0,-90*(1-u)*(1-u));
                    t.localRotation=Quaternion.Euler(0,0,3*(1-u));yield return null;
                }
                if(t){t.localPosition=home;t.localRotation=Quaternion.Euler(0,0,-1);}
            }
            void HideCaption(){if(caption)Destroy(caption.gameObject);caption=null;}
            void HideHint(){if(root.hint)root.hint.transform.parent.gameObject.SetActive(false);if(root.hintPaper)root.hintPaper.gameObject.SetActive(false);}
            void Setup(int[] deals,int[] targets,float[] stays,int decide)
            {
                TrailerInput.Deals.Clear();foreach(int d in deals)TrailerInput.Deals.Enqueue(d);
                TrailerInput.Targets=targets;TrailerInput.Stays=stays;TrailerInput.DecideSide=decide;TrailerInput.Visit=-1;
            }
            bool Attacking=>root.playing&&root.atkSign&&root.atkSign.gameObject.activeSelf&&!root.defending;
            IEnumerator QuickToAttack(int index,int joker)
            {
                // Opponent takes the joker straight away; the attack starts with the joker on `joker`.
                Setup(new[]{1,joker},new[]{0},new[]{.4f},1);
                TrailerInput.Cursor=new Vector2(960,560);
                root.mode=GameMode.Free;root.StartMatch(index);HideHint();
                yield return Until(()=>Attacking);
            }
            static Vector2 AttackCard(int i)=>new Vector2(1060+240*i,610);
            static Vector2 DefenseCard(int i)=>new Vector2(840+240*i,880);
            // ---------- the play video (contest submission, 2-3 min) ----------
            IEnumerator Script()
            {
                yield return null;yield return null;
                // 1. Prologue: the live broadcast.
                Mark("story");
                root.Dialogue(0,new List<string>{"PRO_01","PRO_02","PRO_03","PRO_04","PRO_05","PRO_06"},()=>{});
                rec=true;
                yield return Frames(4.0f);TrailerInput.Click=true;yield return Frames(4.4f);TrailerInput.Click=true;
                yield return Frames(3.6f);TrailerInput.Click=true;yield return Frames(4.4f);TrailerInput.Click=true;yield return Frames(4.4f);TrailerInput.Click=true;yield return Frames(3.4f);
                // 2. Title: the face follows the mouse even here.
                Mark("title");
                rec=false;TrailerInput.Cursor=new Vector2(760,560);root.Title();yield return null;rec=true;
                Caption("タイトル画面。マウスで目線、ホイールで表情。",960,1000,1300,46);
                yield return Move(new Vector2(1300,450),1.0f);
                yield return Move(new Vector2(600,520),1.0f);
                yield return Expr(1);yield return Frames(.4f);
                yield return Expr(-1);yield return Frames(.4f);
                yield return Expr(0);
                yield return Move(new Vector2(960,640),.7f);yield return Frames(.6f);
                // 3. Match 1, Haru: defense.
                Mark("haru");
                rec=false;HideCaption();Setup(new[]{1,0},new[]{0,1,1},new[]{4.6f,3.2f,8f},-1);
                TrailerInput.Cursor=new Vector2(960,560);root.mode=GameMode.Story;root.StartMatch(0);HideHint();
                yield return null;rec=true;
                Caption("守り：相手の指が、あなたのカードの上をさまよう。");
                yield return Frames(3.4f);
                Caption("操作は、目線と表情の２つだけ。");
                yield return Move(new Vector2(640,720),.7f);
                yield return Move(new Vector2(1240,700),.9f);
                yield return Expr(1);yield return Frames(.3f);
                yield return Expr(-1);yield return Frames(.3f);
                yield return Move(new Vector2(840,820),.5f);
                yield return Expr(0);
                yield return Until(()=>TrailerInput.Visit>=1,6);
                Caption("ジョーカーを見つめると、汗が出る。");
                yield return Move(DefenseCard(1),.5f);
                yield return Until(()=>TrailerInput.Visit>=2,6);
                Caption("ホイールを素早く往復すると、変顔。");
                yield return Funny(3.5f,()=>root.brain.Laughed);
                yield return Until(()=>root.brain.Laughed,3);
                Caption("笑わせると、そのカードを引いてしまう！");
                yield return Expr(1);
                yield return Until(()=>!root.defending||!root.playing,6);
                yield return Frames(1.0f);
                // Attack.
                rec=false;HideCaption();yield return Until(()=>Attacking,6);rec=true;
                Caption("攻め：今度は、相手の顔を読んで引く。");
                yield return Move(AttackCard(0),.5f);yield return Frames(2.2f);
                yield return Move(AttackCard(1),.5f);yield return Frames(2.0f);
                Caption("クリックで引く。");
                yield return Frames(.6f);
                TrailerInput.Click=true;
                yield return Until(()=>root.screen==ScreenId.Result,8);
                Caption("勝負の顔は、証拠写真と称号に。",960,985,1560,50);
                yield return Frames(5.0f);
                // 4. Tome reads your sweat and explains why.
                Mark("tome");
                rec=false;HideCaption();
                Setup(new[]{0,1},new[]{1,1},new[]{1.2f,2.4f},0);
                TrailerInput.Cursor=DefenseCard(0);root.mode=GameMode.Free;root.StartMatch(2);HideHint();
                yield return null;rec=true;
                Caption("大会十二連覇のトメばあちゃんは、汗を見る。");
                yield return Until(()=>TrailerInput.Visit>=1,8);
                Caption("相手も、あなたの顔を読んで引く。");
                yield return Until(()=>root.screenFx.Focus>0,6);
                yield return Frames(1.5f);
                Caption("なぜそのカードを選んだかは、必ず吹き出しで。");
                yield return Frames(3.2f);
                rec=false;HideCaption();yield return Until(()=>Attacking,6);rec=true;
                Caption("相手ごとに、顔に出る「クセ」がちがう。");
                yield return Move(AttackCard(1),.4f);yield return Frames(.8f);root.EventFx("KACHI",1);yield return Frames(2.0f);
                yield return Move(AttackCard(0),.4f);yield return Frames(1.6f);
                Caption("「カチッ」と入れ歯が鳴ったほうが、ジョーカー。");
                yield return Move(AttackCard(0),.3f);yield return Frames(.6f);TrailerInput.Click=true;
                yield return Until(()=>root.screen==ScreenId.Result,8);
                Caption("相手の手帳には、読み合いの記録が残る。",960,985,1560,50);
                yield return Frames(5.0f);
                // 5. More opponents.
                Mark("tells");
                rec=false;yield return QuickToAttack(1,0);rec=true;
                Caption("相手は５人。読み方も、みんなちがう。");
                yield return Move(AttackCard(0),.4f);yield return Frames(1.4f);
                yield return Move(AttackCard(1),.4f);yield return Frames(1.4f);
                // Misaki remembers.
                Mark("misaki");
                rec=false;HideCaption();
                Setup(new[]{1,1},new[]{0},new[]{2.6f},1);
                TrailerInput.Cursor=new Vector2(960,560);root.mode=GameMode.Free;root.StartMatch(3);HideHint();yield return null;
                rec=true;Caption("同じ手を続けると、覚えられる。");
                yield return Frames(4.0f);
                rec=false;HideCaption();yield return Until(()=>Attacking,8);rec=true;
                Caption("データ主義のミサキさん。");
                yield return Move(AttackCard(1),.4f);yield return Frames(2.0f);
                rec=false;yield return QuickToAttack(4,1);rec=true;
                Caption("自称・名探偵のゲンさん。");
                yield return Move(AttackCard(1),.4f);yield return Frames(1.4f);root.EventFx("BUBBLE",1);yield return Frames(2.6f);
                // 6. The mirror.
                Mark("mirror");
                rec=false;HideCaption();Setup(new[]{0,0},new[]{1},new[]{6f},0);
                TrailerInput.Cursor=new Vector2(960,560);root.mode=GameMode.Free;root.StartMatch(5);HideHint();yield return null;
                rec=true;yield return Frames(.8f);
                Caption("決勝の相手は……\nあなた自身のクセをまねてくる。");
                yield return Frames(6.0f);
                // 7. Online.
                Mark("online");
                rec=false;HideCaption();root.OnlineEntry();yield return null;rec=true;
                Caption("合言葉で、友だちとオンライン対戦も。");
                yield return Frames(1.6f);
                rec=false;root.Seek("room_create");
                yield return UntilReal(()=>root.onlineText&&root.onlineText.text.Contains("合言葉は"),90);
                if(root.onlineText&&root.onlineText.text.Contains("合言葉は")){rec=true;Caption("合言葉で、友だちとオンライン対戦も。");yield return Frames(2.4f);}
                rec=false;HideCaption();root.CloseOnline();
                // 8. Settings.
                Mark("settings");
                root.Settings(false);yield return null;rec=true;
                Caption("設定：音量、文字の速さ、ホイールの向きの反転など。",960,1000,1300,44);
                yield return Frames(4.0f);
                rec=false;HideCaption();
                // 9. End card (the phone shot is inserted here in post).
                Mark("phone");
                Mark("end");
                TrailerInput.Cursor=new Vector2(700,560);root.Title();yield return null;
                var card=root.stage.Group("告知",960,965,overlay);
                root.stage.Paper(0,0,1930,240,"1E1B18",400,Shape.Rect,card);
                root.stage.Paper(0,-112,1930,10,"D2462F",402,Shape.Rect,card);
                root.stage.Label("カオでババぬき",0,-38,1700,90,64,404,"F3E9D2",2,card);
                root.stage.Label("Windows・Mac で遊べます　　ブラウザ版：unityroom.com/games/kao-de-babanuki",0,52,1800,60,34,404,"E0B232",1,card);
                rec=true;
                yield return Move(new Vector2(1220,520),1.0f);
                yield return Move(new Vector2(960,600),.8f);
                yield return Expr(1);
                yield return Frames(4.0f);
                rec=false;Mark("done");
                File.WriteAllText(Path.Combine(outDir,"events.tsv"),log.ToString());
                Application.Quit();
            }
        }
    }
}
