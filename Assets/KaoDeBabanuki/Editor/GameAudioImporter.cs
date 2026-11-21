using UnityEditor;
using UnityEngine;

namespace KaoDeBabanuki.Editor
{
    sealed class GameAudioImporter : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if(!assetPath.StartsWith("Assets/KaoDeBabanuki/Resources/Audio/",System.StringComparison.Ordinal))return;
            var importer=(AudioImporter)assetImporter;
            var settings=importer.defaultSampleSettings;
            bool bgm=System.IO.Path.GetFileName(assetPath).StartsWith("BGM_",System.StringComparison.Ordinal);
            settings.loadType=bgm?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            settings.quality=.5f;
            importer.defaultSampleSettings=settings;
        }
    }
}
