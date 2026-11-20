using System;
using System.Collections.Generic;
using NUnit.Framework;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Match;
namespace KaoDeBabanuki.Tests
{
    public class TournamentTests
    {
        OpponentProfile[] roster;
        [SetUp] public void ReadProfiles(){roster=new GameData(new Rng(12)).profiles;}
        [Test] public void DailySeedExcludesMirrorAndIsStableForTheDay()
        {
            var seen=new HashSet<int>();var twists=new HashSet<Twist>();
            for(int i=0;i<365;i++){
                var date=new DateTime(2026,1,1).AddDays(i);var a=new DailyOpponent(date,roster);var b=new DailyOpponent(date.AddHours(23),roster);
                Assert.AreEqual(a.index,b.index);Assert.AreEqual(a.twist,b.twist);
                Assert.AreNotEqual("mirror",roster[a.index].id);seen.Add(a.index);twists.Add(a.twist);
                var p=roster[a.index].ForMatch(new PlayerHabitModel());a.Apply(p);
                Assert.AreEqual(roster[a.index].weights[4]+(a.twist==Twist.Gaze?.5f:0),p.weights[4]);
                Assert.AreEqual(roster[a.index].epsilon*(a.twist==Twist.Strict?.5f:1),p.epsilon);
                Assert.AreEqual(roster[a.index].laughWeak*(a.twist==Twist.Laugh?2:1),p.laughWeak);
            }
            Assert.AreEqual(5,seen.Count);Assert.AreEqual(3,twists.Count);
        }
        [Test] public void TournamentUnlocksOnlyAfterWinning()
        {
            var won=new List<string>{"haru","takumi","tome"};int losses=0;
            Assert.AreEqual(3,Tournament.Next(roster,won));
            Tournament.Result("misaki",false,won,ref losses);Tournament.Result("misaki",false,won,ref losses);
            Assert.AreEqual(2,losses);Assert.AreEqual(3,Tournament.Next(roster,won));
            Tournament.Result("misaki",true,won,ref losses);Assert.AreEqual(0,losses);Assert.AreEqual(4,Tournament.Next(roster,won));
        }
        [Test] public void MirrorUsesTenCompletedDefensesAndCopiesStrongestSignedHabit()
        {
            var h=new PlayerHabitModel();for(int i=0;i<9;i++)h.Record(new[]{0d,-.6,0,0,0},0);
            Assert.AreEqual(.6f,roster[5].ForMatch(h).weights[1]);h.Record(new double[5],1);
            var mirror=roster[5].ForMatch(h);Assert.AreEqual(1,mirror.weights[1]);Assert.AreEqual(-1,mirror.signs[1]);Assert.AreEqual(.3f,mirror.weights[0]);
            Assert.Less(AttackTells.Reflect(h,true,0).brow,0);Assert.Greater(AttackTells.Reflect(h,false,0).brow,0);
        }
        [Test] public void PokerFaceOnlyDoublesGensPhysicalEvidence()
        {
            var sampler=new FeatureSampler();var f=new FaceState{mouth=.3f};
            sampler.Tick(.1f,0,true,960,f);sampler.Tick(.1f,1,true,960,f);Assert.True(sampler.PokerFace);
            var brain=new OpponentBrain(roster[4],new Rng(23));double[] signals={.3,0,1,0,0};
            var normal=brain.Decide(signals);var poker=brain.Decide(signals,sampler.PokerFace);
            Assert.AreEqual(normal.contributions[2]*2,poker.contributions[2]);Assert.AreEqual(normal.contributions[0],poker.contributions[0]);
            f.gazeX=1;sampler.Tick(.1f,1,true,960,f);Assert.False(sampler.PokerFace);
        }
        [TestCase(3,3,2)][TestCase(4,2,2)][TestCase(5,4,1)]
        public void LateOpponentsLearnAtTheirThreshold(int opponent,int feature,int threshold)
        {
            var brain=new OpponentBrain(roster[opponent],new Rng(3));int before=brain.signs[feature];
            var signals=new double[5];signals[feature]=-before;var memory=new Memory();
            for(int i=0;i<threshold;i++)brain.Learn(signals,0,memory);
            Assert.AreEqual(-before,brain.signs[feature]);Assert.Contains(feature,memory.pending);
            var replay=new OpponentBrain(roster[opponent],new Rng(9));replay.Load(memory);Assert.AreEqual(-before,replay.signs[feature]);
        }
        [TestCase("haru")][TestCase("takumi")][TestCase("tome")]
        [TestCase("misaki")][TestCase("gen")][TestCase("mirror")]
        public void ReachableReasonsHaveSpokenLines(string opponent)
        {
            var data=new GameData(new Rng(7));
            int index=Array.FindIndex(roster,p=>p.id==opponent);
            var profile=roster[index].ForMatch(new PlayerHabitModel());
            if(opponent!="mirror"){
                // Gaze is the only daily twist that enables another feature.
                var date=new DateTime(2026,1,1);
                DailyOpponent daily=null;
                for(int day=0;day<365;day++){
                    daily=new DailyOpponent(date.AddDays(day),roster);
                    if(daily.index==index && daily.twist==Twist.Gaze)break;
                }
                Assert.AreEqual(index,daily.index);
                Assert.AreEqual(Twist.Gaze,daily.twist);
                daily.Apply(profile);
            }
            for(int feature=0;feature<profile.weights.Length;feature++){
                if(profile.weights[feature]==0)continue;
                var brain=new OpponentBrain(profile,new Rng(8));
                var signals=new double[profile.weights.Length];
                signals[feature]=-profile.signs[feature];
                void Check(int sign)
                {
                    var decision=brain.Decide(signals);
                    Assert.AreEqual(feature,decision.reason);
                    Assert.AreEqual(sign,decision.sign);
                    string baseId=decision.ReasonId(opponent,false);
                    Assert.AreEqual(baseId,data.FindReasonId(opponent,decision,false));
                    if(feature==2){
                        string expected=opponent=="tome"?baseId+"_NOSE":baseId;
                        Assert.AreEqual(expected,data.FindReasonId(opponent,decision,true));
                    }
                }
                Check(profile.signs[feature]);
                if(Array.IndexOf(profile.learn,feature)<0)continue;
                var memory=new Memory();
                for(int i=0;i<profile.threshold;i++)brain.Learn(signals,0,memory);
                Check(-profile.signs[feature]);
            }
        }
        [Test] public void GenUsesPositiveMouthLineAfterLearning()
        {
            var data=new GameData(new Rng(9));
            var gen=Array.Find(roster,p=>p.id=="gen");
            var brain=new OpponentBrain(gen,new Rng(10));
            var signals=new[]{1d,0,0,0,0};
            var memory=new Memory();
            for(int i=0;i<gen.threshold;i++)brain.Learn(signals,0,memory);
            var id=data.FindReasonId(gen.id,brain.Decide(signals),false);
            Assert.AreEqual("gen_REASON_MOUTH_POS",id);
            Assert.AreEqual("{other}で口元が緩んだ。だから{chosen}だ",data.Say(id));
        }
        [TestCase(1,.9f,.2f)][TestCase(2,-.9f,-.4f)]
        [TestCase(3,0f,.9f)][TestCase(4,1f,1f)]
        public void ExpressionEasesToPoseAndTogglesToNeutral(int key,float mouth,float brow)
        {
            var control=new ExpressionControl();
            var face=new FaceState();
            control.Tick(.075f,key,0,0,0,ref face);
            Assert.AreEqual(mouth*.75f,face.mouth,.0001f);
            Assert.AreEqual(brow*.75f,face.brow,.0001f);
            control.Tick(.075f,0,0,0,0,ref face);
            Assert.AreEqual(mouth,face.mouth);
            Assert.AreEqual(brow,face.brow);
            control.Tick(.15f,key,0,0,0,ref face);
            Assert.AreEqual(0,face.mouth);
            Assert.AreEqual(0,face.brow);
        }
        [TestCase(1,0,0)][TestCase(0,1,0)][TestCase(0,0,-1)]
        public void ManualAdjustmentClearsSelectedExpression(int mouth,int brow,int wheel)
        {
            var control=new ExpressionControl();
            var face=new FaceState();
            control.Tick(.075f,1,0,0,0,ref face);
            control.Tick(.08f,0,mouth,brow,wheel,ref face);
            Assert.AreEqual(.675f+mouth*.128f+wheel*.12f,face.mouth,.0001f);
            Assert.AreEqual(.15f+brow*.128f,face.brow,.0001f);
            control.Tick(.15f,1,0,0,0,ref face);
            Assert.AreEqual(.9f,face.mouth);
            Assert.AreEqual(.2f,face.brow);
        }
        [TestCase("haru","口・眉","口・目線・眉")]
        [TestCase("takumi","目線・口","目線・口")]
        [TestCase("tome","汗と鼻","汗と鼻・目線")]
        [TestCase("misaki","顔の動き","顔の動き・目線")]
        [TestCase("gen","ぜんぶ","ぜんぶ")]
        [TestCase("mirror","あなたの癖",null)]
        public void ReadingTagFollowsMatchWeights(string id,string normal,string gaze)
        {
            var profile=Array.Find(roster,p=>p.id==id).ForMatch(new PlayerHabitModel());
            Assert.AreEqual("見ている："+normal,profile.ReadingTag());
            if(gaze==null)return;
            for(int day=0;day<365;day++){
                var daily=new DailyOpponent(new DateTime(2026,1,1).AddDays(day),roster);
                if(roster[daily.index].id!=id||daily.twist!=Twist.Gaze)continue;
                daily.Apply(profile);
                Assert.AreEqual("見ている："+gaze,profile.ReadingTag());
                return;
            }
            Assert.Fail("目線のひねりの日が見つかりません："+id);
        }
        [Test] public void TomeExplanationSurvivesReloadAndLearningReset()
        {
            var save=new SaveData();
            Assert.IsFalse(save.NeedsTomeTutorial("haru"));
            Assert.IsTrue(save.NeedsTomeTutorial("tome"));
            save.tomeTutorialCompleted=true;
            var restored=new SaveData();
            UnityEngine.JsonUtility.FromJsonOverwrite(UnityEngine.JsonUtility.ToJson(save),restored);
            restored.ResetLearning();
            Assert.IsFalse(restored.NeedsTomeTutorial("tome"));
        }
        [Test] public void OnlyTomeHasLossHintAfterFirstLoss()
        {
            foreach(var profile in roster){
                Assert.IsNull(Tournament.LossHint(profile.id,0));
                Assert.AreEqual(profile.id=="tome"?"HINT_tome":null,Tournament.LossHint(profile.id,1));
                Assert.AreEqual("HINT_"+profile.id,Tournament.LossHint(profile.id,2));
            }
            Assert.AreEqual(.9f,Array.Find(roster,p=>p.id=="tome").pressure);
        }
        [Test] public void ShareIntentEncodesTheAuthoredResultText()
        {
            string url=GameRoot.ShareUrl(new GameData(new Rng(8)).Say("SHARE_TEXT"),"ゲンさん",3,"何度もだました顔");
            StringAssert.StartsWith("https://twitter.com/intent/tweet?text=%23",url);
            Assert.AreEqual("#カオでババぬき ゲンさんにジョーカーを3回引かせた\n称号『何度もだました顔』",Uri.UnescapeDataString(new Uri(url).Query.Substring(6)));
        }
        [Test] public void HoverTellsUseDistinctCardProbabilities()
        {
            Assert.True(AttackTells.LiftGlasses(true,.79f));Assert.False(AttackTells.LiftGlasses(false,.1f));
            Assert.AreEqual(.8f/1.5f,AttackTells.BubbleInterval(true));Assert.AreEqual(.8f,AttackTells.BubbleInterval(false));
        }
    }
}
