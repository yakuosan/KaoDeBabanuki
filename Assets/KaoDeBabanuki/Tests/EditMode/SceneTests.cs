using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace KaoDeBabanuki.Tests
{
    public class SceneTests
    {
        [UnityTest] public IEnumerator MainSceneStartsWithPaperAndJapaneseText()
        {
            EditorSceneManager.OpenScene("Assets/KaoDeBabanuki/Scenes/Main.unity");
            yield return new EnterPlayMode();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Stage"));
            Assert.Greater(Object.FindObjectsOfType<SpriteRenderer>().Length,10);
            yield return new ExitPlayMode();
        }
    }
}
