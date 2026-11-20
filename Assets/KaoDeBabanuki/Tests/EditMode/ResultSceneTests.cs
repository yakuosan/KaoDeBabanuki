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
        [UnityTest] public IEnumerator ThreeResultCardsRestoreLearningAndRecordExactlyOneRowEach()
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
                for(int i=0;i<3;i++){
                    t.GetMethod("StartMatch",Private).Invoke(root,new object[]{i});
                    root.StopAllCoroutines();
                    var sampler=new FeatureSampler();sampler.Tick(.1f,0,true,1200,new FaceState{mouth=.8f,nostril=1});
                    t.GetField("sampler",Private).SetValue(root,sampler);
                    var brain=(OpponentBrain)t.GetField("brain",Private).GetValue(root);
                    var rules=(MatchRules)t.GetField("rules",Private).GetValue(root);
                    var signals=sampler.Signals();var d=brain.Decide(signals);int joker=rules.Joker;d.side=joker;
                    var recType=t.GetNestedType("RoundRecord",BindingFlags.NonPublic);
                    var record=Activator.CreateInstance(recType);
                    recType.GetField("face").SetValue(record,new FaceState{mouth=.8f,nostril=1});
                    recType.GetField("reason").SetValue(record,"勘");recType.GetField("joker").SetValue(record,true);recType.GetField("decision").SetValue(record,d);
                    ((IList)t.GetField("rounds",Private).GetValue(root)).Add(record);
                    rules.Draw(joker,0);
                    t.GetMethod("RecordDecision",Private).Invoke(root,new object[]{d,signals,joker,false,record});
                    rules.Draw(1,0);t.GetField("playing",Private).SetValue(root,false);
                    t.GetMethod("ShowResult",Private).Invoke(root,null);
                    yield return null;
                    var saved=SaveData.Load();
                    CollectionAssert.Contains(saved.titles,"一発勝負の顔");
                    Assert.AreEqual((i+1)%3,saved.stage);
                    Assert.AreEqual(i+1,saved.defeated.Count);
                    var rows=File.ReadAllLines(path);Assert.AreEqual(i+2,rows.Length);StringAssert.EndsWith(",勝ち",rows[i+1]);
                }
                CollectionAssert.AreEquivalent(new[]{"haru","takumi","tome"},SaveData.Load().defeated);
            }finally{
                if(oldSave==null)PlayerPrefs.DeleteKey(saveKey);else PlayerPrefs.SetString(saveKey,oldSave);
                PlayerPrefs.Save();
                File.Delete(path);
            }
            yield return new ExitPlayMode();
        }
    }
}
