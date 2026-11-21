using System.IO;
using KaoDeBabanuki.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace KaoDeBabanuki.Editor
{
    sealed class CreditsBuildProcessor : IPreprocessBuildWithReport,IPostprocessBuildWithReport
    {
        const string Generated="Assets/KaoDeBabanuki/Resources/Data/BuildCredits.txt";
        public int callbackOrder=>0;
        public void OnPreprocessBuild(BuildReport report)
        {
            File.WriteAllText(Generated,GameRoot.ReadCredits());
            AssetDatabase.ImportAsset(Generated,ImportAssetOptions.ForceSynchronousImport);
        }
        public void OnPostprocessBuild(BuildReport report)=>AssetDatabase.DeleteAsset(Generated);
    }
}
