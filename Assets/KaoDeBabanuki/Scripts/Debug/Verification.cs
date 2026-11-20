using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Match;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        SaveData save;
        bool debug,immuneLine,wasFunny;
        int speed;
        readonly List<long> logOffsets=new List<long>();
        Decision latest;
        double[] latestSignals;
        float nextTell,glanceUntil;
        string LogPath;
        void Awake(){LogPath=Path.Combine(Application.persistentDataPath,"playlog.csv");}
        partial void RestoreLearning()
        {
            if(round==1)brain.Load(save.takumi);
            logOffsets.Clear();latest=null;latestSignals=null;immuneLine=false;wasFunny=false;
        }
        partial void LearnBubble()
        {
            if(round!=1||save.takumi.pending.Count==0)return;
            var lines=new List<string>();
            foreach(int k in save.takumi.pending)lines.Add(data.Say("takumi_LEARN_"+Decision.Features[k]));
            speech.text=string.Join("\n",lines);save.takumi.pending.Clear();save.Store();
        }
        partial void AttackTell(float dt,float elapsed,bool joker)
        {
            if(elapsed-dt<.2f){nextTell=round==1?1.2f:1;glanceUntil=-1;}
            if(round==1){
                if(elapsed>=nextTell){nextTell+=1.2f;if(rng.Value()<.7f)glanceUntil=elapsed+.4f;}
                rivalFace.brow=joker?.3f:0;rivalFace.gazeX=elapsed<glanceUntil?(rules.Joker==0?-1:1):0;
                rivalFace.gazeY=elapsed<glanceUntil?-.65f:0;
            }
            if(round==2){
                rivalFace.mouth=.2f;
                if(elapsed>=nextTell){nextTell+=1;if(rng.Value()<(joker?.7f:.15f)){sound.Play("KACHI");EventFx("KACHI",hover);}}
            }
        }
        partial void RecordDecision(Decision d,double[] signals,int truth,bool laughed,RoundRecord rec)
        {
            latest=d;latestSignals=signals;save.habit.Record(signals,truth);
            if(round==1)brain.Learn(signals,truth,save.takumi);save.Store();
            string chosen=Side(d.side),other=Side(1-d.side);
            string side=d.sign>0?other:chosen;
            string[] positive={"で笑った","で眉が跳ねた","で汗","でよく動いた","を見ていた"};
            string[] negative={"で笑った","で眉が跳ねた","で汗","でわざと動いた","をわざと見ていた"};
            string reason=d.reason<0?"勘":side+(d.sign>0?positive:negative)[d.reason];
            if(rec.reason.Contains("お鼻"))reason=other+"で鼻がふくらんだ";
            rec.memo=$"{rounds.Count}回目：{reason} → {chosen}を引いた（{(rec.joker?"外れ":"当たり")}）";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            try{
                bool fresh=!File.Exists(LogPath)||new FileInfo(LogPath).Length==0;
                using(var stream=new FileStream(LogPath,FileMode.OpenOrCreate,FileAccess.Write,FileShare.Read)){
                    stream.Seek(0,SeekOrigin.End);
                    void Put(string s){var b=Encoding.UTF8.GetBytes(s);stream.Write(b,0,b.Length);}
                    if(fresh)Put("utc,opponent,M_L,M_R,B_L,B_R,P_L,P_R,C_L,C_R,G,E,chosen,joker,reason,laugh,result\n");
                    var cells=new List<string>{DateTime.UtcNow.ToString("o"),profile.id};
                    for(int k=0;k<4;k++)for(int c=0;c<2;c++){double m=sampler.Mean(c,k);cells.Add((k==3?Math.Min(1,m):m).ToString("R",CultureInfo.InvariantCulture));}
                    cells.Add(sampler.G.ToString("R",CultureInfo.InvariantCulture));cells.Add(d.evidence.ToString("R",CultureInfo.InvariantCulture));
                    cells.Add(chosen);cells.Add(Side(truth));cells.Add(reason);cells.Add(laughed?"1":"0");
                    Put(string.Join(",",cells)+",");logOffsets.Add(stream.Position);Put("未定\n");
                }
            }catch(IOException e){Debug.LogError(e.Message);}
#endif
        }
        void FinishLog(bool win)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(logOffsets.Count==0)return;
            try{
                using(var stream=new FileStream(LogPath,FileMode.Open,FileAccess.Write,FileShare.Read)){
                    foreach(long pos in logOffsets){stream.Position=pos;var b=Encoding.UTF8.GetBytes(win?"勝ち":"負け");stream.Write(b,0,b.Length);}
                }
            }catch(IOException e){Debug.LogError(e.Message);}
#endif
        }
        partial void DebugKeys()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Input.GetKeyDown(KeyCode.F1))debug=!debug;
            if(Input.GetKeyDown(KeyCode.F2))forced=forced==1?-1:forced+1;
            if(Input.GetKeyDown(KeyCode.F3))human=!human;
            if(Input.GetKeyDown(KeyCode.F4)){speed=(speed+1)%3;Time.timeScale=speed==0?1:speed==1?2:.5f;}
            if(Input.GetKeyDown(KeyCode.F5)&&profile!=null&&round==1){
                save.takumi=new Memory();Array.Copy(profile.signs,brain.signs,5);Array.Clear(brain.miss,0,5);save.Store();
            }
#endif
            if(playing&&defending&&brain.Laughed&&face.Funny&&!wasFunny&&!immuneLine){
                Speak("LAUGH_IMMUNE");immuneLine=true;
            }
            wasFunny=face.Funny;
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        void OnGUI()
        {
            if(!debug)return;
            var b=new StringBuilder().AppendLine($"F2 配り {(forced<0?"乱数":Side(forced))}　F3 人間 {human}　F4 ×{Time.timeScale}　F5 学習リセット");
            b.AppendLine($"口 {face.mouth:F2}  眉 {face.brow:F2}  目 {face.gazeX:F2}/{face.gazeY:F2}  息 {face.breath}  鼻 {face.nostril:F2}");
            b.AppendLine($"ドキドキ {face.nervous:F2}　汗 {face.sweat:F2}　赤面 {face.blush:F2}");
            if(sampler!=null&&brain!=null){
                var signals=playing&&observe?sampler.Signals():latestSignals??sampler.Signals();
                double e=0;
                for(int i=0;i<5;i++){
                    double c=!observe&&latest!=null?latest.contributions[i]:profile.weights[i]*brain.signs[i]*signals[i];e+=c;
                    string pair=i==4?$"G={sampler.G:F2}":$"L/R={sampler.Mean(0,i):F2}/{sampler.Mean(1,i):F2}";
                    b.AppendLine($"{Decision.Features[i]}  {pair}  寄与 {c:F2}  s={brain.signs[i]}  miss={brain.miss[i]}");
                }
                b.AppendLine($"E={e:F3}  pLeftJoker={1/(1+Math.Exp(-6*e)):F3}");
            }
            GUI.Box(new Rect(6,6,450,225),"");GUI.Label(new Rect(16,13,435,218),b.ToString(),new GUIStyle(GUI.skin.label){font=fonts[0],fontSize=15});
        }
#endif
    }
}
