using KaoDeBabanuki.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KaoDeBabanuki.Editor
{
    sealed class ReleaseSceneAssets : BuildPlayerProcessor,IProcessSceneWithReport
    {
        public override int callbackOrder=>0;

        public override void PrepareForBuild(BuildPlayerContext context)
        {
            foreach(string path in System.IO.Directory.GetFiles("Assets/KaoDeBabanuki/Fonts/Licenses","*.txt"))
                context.AddAdditionalPathToStreamingAssets(path,"Licenses/"+System.IO.Path.GetFileName(path));
        }

        public void OnProcessScene(Scene scene,BuildReport report)
        {
            if(report==null)return;
            foreach(var obj in scene.GetRootGameObjects()){
                var game=obj.GetComponent<GameRoot>();
                if(!game)continue;
                game.productionMusicLoops=Audio.SfxSynth.IdentifyProductionLoops();
                if((report.summary.options & BuildOptions.Development)!=0)continue;
                // Keep the full body font; substitute only the three display fonts in the build copy.
                for(int i=1;i<game.fonts.Length;i++){
                    var filename=System.IO.Path.GetFileName(AssetDatabase.GetAssetPath(game.fonts[i]));
                    var subset=AssetDatabase.LoadAssetAtPath<Font>("Assets/KaoDeBabanuki/Fonts/Release/"+filename);
                    if(!subset)throw new BuildFailedException("Missing release font: "+filename);
                    game.fonts[i]=subset;
                }
            }
        }
    }
}
