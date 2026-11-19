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
        [Test] public void SamplingSeparatesHoverAndGlobalGaze()
        {
            var s=new FeatureSampler();var f=new FaceState{mouth=1,nostril=1};
            s.Tick(.1f,0,false,720,f);s.Tick(.1f,1,true,1200,f);
            Assert.AreEqual(0,s.G);Assert.AreEqual(-1,s.Signals()[0]);Assert.AreEqual(-.6,s.Signals()[2],1e-7);
        }
    }
}
