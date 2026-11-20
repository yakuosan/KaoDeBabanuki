using NUnit.Framework;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Match;
namespace KaoDeBabanuki.Tests
{
    public class MatchTests
    {
        static OpponentBrain Haru()=>new OpponentBrain(new GameData(new Rng(1)).profiles[0],new Rng(2));
        [TestCase(0,.5)][TestCase(1,.002472623)][TestCase(-1,.997527377)]
        public void MouthProbability(double mouth,double expected)
        {
            var d=Haru().Decide(new[]{mouth,0d,0,0,0});Assert.AreEqual(expected,d.pLeft,.000001);
            Assert.AreEqual(expected*.85+.075,d.pRight,.000001);
        }
        [Test] public void LargestContributionAndGuess(){var brain=Haru();Assert.AreEqual(1,brain.Decide(new[]{.1,1,0,0,0}).reason);Assert.AreEqual(-1,brain.Decide(new double[5]).reason);}
        [Test] public void LaughRequiresContactAndOnlyOnce(){var brain=Haru();Assert.False(brain.TickLaugh(2,true,false));Assert.True(brain.TickLaugh(.01f,true,true));Assert.False(brain.TickLaugh(2,true,true));}
        [Test] public void TransferShuffleAndPair(){var m=new MatchRules(1);m.Draw(1,0);Assert.AreEqual(Phase.Attack,m.Phase);m.Draw(0,1);Assert.AreEqual(Phase.Defense,m.Phase);m.Draw(1,1);m.Draw(0,0);Assert.AreEqual(Phase.Win,m.Phase);Assert.AreEqual(2,m.Given);Assert.AreEqual(1,m.Taken);m=new MatchRules(0);m.Draw(1,0);Assert.AreEqual(Phase.Lose,m.Phase);}
        [TestCase(0)][TestCase(1)]
        public void TomeUsuallyDrawsJokerWhenPlayerLooksOppositeTheFinger(int joker)
        {
            var rng=new Rng(1400+joker);
            var tome=new GameData(rng).profiles[2];
            var brain=new OpponentBrain(tome,rng);
            const int rounds=512;
            const float dt=1f/60;
            double probability=0;
            for(int round=0;round<rounds;round++){
                var nerves=new NervousSystem();
                var samples=new FeatureSampler();
                FaceState face=default;
                int side=rng.Next(0,2),visits=rng.Next(3,5);
                for(int visit=0;visit<visits;visit++){
                    for(float t=0;t<.35f;t+=dt){
                        nerves.Tick(dt,false,false,tome.pressure,true,ref face);
                        samples.Tick(dt,-1,false,960,face);
                    }
                    float cursor=side==0?1080:840;
                    float stay=rng.Range(1.6f,2.4f);
                    for(float t=0;t<stay;t+=dt){
                        nerves.Tick(dt,NervousSystem.LooksAtJoker(cursor,joker),side==joker,tome.pressure,true,ref face);
                        samples.Tick(dt,side,t>=.25f,cursor,face);
                    }
                    if(rng.Value()<.75f)side=1-side;
                }
                var decision=brain.Decide(samples.Signals());
                probability+=joker==1?decision.pRight:1-decision.pRight;
            }
            double mean=probability/rounds;
            TestContext.WriteLine("Mean joker probability: "+mean.ToString("F4"));
            Assert.Greater(mean,.80);
        }
        [Test] public void SamplingSeparatesHoverAndGlobalGaze()
        {
            var s=new FeatureSampler();var f=new FaceState{mouth=1,sweat=1,blush=.2f};
            s.Tick(.1f,0,false,720,f);s.Tick(.1f,1,true,1200,f);
            Assert.AreEqual(0,s.G);Assert.AreEqual(-1,s.Signals()[0]);Assert.AreEqual(-.6,s.Signals()[2],1e-7);
        }
    }
}
