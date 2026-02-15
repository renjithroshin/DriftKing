using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SceneBuilder
{
    [MenuItem("DriftKing/Build Sample Scene")]
    public static void BuildSampleScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5f, 1f, 5f);

        // Player car
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "PlayerCar";
        player.transform.position = new Vector3(0f, 1f, 0f);
        player.transform.localScale = new Vector3(1.5f, 0.5f, 3f);
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1500f;
        // ensure BoxCollider present (CreatePrimitive adds one already)
        if (player.GetComponent<BoxCollider>() == null) player.AddComponent<BoxCollider>();

        // Attach vehicle controller if available
        var vc = player.AddComponent(typeof(VehicleController_Tuned)) as Component;
        if (vc == null)
        {
            Debug.LogWarning("VehicleController_Tuned not found — please import scripts. Attach a controller manually if needed.");
        }

        // Drift controller
        player.AddComponent(typeof(DriftController));

        // Main Camera
        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        camGO.AddComponent<AudioListener>();
        var follow = camGO.AddComponent<CameraFollow>();
        follow.target = player.transform;

        // Simple AI car
        GameObject ai = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ai.name = "AI_Car";
        ai.transform.position = new Vector3(0f, 1f, -10f);
        ai.transform.localScale = player.transform.localScale;
        var aiRb = ai.AddComponent<Rigidbody>();
        aiRb.mass = 1500f;
        var simpleAI = ai.AddComponent<SimpleAI>();

        // Waypoints
        GameObject wpParent = new GameObject("Waypoints");
        Vector3[] wpPos = new Vector3[] {
            new Vector3(0f, 0f, 30f),
            new Vector3(30f, 0f, 30f),
            new Vector3(30f, 0f, -30f),
            new Vector3(0f, 0f, -30f),
            new Vector3(-30f, 0f, -30f),
            new Vector3(-30f, 0f, 30f)
        };

        List<Transform> wts = new List<Transform>();
        for (int i = 0; i < wpPos.Length; i++)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "WP_" + i;
            marker.transform.position = wpPos[i] + Vector3.up * 0.5f;
            marker.transform.localScale = Vector3.one * 1.5f;
            marker.transform.parent = wpParent.transform;
            var col = marker.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            wts.Add(marker.transform);
        }

        // Assign waypoints to AI
        var aiScript = ai.GetComponent<SimpleAI>();
        if (aiScript != null)
        {
            aiScript.waypoints = wts.ToArray();
        }

        // Select player in editor
        Selection.activeGameObject = player;

        // Ensure Scenes folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        // Save scene
        string scenePath = "Assets/Scenes/DriftKing_Sample.unity";
        bool ok = EditorSceneManager.SaveScene(scene, scenePath);
        if (ok)
        {
            Debug.Log("DriftKing sample scene created at: " + scenePath);
            AssetDatabase.Refresh();
        }
        else
        {
            Debug.LogError("Failed to save scene. Make sure Unity has write permission to the project folder.");
        }
    }
}
