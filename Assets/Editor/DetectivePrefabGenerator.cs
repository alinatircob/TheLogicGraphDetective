using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.Rendering; 
using System.IO; 
using The_Detective.Visuals;

public class DetectivePrefabGenerator : EditorWindow
{
    [MenuItem("Detective/2. Generate Aesthetic Prefabs")]
    public static void GeneratePrefabs()
    {
        if (!Directory.Exists("Assets/Resources"))
        {
            Directory.CreateDirectory("Assets/Resources");
        }

        Material baseMat = null;
        if (GraphicsSettings.defaultRenderPipeline != null)
        {
            baseMat = GraphicsSettings.defaultRenderPipeline.defaultMaterial;
        }
        
        if (baseMat == null)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseMat = temp.GetComponent<Renderer>().sharedMaterial;
            DestroyImmediate(temp);
        }

        Material frameMat = CreateSavedMaterial("Mat_PhotoFrame", baseMat, Color.white);
        Material photoMat = CreateSavedMaterial("Mat_PhotoInner", baseMat, new Color(0.1f, 0.1f, 0.15f));
        Material paperMat = CreateSavedMaterial("Mat_Document", baseMat, new Color(0.96f, 0.93f, 0.85f));
        Material itemMat  = CreateSavedMaterial("Mat_Item", baseMat, Color.gray);
        Material locMat   = CreateSavedMaterial("Mat_Location", baseMat, new Color(0.7f, 0.2f, 0.2f));
        
        CreatePolaroid("SuspectPhoto", frameMat, photoMat);
        CreateDocument("Document", paperMat);
        Create3DProp("Item", PrimitiveType.Cube, itemMat);
        Create3DProp("Location", PrimitiveType.Cylinder, locMat);
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Estetică] Succes absolut! Consola este curată, iar materialele sunt setate.");
    }

    private static Material CreateSavedMaterial(string name, Material baseMat, Color color)
    {
        string path = $"Assets/Resources/{name}.mat";
        
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) 
        {
            existing.color = color;
            return existing;
        }

        Material newMat = new Material(baseMat);
        newMat.color = color;
        AssetDatabase.CreateAsset(newMat, path);
        return newMat;
    }

    private static void CreatePolaroid(string name, Material frameMat, Material photoMat)
    {
        GameObject root = new GameObject(name);
        
        GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frame.transform.SetParent(root.transform);
        frame.transform.localPosition = Vector3.zero;
        frame.transform.localScale = new Vector3(0.5f, 0.04f, 0.6f);
        frame.GetComponent<Renderer>().sharedMaterial = frameMat;

        GameObject photo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        photo.transform.SetParent(root.transform);
        photo.transform.localPosition = new Vector3(0, 0.021f, 0.05f);
        photo.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
        photo.transform.localRotation = Quaternion.Euler(90, 0, 0);
        photo.GetComponent<Renderer>().sharedMaterial = photoMat;

        //AddTextToPrefab(root, new Vector3(0, 0.021f, -0.22f), 1.2f, true);
        SaveAndClean(root, name);
    }

    private static void CreateDocument(string name, Material paperMat)
    {
        GameObject root = new GameObject(name);
        
        GameObject paper = GameObject.CreatePrimitive(PrimitiveType.Cube);
        paper.transform.SetParent(root.transform);
        paper.transform.localPosition = Vector3.zero;
        paper.transform.localScale = new Vector3(0.6f, 0.02f, 0.8f);
        paper.GetComponent<Renderer>().sharedMaterial = paperMat;

        //AddTextToPrefab(root, new Vector3(0, 0.015f, 0), 0.8f, false);
        SaveAndClean(root, name);
    }

    private static void Create3DProp(string name, PrimitiveType type, Material propMat)
    {
        GameObject root = new GameObject(name);
        
        GameObject prop = GameObject.CreatePrimitive(type);
        prop.transform.SetParent(root.transform);
        prop.transform.localPosition = Vector3.zero;
        prop.transform.localScale = new Vector3(0.3f, 0.1f, 0.3f);
        prop.GetComponent<Renderer>().sharedMaterial = propMat;

        //AddTextToPrefab(root, new Vector3(0, 0.06f, 0), 1.2f, true);
        SaveAndClean(root, name);
    }

    private static void AddTextToPrefab(GameObject root, Vector3 localPos, float fontSize, bool centerText)
    {
        GameObject textObj = new GameObject("Label_TMP");
        textObj.transform.SetParent(root.transform);
        textObj.transform.localPosition = localPos;
        textObj.transform.localRotation = Quaternion.Euler(90, 0, 0);

        TextMeshPro tmpro = textObj.AddComponent<TextMeshPro>();
        tmpro.text = "Loading...";
        tmpro.fontSize = fontSize;
        tmpro.color = new Color(0.1f, 0.1f, 0.1f, 1f);
  
        tmpro.alignment = centerText ? TextAlignmentOptions.Center : TextAlignmentOptions.TopLeft;
        tmpro.textWrappingMode = TextWrappingModes.Normal; 
        
        tmpro.rectTransform.sizeDelta = centerText ? new Vector2(0.45f, 0.2f) : new Vector2(0.55f, 0.75f);
    }

    private static void SaveAndClean(GameObject root, string name)
    {
        root.AddComponent<PinInteractable>(); 
        string path = $"Assets/Resources/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path); 
        DestroyImmediate(root);
    }
}