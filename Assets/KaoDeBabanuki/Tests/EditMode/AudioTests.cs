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
        const string Folder="Assets/KaoDeBabanuki/Resources/Audio/";
        GameObject owner;
        [SetUp] public void Setup(){owner=new GameObject("Audio test");}
        [TearDown] public void Cleanup(){UnityEngine.Object.DestroyImmediate(owner);}

        static void WriteTone(string path)
        {
            using(var wav=new BinaryWriter(File.Create(path))){
                const int samples=4410;
                wav.Write("RIFF".ToCharArray());wav.Write(36+samples*2);wav.Write("WAVEfmt ".ToCharArray());
                wav.Write(16);wav.Write((short)1);wav.Write((short)1);wav.Write(44100);wav.Write(88200);
                wav.Write((short)2);wav.Write((short)16);wav.Write("data".ToCharArray());wav.Write(samples*2);
                for(int i=0;i<samples;i++)wav.Write((short)(2000*Math.Sin(i*.1)));
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        }
        [TestCase("SE_")][TestCase("BGM_")][TestCase("JINGLE_")]
        public void ImportedFileOverridesFallback(string prefix)
        {
            string id=prefix+"TEST_"+Guid.NewGuid().ToString("N"),path=Folder+id+".wav";
            var bank=new SfxSynth(owner);var fallback=bank.Resolve(id);
            if(prefix=="SE_"){Assert.NotNull(fallback);UnityEngine.Object.DestroyImmediate(fallback);}
            else Assert.IsNull(fallback);
            try{
                WriteTone(path);
                bank=new SfxSynth(owner);
                var imported=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                Assert.NotNull(imported);Assert.AreSame(imported,bank.Resolve(id));
                var importer=(AudioImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(prefix=="BGM_"?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad,importer.defaultSampleSettings.loadType);
                var web=importer.GetOverrideSampleSettings("WebGL");
                Assert.AreEqual(.5f,web.quality,.001f);
            }finally{AssetDatabase.DeleteAsset(path);}
        }
        [Test] public void MusicCrossfadesAndDucksAtTheSpecifiedTimes()
        {
            string first="BGM_TEST_"+Guid.NewGuid().ToString("N"),second="BGM_TEST_"+Guid.NewGuid().ToString("N");
            try{
                WriteTone(Folder+first+".wav");WriteTone(Folder+second+".wav");
                var bank=new SfxSynth(owner);bank.Music(first);bank.Tick(.5f);bank.Music(second);
                var sources=owner.GetComponents<AudioSource>();
                bank.Tick(.25f);Assert.AreEqual(.5f,sources[1].volume);Assert.AreEqual(.5f,sources[2].volume);
                bank.Tick(.25f);Assert.IsNull(sources[1].clip);Assert.AreEqual(1,sources[2].volume);
                bank.Quiet=true;bank.Tick(.2f);Assert.AreEqual(.5f,sources[2].volume);
                bank.Quiet=false;bank.Tick(.2f);Assert.AreEqual(.75f,sources[2].volume);
                bank.Tick(.2f);Assert.AreEqual(1,sources[2].volume);
            }finally{
                AssetDatabase.DeleteAsset(Folder+first+".wav");AssetDatabase.DeleteAsset(Folder+second+".wav");
            }
        }
        [Serializable] class Levels {public float SE_BUBBLE,BGM_MATCH;}
        [Test] public void ResourcesGainsAreAppliedByFullId()
        {
            var expected=JsonUtility.FromJson<Levels>(Resources.Load<TextAsset>("Data/audio").text);
            var bank=new SfxSynth(owner);
            Assert.AreEqual(expected.SE_BUBBLE,bank.Gain("SE_BUBBLE"));
            Assert.AreEqual(expected.BGM_MATCH,bank.Gain("BGM_MATCH"));
            Assert.AreEqual(1,bank.Gain("SE_UNKNOWN"));
        }
    }
}
