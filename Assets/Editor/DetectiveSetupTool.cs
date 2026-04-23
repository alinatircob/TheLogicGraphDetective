using UnityEngine;
using UnityEditor;
using The_Detective.Visuals;

public class DetectiveSetupTool : EditorWindow
{
    [MenuItem("Detective/Auto-Setup Scene")]
    public static void SetupProject()
    {
        GameObject gaObj = GameObject.Find("GameAssets");
        if (gaObj == null)
        {
            gaObj = new GameObject("GameAssets");
            gaObj.AddComponent<GameAssets>();
            Debug.Log("[Setup] Obiectul GameAssets a fost creat.");
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        Debug.Log("[Setup] Gata! Acum poți rula jocul. Codul va gestiona restul.");
    }
}