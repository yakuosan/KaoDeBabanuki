using NUnit.Framework;
using KaoDeBabanuki.Online;

namespace KaoDeBabanuki.Tests
{
    public class OnlineTests
    {
        [UnityEngine.TestTools.UnityTest]
        public System.Collections.IEnumerator FirstOnlineDealDisplaysWithoutAnAiProfile()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/KaoDeBabanuki/Scenes/Main.unity");
            yield return new UnityEngine.TestTools.EnterPlayMode();
            yield return null;
            var root=UnityEngine.Object.FindObjectOfType<KaoDeBabanuki.Core.GameRoot>();
            const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var handle=root.GetType().GetMethod("HandleOnline",flags);
            handle.Invoke(root,new object[]{new Packet("matched"){match="test",seat=0,holder=0}});
            handle.Invoke(root,new object[]{new Packet("deal"){match="test",seat=0,holder=0,turn=1,joker=1}});
            yield return null;
            Assert.AreEqual("OnlinePlay",root.GetType().GetField("screen",flags).GetValue(root).ToString());
            yield return new UnityEngine.TestTools.ExitPlayMode();
        }
        [Test] public void DrawWindowAndPrivateHandFollowTheDeal()
        {
            var s=new MatchSession();
            s.Apply(new Packet("deal"){seat=0,holder=0,joker=1,turn=1},10);
            Assert.True(s.Defense);Assert.AreEqual(1,s.Joker);Assert.False(s.CanPick(13));
            s.Apply(new Packet("deal"){seat=0,holder=1,turn=2},20);
            Assert.AreEqual(-1,s.Joker);Assert.False(s.CanPick(21.99));
            Assert.True(s.CanPick(22));Assert.AreEqual(5,s.Remaining(30));Assert.False(s.CanPick(35));
            s.Apply(new Packet("decide"),25);Assert.False(s.CanPick(26));
        }
        [Test] public void ReconnectUsesServerTimeSeatAndScore()
        {
            var s=new MatchSession();
            var deal=new Packet("deal"){seat=1,holder=0,turn=4,given=2,elapsed=6};
            s.Apply(deal,16);s.Apply(new Packet("waiting_peer"),18);
            Assert.False(s.CanPick(19));
            deal.elapsed=8;s.Apply(deal,30);
            Assert.AreEqual(7,s.Remaining(30));Assert.True(s.CanPick(30));
            s.Apply(new Packet("finished"){seat=1,winner=1,given=2,forfeit=true},50);
            Assert.AreEqual(TurnState.Finished,s.State);Assert.AreEqual(2,s.Given);Assert.AreEqual(s.Seat,s.Winner);
        }
    }
}
