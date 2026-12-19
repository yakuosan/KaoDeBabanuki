using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using TMPro;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    // SNS episode "もしも、顔に全部出る男が多摩川で恋…したら♡｜第1話".
    // Lives only in the temporary build copy, like TrailerDirector. Run with: -trailer -episode -trailerOut <dir>
    // Vertical 1080x1920. All coordinates below are pixels from the top left of the vertical frame.
    public sealed partial class GameRoot
    {
        public sealed class EpisodeDirector : MonoBehaviour
        {
            public GameRoot root;
            const float OX=5000;               // build the set far to the right of the game screen
            const int W=1080,H=1920;
            string outDir;int frame;bool rec;
            RenderTexture rt;Texture2D tex;Camera cam;
            readonly StringBuilder log=new StringBuilder();
            Stage st;Transform set;
            Transform kaoruHolder,misakiHolder,train;
            FaceRig kaoru,misaki;
            FaceState kf,mf;
            bool kTalk,mTalk,jogging;
            readonly List<Transform> hearts=new List<Transform>();
            readonly List<GameObject> temp=new List<GameObject>();
            float t;
            Transform flood;Vector3 floodScale;float floodH;
            float zoom=1,shake;Vector2 focus=new Vector2(540,960);
            void Start()
            {
                var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-trailerOut");
                outDir=i>=0&&i+1<args.Length?args[i+1]:Path.Combine(Application.temporaryCachePath,"episode");
                Directory.CreateDirectory(Path.Combine(outDir,"frames"));
                rt=new RenderTexture(W,H,24,RenderTextureFormat.ARGB32){antiAliasing=4};rt.Create();
                tex=new Texture2D(W,H,TextureFormat.RGB24,false);
                var go=new GameObject("EpisodeCamera");cam=go.AddComponent<Camera>();
                cam.orthographic=true;cam.orthographicSize=9.6f;cam.enabled=false;
                cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Stage.ColorOf("5E1A1E");
                // design (OX+960, 540) is world (OX/100, 0)
                cam.transform.position=new Vector3(OX/100f,0,-10);cam.targetTexture=rt;cam.aspect=(float)W/H;
                TrailerInput.Sound=id=>log.Append(frame).Append('\t').Append(id).Append('\t').Append(rec?1:0).Append('\n');
                st=root.stage;
                set=st.Group("Episode",OX+420,-420);
                Build();
                StartCoroutine(Script());
            }
            void LateUpdate()
            {
                if(!rec)return;
                // zoom and shake: point the camera at `focus` (pixels in the vertical frame)
                var c=new Vector2(Mathf.Lerp(540,focus.x,1-1/zoom),Mathf.Lerp(960,focus.y,1-1/zoom));
                float sx=shake>0?UnityEngine.Random.Range(-1f,1f)*shake:0,sy=shake>0?UnityEngine.Random.Range(-1f,1f)*shake:0;
                cam.transform.position=new Vector3(-9.6f+(OX+420+c.x+sx)*.01f,5.4f-(c.y+sy-420)*.01f,-10);
                cam.orthographicSize=9.6f/zoom;
                cam.Render();
                var prev=RenderTexture.active;RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,W,H),0,0);tex.Apply(false);RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(outDir,"frames",frame.ToString("00000")+".jpg"),tex.EncodeToJPG(94));
                frame++;
            }
            void Sfx(string id){log.Append(frame).Append('\t').Append(id).Append("\t1\n");}
            // ---------- drawing helpers ----------
            SpriteRenderer P(float x,float y,float w,float h,string c,int z,Shape s=Shape.Rect,Transform p=null,Layer l=Layer.Pu)
                =>st.Paper(x,y,w,h,c,z,s,p??set,l);
            TextMeshProUGUI L(string text,float x,float y,float w,float h,float size,int z,string color,int font,Transform p)
            {
                var label=st.Label(text,x,y,w,h,size,z,color,font,p);
                label.enableAutoSizing=true;label.fontSizeMin=size*.6f;label.fontSizeMax=size;return label;
            }
            void Rot(Component c,float deg){c.transform.localRotation=Quaternion.Euler(0,0,deg);}
            Transform Heart(float x,float y,float s,string color,int z,Transform p=null)
            {
                var g=st.Group("Heart",x,y,p??set);
                P(-.25f*s,-.08f*s,.56f*s,.56f*s,color,z,Shape.Ellipse,g,Layer.Ps);
                P(.25f*s,-.08f*s,.56f*s,.56f*s,color,z,Shape.Ellipse,g,Layer.Ps);
                Rot(P(0,.22f*s,.86f*s,.62f*s,color,z,Shape.Triangle,g,Layer.Ps),180);
                return g;
            }
            // ---------- the set: Tamagawa riverbank at sunset ----------
            void Build()
            {
                // sky
                P(540,260,1240,560,"E58E6A",0,Shape.Rect,null,Layer.Pb);
                P(540,640,1240,320,"EEA477",1,Shape.Rect,null,Layer.Pb);
                P(540,880,1240,240,"F4C38E",2,Shape.Rect,null,Layer.Pb);
                P(240,430,380,56,"F2B48D",3,Shape.Ellipse);P(860,300,320,48,"F2B48D",3,Shape.Ellipse);P(700,520,240,36,"F4C097",3,Shape.Ellipse);
                P(770,870,400,400,"F6D39C",3,Shape.Ellipse,null,Layer.Pb);
                P(770,870,230,230,"F9E6B8",4,Shape.Ellipse);
                // far city
                float[] cx={30,110,180,265,330,420,520,600,690,780,860,950,1030};
                float[] ch={70,120,60,150,90,60,110,80,140,70,100,130,80};
                for(int i=0;i<cx.Length;i++)P(cx[i],990-ch[i]/2,i%2==0?70:90,ch[i],"8C5F63",5,Shape.Rect,null,Layer.Pxs);
                // railway bridge
                P(540,900,1300,30,"4E3B3F",8,Shape.Rect,null,Layer.Pxs);
                P(540,968,1300,14,"4E3B3F",8,Shape.Rect,null,Layer.Pxs);
                for(float x=-40;x<1140;x+=90){
                    Rot(P(x+22,934,8,92,"4E3B3F",8,Shape.Rect,null,Layer.Pxs),-38);
                    Rot(P(x+67,934,8,92,"4E3B3F",8,Shape.Rect,null,Layer.Pxs),38);
                }
                for(float x=90;x<1100;x+=330)P(x,1010,38,90,"4E3B3F",8,Shape.Rect,null,Layer.Pxs);
                // a train crossing the bridge
                train=st.Group("Train",1400,872,set);
                for(int c=0;c<3;c++){
                    P(c*190,0,180,44,"D9C29A",7,Shape.Rect,train,Layer.Pxs);
                    for(int w=0;w<5;w++)P(c*190-70+w*35,-4,20,14,"F9E6B8",7,Shape.Rect,train,Layer.Pxs);
                }
                // far bank and river
                P(540,995,1240,28,"6E7D4A",9,Shape.Rect,null,Layer.Pxs);
                P(540,1120,1240,240,"6F8FA8",10,Shape.Rect,null,Layer.Pb);
                float[] ry={1040,1075,1110,1150,1190};float[] rw={260,200,300,160,240};
                for(int i=0;i<ry.Length;i++)P(770+(i%2==0?-20:30),ry[i],rw[i],9,"F2C08E",11,Shape.Rect,null,Layer.Pxs);
                P(220,1070,180,7,"A9C0CC",11,Shape.Rect,null,Layer.Pxs);P(380,1160,220,7,"A9C0CC",11,Shape.Rect,null,Layer.Pxs);
                // embankment: path on top, grass slope below
                P(540,1600,1240,720,"7E9A5C",12,Shape.Rect,null,Layer.Pb);
                P(540,1238,1240,64,"D8C09A",13,Shape.Rect,null,Layer.Pxs);
                P(540,1278,1240,20,"6C8A4E",14,Shape.Rect,null,Layer.Pxs);
                float[] tx={60,170,520,640,930,1010,90,700,880};float[] ty={1330,1420,1360,1700,1380,1600,1760,1840,1500};
                for(int i=0;i<tx.Length;i++){P(tx[i],ty[i],34,44,"6C8A4E",15,Shape.Triangle,null,Layer.Pxs);P(tx[i]+22,ty[i]+6,26,34,"6C8A4E",15,Shape.Triangle,null,Layer.Pxs);}
                // sweat flood (grows over the bank)
                flood=P(540,1250,1240,40,"6F8FA8",16,Shape.Rect,null,Layer.Pb).transform;floodScale=flood.localScale;SetFlood(0);
                // people
                misakiHolder=st.Group("MisakiHolder",1300,0,set);
                misaki=new FaceRig(st,"misaki",0,1185,135,200,misakiHolder);
                kaoruHolder=st.Group("KaoruHolder",0,0,set);
                kaoru=new FaceRig(st,"kaoru",320,1390,178,300,kaoruHolder);
                kf.mouth=.25f;mf.mouth=.35f;mf.gazeX=-1;
            }
            void Update()
            {
                float dt=Time.deltaTime;t+=dt;
                float k=1-Mathf.Exp(-10*dt);
                kf.open=kTalk?(Mathf.Floor(t*8)%2==0?.75f:.1f):0;
                mf.open=mTalk?(Mathf.Floor(t*8)%2==0?.75f:.1f):0;
                if(jogging){
                    float step=Mathf.Floor(t*12)/12;
                    misakiHolder.localRotation=Quaternion.Euler(0,0,3*Mathf.Sin(step*Mathf.PI*4));
                    var p=misakiHolder.localPosition;p.y=-10*Mathf.Abs(Mathf.Sin(step*Mathf.PI*4));misakiHolder.localPosition=p;
                }
                if(kaoru!=null)kaoru.Pose(kf,dt);
                if(misaki!=null)misaki.Pose(mf,dt);
                for(int i=hearts.Count-1;i>=0;i--){
                    var h=hearts[i];if(!h){hearts.RemoveAt(i);continue;}
                    float step=Mathf.Floor(t*12)/12;
                    h.localPosition+=new Vector3(6*Mathf.Sin(step*5+i)*dt*30,70*dt,0);
                    h.localRotation=Quaternion.Euler(0,0,8*Mathf.Sin(step*4+i));
                }
            }
            void SetFlood(float h)
            {
                floodH=h;flood.gameObject.SetActive(h>2);
                flood.localScale=new Vector3(floodScale.x,floodScale.y*Mathf.Max(h,1)/40f,1);
                flood.localPosition=new Vector3(540,-(1240+h/2),0);
            }
            // ---------- script helpers ----------
            static float Dt=>1f/30;
            IEnumerator Frames(float sec){int n=Mathf.RoundToInt(sec*30);for(int i=0;i<n;i++)yield return null;}
            IEnumerator Slide(Transform tr,Vector3 to,float sec)
            {
                var from=tr.localPosition;int n=Mathf.Max(1,Mathf.RoundToInt(sec*30));
                for(int i=1;i<=n;i++){float u=(float)i/n;u=u*u*(3-2*u);var p=Vector3.Lerp(from,to,u);
                    if(jogging&&tr==misakiHolder)p.y=tr.localPosition.y;tr.localPosition=p;yield return null;}
            }
            IEnumerator Ramp(Action<float> f,float a,float b,float sec)
            {
                int n=Mathf.Max(1,Mathf.RoundToInt(sec*30));for(int i=1;i<=n;i++){f(Mathf.Lerp(a,b,(float)i/n));yield return null;}
            }
            IEnumerator Drop(Transform tr)
            {
                var home=tr.localPosition;
                for(int i=0;i<6;i++){
                    if(!tr)yield break;
                    float u=Mathf.Floor(i/2f)*2/6f;tr.localPosition=home+new Vector3(0,90*(1-u)*(1-u));
                    tr.localRotation=Quaternion.Euler(0,0,3*(1-u));yield return null;
                }
                if(tr){tr.localPosition=home;tr.localRotation=Quaternion.Euler(0,0,-1);}
            }
            Transform Keep(Transform tr){temp.Add(tr.gameObject);return tr;}
            void ClearTemp(){foreach(var g in temp)if(g)Destroy(g);temp.Clear();}
            Transform Bubble(string text,float x,float y,float w,float h,bool tailRight,float size=48)
            {
                var g=Keep(st.Group("Bubble",x,y,set));
                var b=st.Art("BUBBLE",0,0,w,h,700,g,Layer.Pu);
                if(tailRight){var s=b.transform.localScale;s.x=-s.x;b.transform.localScale=s;}
                L(text,tailRight?-w*.02f:w*.04f,-h*.08f,w*.8f,h*.66f,size,702,"1E1B18",1,g);
                Sfx("SE_CLICK");
                StartCoroutine(Drop(g));return g;
            }
            Transform Tag(string text,float x,float y,float w,float size=40)
            {
                var g=Keep(st.Group("Tag",x,y,set));
                P(0,0,w,74,"EDE3C4",600,Shape.Rect,g,Layer.Ps);
                P(-w/2+8,0,12,74,"D2462F",601,Shape.Rect,g,Layer.Ps);
                L(text,6,0,w-40,64,size,602,"1E1B18",1,g);
                StartCoroutine(Drop(g));return g;
            }
            void Arrow(Vector2 a,Vector2 b)
            {
                var d=b-a;float len=d.magnitude;float ang=Mathf.Atan2(-d.y,d.x)*Mathf.Rad2Deg;
                var g=Keep(st.Group("Arrow",(a.x+b.x)/2,(a.y+b.y)/2,set));
                Rot(P(0,0,len-30,9,"D2462F",598,Shape.Rect,g,Layer.Pxs),ang);
                var head=st.Group("Head",b.x-(a.x+b.x)/2,b.y-(a.y+b.y)/2,g);
                Rot(P(0,0,40,36,"D2462F",599,Shape.Triangle,head,Layer.Pxs),ang-90);
            }
            void Hearts(float x,float y,int n)
            {
                for(int i=0;i<n;i++){var h=Heart(x+UnityEngine.Random.Range(-90f,90f),y+UnityEngine.Random.Range(-40f,60f),UnityEngine.Random.Range(60f,90f),i%2==0?"D2462F":"E28B7C",650);
                    hearts.Add(h);StartCoroutine(Vanish(h,UnityEngine.Random.Range(1.6f,2.6f)));}
            }
            IEnumerator Vanish(Transform h,float sec){yield return Frames(sec);if(h)Destroy(h.gameObject);}
            IEnumerator Zoom(Vector2 at,float to,float sec)
            {
                float from=zoom;focus=at;int n=Mathf.Max(1,Mathf.RoundToInt(sec*30));
                for(int i=1;i<=n;i++){float u=(float)i/n;u=u*u*(3-2*u);zoom=Mathf.Lerp(from,to,u);yield return null;}
            }
            IEnumerator Shake(float px,float sec){shake=px;yield return Frames(sec);shake=0;}
            Transform Stamp(string text,float x,float y,float deg,float w=300,float h=170,float size=104,string color="D2462F")
            {
                var g=Keep(st.Group("Stamp",x,y,set));
                Rot(P(0,0,w,h,color,720,Shape.Rect,g,Layer.Ps),deg);
                var l=L(text,0,0,w-20,h-30,size,722,"F3E9D2",2,g);l.transform.localRotation=Quaternion.Euler(0,0,deg);
                StartCoroutine(Drop(g));return g;
            }
            Transform Narration(string text,float y=1450)
            {
                var g=Keep(st.Group("Narration",540,y,set));
                P(0,0,960,190,"1E1B18",740,Shape.Rect,g,Layer.Ps);
                P(-470,0,16,190,"E0B232",741,Shape.Rect,g,Layer.Ps);
                L(text,10,0,880,160,64,742,"F3E9D2",1,g);
                StartCoroutine(Drop(g));return g;
            }
            // ---------- the episode (silly version) ----------
            IEnumerator Script()
            {
                yield return null;yield return null;
                // 0-2.6s: title over the sunset
                var title=st.Group("Title",540,620,set);
                P(0,0,940,430,"F3E9D2",680,Shape.Rect,title,Layer.Pu);
                P(0,-205,940,14,"D2462F",681,Shape.Rect,title,Layer.Ps);
                L("もしも、",0,-140,820,70,58,682,"1E1B18",2,title);
                L("顔に全部出る男が",0,-40,860,110,92,682,"D2462F",2,title);
                L("多摩川で恋…したら♡",0,90,860,110,84,682,"1E1B18",2,title);
                Hearts(540,860,6);
                rec=true;Sfx("BGM_TITLE");
                StartCoroutine(Slide(train,new Vector3(330,-872,0),7f));     // the train will stop mid-bridge
                yield return Frames(2.6f);
                Destroy(title.gameObject);
                var header=st.Group("Header",540,290,set);
                P(0,0,980,165,"F3E9D2",680,Shape.Rect,header,Layer.Ps);
                P(0,-78,980,10,"D2462F",681,Shape.Rect,header,Layer.Ps);
                L("もしも、顔に全部出る男が",0,-28,900,62,54,682,"1E1B18",2,header);
                L("多摩川で恋…したら♡｜第1話",0,34,900,62,54,682,"D2462F",2,header);
                // 2.6-5s: who he is
                Tag("顔に全部出る男　カオル（24）",680,1390,600,46);Sfx("SE_CLICK");
                yield return Frames(.6f);
                Tag("隠しごと：できたことがない",700,1480,560,46);Sfx("SE_CLICK");
                yield return Frames(1.8f);
                ClearTemp();
                // 5-6.4s: Misaki jogs in
                jogging=true;
                yield return Slide(misakiHolder,new Vector3(880,0,0),1.4f);
                jogging=false;misakiHolder.localRotation=Quaternion.identity;misakiHolder.localPosition=new Vector3(880,0,0);
                // 6.4-9.6s: total facial meltdown, punch zoom
                kf.gazeX=1;kf.brow=.9f;
                Sfx("SE_JOKER");
                StartCoroutine(Zoom(new Vector2(320,1390),2.2f,.12f));StartCoroutine(Shake(10,.4f));
                StartCoroutine(Ramp(v=>kf.blush=v,0,1,.25f));
                StartCoroutine(Ramp(v=>kf.sweat=v,0,1,.35f));
                StartCoroutine(Ramp(v=>kf.mouth=v,.25f,1,.25f));
                Hearts(330,1200,10);
                yield return Frames(.9f);
                yield return Zoom(new Vector2(320,1390),1,.2f);
                Tag("目線：ロックオン",440,980,420,46);Arrow(new Vector2(420,1020),new Vector2(390,1340));Sfx("SE_CLICK");
                yield return Frames(.5f);
                Tag("汗：滝",150,1170,220,46);Arrow(new Vector2(150,1210),new Vector2(160,1320));Sfx("SE_CLICK");
                yield return Frames(.5f);
                Tag("顔面：もう告白してる",700,1470,500,46);Arrow(new Vector2(450,1470),new Vector2(390,1460));Sfx("SE_CLICK");Hearts(330,1200,6);
                yield return Frames(1.3f);
                ClearTemp();
                // 9.6-12.4s: she noticed
                misaki.GlassesLift(1);
                Bubble("…今、顔で\n告白されました？",620,890,760,280,true,58);mTalk=true;
                yield return Frames(1.6f);mTalk=false;misaki.GlassesLift(0);
                yield return Frames(1.2f);
                ClearTemp();
                // 12.4-16.6s: denial; his sweat floods the Tamagawa, the train stops to watch
                kf.gazeX=-1;kf.gazeY=.4f;
                Bubble("し、して\nないです！",430,990,600,262,false,62);kTalk=true;
                StartCoroutine(Ramp(SetFlood,0,330,2.6f));
                yield return Frames(1.2f);kTalk=false;
                Tag("多摩川：汗で増水中",790,1470,480,44);Sfx("SE_LAUGH");
                yield return Frames(.8f);
                Tag("電車：止まって見てる",640,800,520,46);Arrow(new Vector2(640,840),new Vector2(640,880));
                yield return Frames(2.2f);
                ClearTemp();
                // 16.6-21.4s: Misaki measures him with data
                kf.gazeX=1;kf.gazeY=0;
                misaki.GlassesLift(1);
                Bubble("データで\n測りますね",640,890,620,262,true,58);mTalk=true;
                yield return Frames(1.0f);mTalk=false;
                ClearTemp();
                var meter=Keep(st.Group("Meter",540,1000,set));
                P(0,0,900,200,"1E1B18",730,Shape.Rect,meter,Layer.Ps);
                L("好き度",-330,-40,200,70,54,732,"E0B232",1,meter);
                var trough=P(80,-40,560,54,"F3E9D2",731,Shape.Rect,meter,Layer.Pxs);
                var fill=P(-200,-40,4,46,"D2462F",733,Shape.Rect,meter,Layer.Pxs);var fillScale=fill.transform.localScale;
                var num=L("0%",0,50,600,80,72,734,"F3E9D2",2,meter);
                StartCoroutine(Drop(meter));
                for(int i=1;i<=48;i++){
                    float pct=Mathf.Lerp(0,120,(float)i/48);
                    float w=560*pct/100f;
                    fill.transform.localScale=new Vector3(fillScale.x*w/4f,fillScale.y,1);
                    fill.transform.localPosition=new Vector3(-200+w/2,40,0);
                    num.text=Mathf.RoundToInt(pct)+"%";
                    if(i%6==0)Sfx("SE_TIMER");
                    yield return null;
                }
                misaki.GlassesLift(0);
                StartCoroutine(Shake(8,.3f));Sfx("SE_JOKER");
                Stamp("測定不能",640,1160,-10,380,170,96);
                yield return Frames(2.0f);
                ClearTemp();
                // 21.4-25.4s: the poker face attempt fails, loudly
                kf.gazeX=0;
                Bubble("顔には出さない…\nたぶん",430,990,640,262,false,58);kTalk=true;
                StartCoroutine(Ramp(v=>kf.mouth=v,1,-.3f,.3f));
                StartCoroutine(Ramp(v=>kf.brow=v,.9f,-.6f,.3f));
                StartCoroutine(Ramp(v=>kf.blush=v,1,.2f,.3f));
                yield return Frames(1.2f);kTalk=false;
                StartCoroutine(Ramp(v=>kf.mouth=v,-.3f,1,.1f));StartCoroutine(Ramp(v=>kf.blush=v,.2f,1,.1f));
                StartCoroutine(Ramp(v=>kf.brow=v,-.6f,.9f,.1f));
                Hearts(330,1200,12);
                float[] px={660,240,820,420,700};float[] py={1300,1560,1580,1700,1100};float[] pr={-8,10,-14,6,12};
                for(int i=0;i<px.Length;i++){Stamp("出てる",px[i],py[i],pr[i]);Sfx(i%2==0?"SE_JOKER":"SE_CLICK");StartCoroutine(Shake(6,.15f));yield return Frames(.28f);}
                yield return Frames(1.4f);
                ClearTemp();
                // 25.4-29s: the challenge
                kf.gazeX=.8f;kf.gazeY=.6f;
                var cards=Keep(st.Group("Cards",760,1360,set));
                Rot(st.Art("CARD_BACK",-60,0,140,200,710,cards,Layer.Ps),10);
                Rot(st.Art("CARD_BACK",60,0,140,200,711,cards,Layer.Ps),-10);
                Sfx("SE_DRAW");StartCoroutine(Drop(cards));
                Bubble("じゃあ、ババ抜きで\n決着を。顔に出たら負け",590,890,860,290,true,54);mTalk=true;
                StartCoroutine(Ramp(v=>kf.mouth=v,1,-.7f,.4f));
                yield return Frames(2.0f);mTalk=false;
                yield return Frames(1.4f);
                ClearTemp();
                // 29-31.6s: cliffhanger
                Narration("この男、\nババ抜きで勝てるのか。",1010);Sfx("SE_MATCHED");
                yield return Frames(2.6f);
                rec=false;
                File.WriteAllText(Path.Combine(outDir,"events.tsv"),log.ToString());
                Application.Quit();
            }
        }
    }
}
