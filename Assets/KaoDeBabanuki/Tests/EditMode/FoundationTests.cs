using NUnit.Framework;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Tests
{
    public class FoundationTests
    {
        [Test] public void SeedRepeats(){Assert.AreEqual(new Rng(42).Value(),new Rng(42).Value());}
        [Test] public void EaseEndpoints(){Assert.AreEqual(0,Tween.Sine(0));Assert.AreEqual(1,Tween.Sine(1));Assert.AreEqual(1,Tween.Back(1));}
    }
}
