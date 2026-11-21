using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using KaoDeBabanuki.Core;
namespace KaoDeBabanuki.Editor
{
    public sealed class PaperImporter : AssetPostprocessor, IPreprocessBuildWithReport
    {
        const string Dir="Assets/KaoDeBabanuki/Art";
        const string Catalog="Assets/KaoDeBabanuki/Resources/Paper.asset";
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith(Dir+"/")) return;
            var t=(TextureImporter)assetImporter;
            t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;
            t.spritePixelsPerUnit=100;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;
            t.isReadable=true;t.mipmapEnabled=false;t.alphaIsTransparency=true;
            if(assetPath.Contains("/FX_SPOT")){
                var web=t.GetPlatformTextureSettings("WebGL");
                web.overridden=true;web.maxTextureSize=1024;
                web.format=TextureImporterFormat.RGBA32;
                t.SetPlatformTextureSettings(web);
            }
            var settings=new TextureImporterSettings();t.ReadTextureSettings(settings);
            settings.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(settings);
        }
        public int callbackOrder=>0;
        public void OnPreprocessBuild(BuildReport report)=>Sync();
        [MenuItem("KaoDeBabanuki/Refresh paper catalog")]
        public static void Sync()
        {
            var c=AssetDatabase.LoadAssetAtPath<ArtCatalog>(Catalog);
            if(!c){c=ScriptableObject.CreateInstance<ArtCatalog>();AssetDatabase.CreateAsset(c,Catalog);}
            c.pieces=AssetDatabase.FindAssets("t:Sprite",new[]{Dir}).Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(p=>p).Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();
            EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
        }
    }
}
