using UnityEditor;
using UnityEditor.Build.Reporting;
namespace KaoDeBabanuki.Editor
{
    public static class TrailerBuild
    {
        public static void Build()
        {
            var report=BuildPipeline.BuildPlayer(new[]{"Assets/KaoDeBabanuki/Scenes/Main.unity"},"Builds/Trailer/Trailer.app",BuildTarget.StandaloneOSX,BuildOptions.Development);
            if(report.summary.result!=BuildResult.Succeeded)EditorApplication.Exit(1);
        }
    }
}
