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
