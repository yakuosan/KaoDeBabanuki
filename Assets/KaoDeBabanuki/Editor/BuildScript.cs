using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Fx;

namespace KaoDeBabanuki.Editor
{
    public static class BuildScript
    {
        public const string Main="Assets/KaoDeBabanuki/Scenes/Main.unity";
        public static void Setup()
        {
            AssetDatabase.ImportPackage("Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage",false);
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var camera=new GameObject("Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            camera.tag="MainCamera"; camera.transform.position=Vector3.back*10;
            camera.orthographic=true;camera.orthographicSize=5.4f;
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color32(181,134,79,255);
            var root=new GameObject("Game").AddComponent<GameRoot>();
            root.canvas=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            root.canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=root.canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            string[] names={"ZenKakuGothicNew-Bold","ZenKakuGothicNew-Black","DelaGothicOne-Regular","ShipporiMinchoB1-ExtraBold"};
            root.fonts=System.Array.ConvertAll(names,n=>AssetDatabase.LoadAssetAtPath<Font>("Assets/KaoDeBabanuki/Fonts/"+n+".ttf"));
            EditorSceneManager.SaveScene(scene,Main);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Main,true)};
            PlayerSettings.productName="カオでババぬき";
            PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            AssetDatabase.SaveAssets();
        }
        [MenuItem("KaoDeBabanuki/Paper samples")]
        static void Samples()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Sample camera").AddComponent<Camera>();
            camera.orthographic=true;camera.orthographicSize=5.4f;
            camera.transform.position=Vector3.back*10;camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color32(181,134,79,255);
            for(int i=0;i<7;i++){
                var l=(Layer)i;var s=PaperSpriteFactory.Make(Shape.Ellipse,new Color32(210,70,47,255),l);
                var o=new GameObject(l.ToString()).AddComponent<SpriteRenderer>();o.sprite=s;o.transform.position=Vector3.right*(i-3)*2.6f;
                var sh=new GameObject("Shadow").AddComponent<SpriteRenderer>();sh.sprite=PaperShadow.Get(s,l);sh.sortingOrder=-1;sh.transform.position=o.transform.position+(Vector3)PaperShadow.Offset(l)/100;
            }
        }
        [MenuItem("KaoDeBabanuki/Build macOS")] public static void BuildMacOS()=>Build(BuildTarget.StandaloneOSX,"Builds/macOS/KaoDeBabanuki.app");
        [MenuItem("KaoDeBabanuki/Build WebGL")] public static void BuildWebGL()
        {
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback=false;
            Build(BuildTarget.WebGL,"Builds/WebGL");
        }
        public static void BuildWindows()=>Build(BuildTarget.StandaloneWindows64,"Builds/Windows/KaoDeBabanuki.exe");
        static void Build(BuildTarget target,string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new[]{Main},path,target,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded) throw new UnityEditor.Build.BuildFailedException("Build failed: "+path);
        }
    }
}
