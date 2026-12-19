#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CreateArenaDemoScene
{
    [MenuItem("UFC AI Arena/Create Demo Scene")]
    public static void Create()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 56f;
        cameraObject.transform.position = new Vector3(0,6,-8);
        cameraObject.transform.rotation = Quaternion.Euler(30,0,0);
        cameraObject.AddComponent<AudioListener>();

        GameObject lightObject = new GameObject("Scene Light");
        lightObject.transform.rotation = Quaternion.Euler(50,-30,0);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;

        GameObject app = new GameObject("UFC AI Arena App");
        app.AddComponent<ArenaGameApp>();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets","Scenes");
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/ArenaDemo.unity");
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/ArenaDemo.unity",true)
        };
        Debug.Log("UFC AI Arena demo scene created at Assets/Scenes/ArenaDemo.unity");
    }
}
#endif
