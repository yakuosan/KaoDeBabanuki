using NUnit.Framework;
using KaoDeBabanuki.Face;
namespace KaoDeBabanuki.Tests
{
    public class FaceTests
    {
        [TestCase(-1f,.9f)][TestCase(-.5f,.45f)][TestCase(0f,0f)]
        [TestCase(.5f,.1f)][TestCase(1f,.2f)]
        public void ExpressionControlsMouthAndBrow(float expr,float brow)
        {
            var input=new ExpressionControl();
            FaceState face=default;
            input.Tick(.08f,0,5*expr,ref face);
            input.Tick(.1f,0,0,ref face);
            Assert.AreEqual(expr,face.expr,.00001f);
            Assert.AreEqual(expr,face.mouth,.00001f);
            Assert.AreEqual(brow,face.brow,.00001f);
        }
        [Test] public void WheelInterpolatesAndKeysMoveAtTwoUnitsPerSecond()
        {
            var input=new ExpressionControl();
            FaceState face=default;
            input.Tick(.04f,0,1,ref face);Assert.AreEqual(.1f,face.expr,.00001f);
            input.Tick(.04f,0,0,ref face);Assert.AreEqual(.2f,face.expr,.00001f);
            input.Tick(.2f,-1,0,ref face);Assert.AreEqual(-.2f,face.expr,.00001f);
            input.Tick(1,1,0,ref face);Assert.AreEqual(1,face.expr);
        }
        [TestCase(false,false,.4f)][TestCase(false,true,.418f)]
        [TestCase(true,false,.6f)][TestCase(true,true,.618f)]
        public void GazeAndFingerContributeIndependently(bool gaze,bool finger,float expected)
        {
            var nerves=new NervousSystem();
            FaceState face=default;
            nerves.Tick(.5f,true,false,.9f,true,ref face);
            nerves.Tick(.1f,gaze,finger,.9f,true,ref face);
            Assert.AreEqual(expected,face.nervous,.00001f);
            nerves.Tick(1,true,true,.9f,false,ref face);
            Assert.AreEqual(expected-.3f,face.nervous,.00001f);
        }
        [Test] public void CentralGazeIsNeutralEvenAtTheBoundaries()
        {
            foreach(int joker in new[]{0,1}){
                Assert.False(NervousSystem.LooksAtJoker(900,joker));
                Assert.False(NervousSystem.LooksAtJoker(1020,joker));
            }
            Assert.True(NervousSystem.LooksAtJoker(899,0));
            Assert.True(NervousSystem.LooksAtJoker(1021,1));
        }
        [TestCase(2,-2,1,true)][TestCase(2,2,1,false)]
        [TestCase(2,-2,-1,false)][TestCase(1,-1,1,false)]
        public void FunnyRequiresEnoughRecentTravelAndTwoReversals(int a,int b,int c,bool funny)
        {
            var input=new ExpressionControl();
            FaceState face=default;
            foreach(int notches in new[]{a,b,c})input.Tick(.08f,0,notches,ref face);
            Assert.AreEqual(funny,face.Funny);
            input.Tick(.5f,0,0,ref face);
            Assert.False(face.Funny);
        }
        [Test] public void TwoFingersKeepTheirInitialRolesUntilReleased()
        {
            var pad=new KaoDeBabanuki.Core.TouchPad();
            var gaze=UnityEngine.Vector2.zero;
            float expr=0;
            pad.Begin(7,new UnityEngine.Vector2(200,600));
            pad.Begin(9,new UnityEngine.Vector2(1810,850));
            pad.Move(7,new UnityEngine.Vector2(900,10),ref gaze,ref expr);
            pad.Move(9,new UnityEngine.Vector2(-1200,-160),ref gaze,ref expr);
            Assert.AreEqual(new UnityEngine.Vector2(1800,20),gaze);
            Assert.AreEqual(1,expr);
            pad.End(9);
            pad.Move(9,new UnityEngine.Vector2(0,160),ref gaze,ref expr);
            Assert.AreEqual(1,expr);
        }
        [Test] public void MouthBoundaryAndSwapTiming(){var m=new MouthSwapper();m.Tick(.16f,0,1);Assert.AreEqual(4,m.Index);m.Tick(.17f,0,.001f);m.Tick(.1f,0,.03f);Assert.AreEqual(4,m.Index);m.Tick(.1f,0,.015f);Assert.AreEqual(5,m.Index);for(int i=0;i<30;i++)m.Tick(i%2==0?.12f:.13f,0,.01f);Assert.AreEqual(5,m.Index);}
    }
}
