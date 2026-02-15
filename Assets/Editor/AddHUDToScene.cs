using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

public class AddHUDToScene
{
    [MenuItem("DriftKing/Add HUD To Scene")]
    public static void AddHUD()
    {
        GameObject player = GameObject.Find("PlayerCar");
        if (player == null)
        {
            Debug.LogError("PlayerCar not found in scene. Select or name your player object 'PlayerCar'.");
            return;
        }

        // Create Canvas
        GameObject canvasGO = new GameObject("UI_Canvas");
        canvasGO.layer = LayerMask.NameToLayer("UI");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Speed Text
        GameObject speedGO = new GameObject("SpeedText");
        speedGO.transform.SetParent(canvasGO.transform);
        var speedText = speedGO.AddComponent<Text>();
        speedText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        speedText.fontSize = 24;
        speedText.alignment = TextAnchor.UpperLeft;
        speedText.color = Color.white;
        var stRect = speedGO.GetComponent<RectTransform>();
        stRect.anchorMin = new Vector2(0f, 1f);
        stRect.anchorMax = new Vector2(0f, 1f);
        stRect.anchoredPosition = new Vector2(10f, -10f);
        stRect.sizeDelta = new Vector2(300f, 40f);

        // Drift Text
        GameObject driftGO = new GameObject("DriftText");
        driftGO.transform.SetParent(canvasGO.transform);
        var driftText = driftGO.AddComponent<Text>();
        driftText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        driftText.fontSize = 20;
        driftText.alignment = TextAnchor.UpperLeft;
        driftText.color = Color.yellow;
        var dtRect = driftGO.GetComponent<RectTransform>();
        dtRect.anchorMin = new Vector2(0f, 1f);
        dtRect.anchorMax = new Vector2(0f, 1f);
        dtRect.anchoredPosition = new Vector2(10f, -40f);
        dtRect.sizeDelta = new Vector2(300f, 30f);

        // Attach HUD behaviour
        var hud = canvasGO.AddComponent<SpeedAndDriftHUD>();
        var playerRb = player.GetComponent<Rigidbody>();
        var driftScript = player.GetComponent<DriftController>();
        hud.targetRigidbody = playerRb;
        hud.driftController = driftScript;
        hud.speedText = speedText;
        hud.driftText = driftText;

        // Mark scene dirty and save
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("HUD added to scene. Save scene to persist changes.");
    }
}
