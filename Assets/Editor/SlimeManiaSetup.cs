using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SlimeManiaSetup
{
    [MenuItem("Slime Mania/Criar cena do jogo")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject game = new GameObject("SlimeGame");
        game.AddComponent<SlimeGame>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/SlimeMania.unity");
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene("Assets/Scenes/SlimeMania.unity", true)
        };
        EditorUtility.DisplayDialog("Slime Mania", "Cena criada! Aperte Play para testar.", "OK");
    }
}