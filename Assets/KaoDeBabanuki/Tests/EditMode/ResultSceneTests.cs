using System;
using System.Collections;
using System.Reflection;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.AI;
using KaoDeBabanuki.Match;

namespace KaoDeBabanuki.Tests
{
    public class ResultSceneTests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        // Exercise the scene wiring for each opponent with recorded end-of-defense
        // inputs. Preserve any real save and play log on the editor's machine.
        [UnityTest] public IEnumerator TournamentFromTitleToEndingSavesSixResultCards()
        {
            EditorSceneManager.OpenScene("Assets/KaoDeBabanuki/Scenes/Main.unity");
            yield return new EnterPlayMode();
            yield return null;
            var root=UnityEngine.Object.FindObjectOfType<GameRoot>();
            var t=typeof(GameRoot);
            var saveKey="kdb_save_v1";string oldSave=PlayerPrefs.HasKey(saveKey)?PlayerPrefs.GetString(saveKey):null;
            string path=Path.GetTempFileName();
            t.GetField("LogPath",Private).SetValue(root,path);

            try{

                t.GetField("save",Private).SetValue(root,new SaveData());
                t.GetField("tutorialDone",Private).SetValue(root,true);
                void ClickTag(int index)
                {
                    var tags=(IList)t.GetField("tags",Private).GetValue(root);
                    var tag=tags[index];
                    ((Action)tag.GetType().GetField("action").GetValue(tag))();
                }
                void FinishStory(int lines)
                {
                    for(int j=0;j<lines*2;j++)t.GetMethod("AdvanceStory",Private).Invoke(root,null);
                }
                ClickTag(0);FinishStory(6);
                string[] ids={"haru","takumi","tome","misaki","gen","mirror"};
                int[] pre={3,4,4,4,4,7};
                for(int i=0;i<6;i++){
                    ClickTag(0);FinishStory(pre[i]);
                    Assert.AreEqual("Match",t.GetField("screen",Private).GetValue(root).ToString());
                    Assert.AreEqual(i,t.GetField("round",Private).GetValue(root));
                    root.StopAllCoroutines();
                    var sampler=new FeatureSampler();sampler.Tick(.1f,0,true,1200,new FaceState{mouth=.8f,sweat=1,blush=.2f});
                    t.GetField("sampler",Private).SetValue(root,sampler);
                    var brain=(OpponentBrain)t.GetField("brain",Private).GetValue(root);
                    var rules=(MatchRules)t.GetField("rules",Private).GetValue(root);
                    var signals=sampler.Signals();var d=brain.Decide(signals);int joker=rules.Joker;d.side=joker;
                    var recType=t.GetNestedType("RoundRecord",BindingFlags.NonPublic);
                    var record=Activator.CreateInstance(recType);
                    recType.GetField("face").SetValue(record,new FaceState{mouth=.8f,sweat=1,blush=.2f});
                    recType.GetField("reason").SetValue(record,"勘");recType.GetField("joker").SetValue(record,true);recType.GetField("decision").SetValue(record,d);
                    ((IList)t.GetField("rounds",Private).GetValue(root)).Add(record);
                    rules.Draw(joker,0);
                    t.GetMethod("RecordDecision",Private).Invoke(root,new object[]{d,signals,joker,false,record});
                    rules.Draw(1,0);t.GetField("playing",Private).SetValue(root,false);
                    t.GetMethod("ShowResult",Private).Invoke(root,null);
                    yield return null;
                    var saved=SaveData.Load();
                    CollectionAssert.Contains(saved.titles,"一発勝負の顔");
                    Assert.AreEqual(i+1,saved.stage);
                    Assert.AreEqual(i+1,saved.defeated.Count);
                    var rows=File.ReadAllLines(path);Assert.AreEqual(i+2,rows.Length);StringAssert.EndsWith(",勝ち",rows[i+1]);
                    if(i==5){
                        string shot=Path.GetTempFileName();
                        var image=new Texture2D(2,2);
                        try{
                            t.GetMethod("WriteShot",Private).Invoke(root,new object[]{shot});
                            Assert.True(image.LoadImage(File.ReadAllBytes(shot)));
                            Assert.AreEqual(1200,image.width);Assert.AreEqual(675,image.height);
                        }finally{File.Delete(shot);UnityEngine.Object.Destroy(image);}
                    }
                    ClickTag(0);FinishStory(2);
                }
                FinishStory(7);
                Assert.AreEqual("Title",t.GetField("screen",Private).GetValue(root).ToString());
                var complete=SaveData.Load();
                CollectionAssert.AreEquivalent(ids,complete.defeated);
                Assert.IsFalse(complete.endingPending);
                ClickTag(1);ClickTag(3);
                Assert.AreEqual("Free",t.GetField("mode",Private).GetValue(root).ToString());
                Assert.AreEqual(3,t.GetField("round",Private).GetValue(root));
                t.GetMethod("Pause",Private).Invoke(root,null);Assert.AreEqual(0,Time.timeScale);
                ClickTag(0);Assert.Greater(Time.timeScale,0);
                t.GetMethod("Pause",Private).Invoke(root,null);ClickTag(2);
                ClickTag(2);Assert.AreEqual("Daily",t.GetField("screen",Private).GetValue(root).ToString());
                ClickTag(0);Assert.Less((int)t.GetField("round",Private).GetValue(root),5);
                t.GetMethod("Pause",Private).Invoke(root,null);ClickTag(2);
                ClickTag(4);ClickTag(0);
                Assert.AreEqual(5,SaveData.Load().bgmVolume);
                ClickTag(7);ClickTag(0);
                CollectionAssert.AreEquivalent(ids,SaveData.Load().defeated);
                Assert.Zero(SaveData.Load().habit.Defenses);
            }finally{
                if(oldSave==null)PlayerPrefs.DeleteKey(saveKey);else PlayerPrefs.SetString(saveKey,oldSave);
                PlayerPrefs.Save();
                File.Delete(path);
            }
            yield return new ExitPlayMode();
        }
    }
}
