using NUnit.Framework;
using KaoDeBabanuki.Face;
namespace KaoDeBabanuki.Tests
{
    public class FaceTests
    {
        [Test] public void PressureAndRelaxation(){var n=new NervousSystem();FaceState f=default;n.Tick(1,true,false,.8f,true,ref f);Assert.AreEqual(.36f,f.nervous,.0001f);Assert.Greater(f.sweat,0);n.Tick(1,true,false,1,false,ref f);Assert.AreEqual(.06f,f.nervous,.0001f);Assert.Zero(f.sweat);}
        [Test] public void BreathRunsOutAfterThreeSeconds(){var n=new NervousSystem();FaceState f=default;for(int i=0;i<30;i++)n.Tick(.1f,true,true,1,true,ref f);Assert.IsTrue(n.Puha);Assert.AreEqual(.35f,f.nervous,.001f);Assert.AreEqual(1,f.nostril);n.Tick(1,false,false,1,true,ref f);Assert.AreEqual(1,n.Air);n.Tick(.1f,false,true,1,true,ref f);Assert.IsFalse(f.breath);}
        [Test] public void MouthBoundaryAndSwapTiming(){var m=new MouthSwapper();m.Tick(.16f,0,1);Assert.AreEqual(4,m.Index);m.Tick(.17f,0,.001f);m.Tick(.1f,0,.03f);Assert.AreEqual(4,m.Index);m.Tick(.1f,0,.015f);Assert.AreEqual(5,m.Index);for(int i=0;i<30;i++)m.Tick(i%2==0?.12f:.13f,0,.01f);Assert.AreEqual(5,m.Index);}
    }
}
