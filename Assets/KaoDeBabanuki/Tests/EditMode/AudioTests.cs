using System;
using System.IO;
using KaoDeBabanuki.Audio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace KaoDeBabanuki.Tests
{
    public class AudioTests
    {
        GameObject owner;
        [SetUp] public void Setup(){owner=new GameObject("Audio test");}
        [TearDown] public void Cleanup(){UnityEngine.Object.DestroyImmediate(owner);}

        [TestCase("SE_CLICK")][TestCase("BGM_TITLE")][TestCase("JINGLE_WIN")]
        public void ImportedFileOverridesFallback(string id)
        {
            var missing=new SfxSynth(owner,loadClip:path=>null);
            var fallback=missing.Resolve(id);
            if(id.StartsWith("SE_")){
                Assert.NotNull(fallback);
                UnityEngine.Object.DestroyImmediate(fallback);
            }else Assert.IsNull(fallback);

            var imported=Resources.Load<AudioClip>("Audio/"+id);
            Assert.NotNull(imported);
            Assert.AreSame(imported,new SfxSynth(owner).Resolve(id));
        }
        [Test] public void UnlistedSoundsCannotFallBackOrPlay()
        {
            var bank=new SfxSynth(owner,loadClip:path=>throw new AssertionException(path));
            Assert.IsNull(bank.Resolve("SE_CURSOR"));
            bank.Play("CURSOR");
            bank.Music("BGM_UNKNOWN");
            Assert.AreEqual(1,owner.GetComponents<AudioSource>().Length);
        }
        [Test] public void MusicCrossfadesAndDucksAtTheSpecifiedTimes()
        {
            var bank=new SfxSynth(owner);
            float title=bank.Gain("BGM_TITLE"),match=bank.Gain("BGM_MATCH");
            bank.Music("BGM_TITLE");bank.Tick(.5f);bank.Music("BGM_MATCH");
            var sources=owner.GetComponents<AudioSource>();
            bank.Tick(.25f);Assert.AreEqual(title*.5f,sources[1].volume);Assert.AreEqual(match*.5f,sources[2].volume);
            bank.Music("BGM_MATCH");bank.Tick(.25f);
            Assert.IsNull(sources[1].clip);Assert.AreEqual(match,sources[2].volume);
            bank.Quiet=true;bank.Tick(.2f);Assert.AreEqual(match*.5f,sources[2].volume);
            bank.Quiet=false;bank.Tick(.2f);Assert.AreEqual(match*.75f,sources[2].volume);
            bank.Tick(.2f);Assert.AreEqual(match,sources[2].volume);
        }
        [TestCase("JINGLE_WIN")][TestCase("JINGLE_LOSE")]
        public void ResultStopsMusicUntilNextScreenFadesIn(string id)
        {
            var bank=new SfxSynth(owner);
            bank.Music("BGM_TITLE");bank.Tick(.5f);
            bank.Music("BGM_MATCH");bank.Tick(.1f);
            bank.Music(id);bank.Tick(30);
            var sources=Array.FindAll(owner.GetComponents<AudioSource>(),s=>s.clip!=null);
            Assert.AreEqual(1,sources.Length);Assert.AreEqual(id,sources[0].clip.name);
            Assert.IsFalse(sources[0].loop);
            bank.Music("BGM_TITLE");
            var next=Array.Find(owner.GetComponents<AudioSource>(),s=>s.clip!=null);
            Assert.AreEqual("BGM_TITLE",next.clip.name);Assert.AreEqual(0,next.volume);
            bank.Tick(.25f);Assert.AreEqual(bank.Gain("BGM_TITLE")*.5f,next.volume);
        }
        [Test] public void NewSaveUsesSixAndEightAndExistingVolumesArePreserved()
        {
            const string key="kdb_save_v1";
            string previous=PlayerPrefs.HasKey(key)?PlayerPrefs.GetString(key):null;
            try{
                PlayerPrefs.DeleteKey(key);
                var save=Core.SaveData.Load();
                Assert.AreEqual(6,save.bgmVolume);Assert.AreEqual(8,save.seVolume);
                PlayerPrefs.SetString(key,"{}");
                Assert.AreEqual(10,Core.SaveData.Load().bgmVolume);Assert.AreEqual(10,Core.SaveData.Load().seVolume);
                foreach(int value in new[]{0,3,10}){
                    save.bgmVolume=value;save.seVolume=10-value;save.Store();
                    save=Core.SaveData.Load();
                    Assert.AreEqual(value,save.bgmVolume);Assert.AreEqual(10-value,save.seVolume);
                }
            }finally{
                if(previous==null)PlayerPrefs.DeleteKey(key);else PlayerPrefs.SetString(key,previous);
                PlayerPrefs.Save();
            }
        }
        [Test] public void ProductionCatalogResolvesAll11RecordingsWithImporterSettings()
        {
            var bank=new SfxSynth(owner);
            var ids=System.Text.RegularExpressions.Regex.Matches(Resources.Load<TextAsset>("Data/audio").text,@"""([A-Z_]+)""");
            string[] expected="BGM_TITLE BGM_MATCH JINGLE_WIN JINGLE_LOSE SE_CLICK SE_DRAW SE_PAIR SE_JOKER SE_LAUGH SE_TIMER SE_MATCHED".Split(' ');
            CollectionAssert.AreEquivalent(expected,Array.ConvertAll(Resources.LoadAll<AudioClip>("Audio"),clip=>clip.name));
            Assert.AreEqual(expected.Length,ids.Count);
            foreach(System.Text.RegularExpressions.Match entry in ids){
                string id=entry.Groups[1].Value;
                var clip=Resources.Load<AudioClip>("Audio/"+id);
                Assert.IsNotNull(clip,id);Assert.AreSame(clip,bank.Resolve(id),id);
                var importer=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
                Assert.AreEqual(id.StartsWith("BGM_")?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad,importer.defaultSampleSettings.loadType,id);
                Assert.AreEqual(.5f,importer.GetOverrideSampleSettings("WebGL").quality,.001f,id);
            }
        }
        [Test] public void TitleMatchesTheLoopRecording()
        {
            Assert.IsTrue(SfxSynth.IsBonDanceRecording());
        }
        [Test] public void PublishedCreditsIncludeTheSuppliedAuthorsAndSources()
        {
            const string path="Docs/AUDIO_CREDITS.md";
            if(!File.Exists(path))Assert.Ignore("No production audio credits supplied");
            string credits=Core.GameRoot.ReadCredits();
            int entries=0;
            foreach(var line in File.ReadLines(path)){
                var cells=line.Trim().Trim('|').Split('|');
                if(cells.Length!=5 || !cells[3].Trim().StartsWith("https://"))continue;
                StringAssert.Contains(cells[2].Trim(),credits);
                StringAssert.Contains(cells[3].Trim(),credits);
                entries++;
            }
            Assert.AreEqual(11,entries);
        }
        [Serializable] class Levels {public float SE_CLICK,BGM_MATCH;}
        [Test] public void ResourcesGainsAreAppliedByFullId()
        {
            var expected=JsonUtility.FromJson<Levels>(Resources.Load<TextAsset>("Data/audio").text);
            var bank=new SfxSynth(owner);
            Assert.AreEqual(expected.SE_CLICK,bank.Gain("SE_CLICK"));
            Assert.AreEqual(expected.BGM_MATCH,bank.Gain("BGM_MATCH"));
            Assert.AreEqual(1,bank.Gain("SE_UNKNOWN"));
        }
    }
}
