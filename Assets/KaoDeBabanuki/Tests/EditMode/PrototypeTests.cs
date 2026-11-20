using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Match;
using KaoDeBabanuki.AI;
namespace KaoDeBabanuki.Tests
{
    public class PrototypeTests
    {
        [Test] public void TakumiCarriesTwoMissesAcrossRematches()
        {
            var rng=new Rng(123);var p=new GameData(rng).profiles[1];var memory=new Memory();
            var signals=new[]{0d,0,0,0,-1};
            var brain=new OpponentBrain(p,rng);brain.Learn(signals,0,memory);Assert.AreEqual(1,brain.miss[4]);
            var saved=JsonUtility.FromJson<Memory>(JsonUtility.ToJson(memory));brain=new OpponentBrain(p,rng);brain.Load(saved);
            brain.Learn(signals,0,saved);Assert.AreEqual(-1,brain.signs[4]);Assert.AreEqual(0,brain.miss[4]);CollectionAssert.Contains(saved.pending,4);
            Assert.Greater(brain.Decide(signals).pLeft,.99);
        }
        [Test] public void HabitSkipsWeakSignalsAndTracksDirection()
        {
            var h=new PlayerHabitModel();h.Record(new[]{1d,.15,0,-1,.7},0);h.Record(new[]{1d,-.1,0,1,.7},1);
            Assert.Zero(h.n[1]);Assert.Zero(h.Habit(0));Assert.AreEqual(-1,h.Habit(3));
        }
        [TestCase(true,true,3,2,0,"笑わせて勝った顔")]
        [TestCase(true,false,3,2,0,"何度もだました顔")]
        [TestCase(true,false,1,0,0,"一発勝負の顔")]
        [TestCase(true,false,2,1,0,"ポーカーフェイス見習い")]
        [TestCase(false,false,0,0,2,"汗は正直")]
        [TestCase(false,false,0,0,4,"目は口ほどにものを言う")]
        [TestCase(false,false,0,0,0,"顔に全部書いてある")]
        [TestCase(false,false,0,0,1,"眉が跳ねた顔")]
        [TestCase(false,false,0,0,3,"動きすぎた顔")]
        [TestCase(false,false,0,0,-1,"運が悪かった顔")]
        public void TitleOrder(bool win,bool laughed,int given,int taken,int reason,string expected)
            =>Assert.AreEqual(expected,Titles.For(win,laughed,given,taken,reason));
        [Test] public void TakumiSelectsPositiveMouthDialogueAfterLearning()
        {
            var rng=new Rng(5);
            var data=new GameData(rng);
            var takumi=data.profiles.Single(p=>p.id=="takumi");
            var brain=new OpponentBrain(takumi,rng);
            var memory=new Memory();
            double[] signals={1,0,0,0,0};
            brain.Learn(signals,0,memory);
            brain.Learn(signals,0,memory);
            string id=brain.Decide(signals).ReasonId(takumi.id);
            Assert.AreEqual("takumi_REASON_MOUTH_POS",id);
            Assert.AreEqual("{other}で口元が緩んでた。だから{chosen}",data.Say(id));
        }
        [Test] public void EveryAuthoredLineHasAResource()
        {
            var data=new GameData(new Rng(5));
            var doc=System.IO.File.ReadAllLines("Docs/DIALOGUE.md");
            foreach(string row in doc){
                var match=System.Text.RegularExpressions.Regex.Match(row,@"^\| (\w+_\w+) \|");
                if(match.Success)Assert.AreEqual(!row.Contains("v1.4 で廃止"),data.Has(match.Groups[1].Value),match.Groups[1].Value);
            }
            foreach(var p in data.profiles.Take(3)){
                foreach(string key in new[]{"HOVER","DECIDE","REASON_GUESS","ATK_IDLE","GOT_SAFE","GOT_JOKER","YOU_SAFE","YOU_JOKER"})
                    Assert.True(data.Has(p.id+"_"+key));
                Assert.AreNotEqual(data.Say(p.id+"_HOVER"),data.Say(p.id+"_HOVER"));
            }
        }
        [Test] public void TomeIgnoresSmileButReadsSweat()
        {
            var rng=new Rng(12);var b=new OpponentBrain(new GameData(rng).profiles[2],rng);
            Assert.AreEqual(.5,b.Decide(new[]{1d,1,0,1,1}).pLeft);
            Assert.Greater(b.Decide(new[]{0d,0,.6,0,0}).pLeft,.98);
        }
    }
}
