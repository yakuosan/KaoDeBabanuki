using System;
using UnityEngine;
using TMPro;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot : MonoBehaviour
    {
        public Font[] fonts;
        [HideInInspector] public bool useTitleLoop;
        public Canvas canvas;
        void Start()
        {
#if UNITY_EDITOR
            useTitleLoop=Audio.SfxSynth.IsBonDanceRecording();
#endif
            StartGame();
        }
        partial void StartGame();
    }

    public static class FontProvider
    {
        public static TMP_FontAsset Create(Font font)
        {
            var asset = TMP_FontAsset.CreateFontAsset(font);
            asset.isMultiAtlasTexturesEnabled = true;
            return asset;
        }
    }

    public sealed class Rng
    {
        readonly System.Random random;
        public Rng(int seed) { random = new System.Random(seed); }
        public float Value() => (float)random.NextDouble();
        public int Next(int min, int exclusiveMax) => random.Next(min, exclusiveMax);
        public float Range(float min, float max) => min + (max-min)*Value();
    }

    [Serializable]
    public sealed partial class SaveData
    {
        const string Key = "kdb_save_v1";
        public int stage,onlineWins,onlineLosses;
        public static SaveData Load()
        {
            var save=new SaveData();
            if(PlayerPrefs.HasKey(Key)){
                // Older saves without volume fields used the original full-volume defaults.
                save.bgmVolume=save.seVolume=10;
                JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Key),save);
            }
            return save;
        }
        public void Store() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(this)); PlayerPrefs.Save(); }
    }
}
