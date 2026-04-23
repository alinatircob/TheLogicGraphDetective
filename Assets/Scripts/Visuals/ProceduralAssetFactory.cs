using UnityEngine;
using TMPro;
using The_Detective.Model;
using The_Detective.ProceduralText;

namespace The_Detective.Visuals
{
    public static class ProceduralAssetFactory
    {
        public static GameObject CreateVisualNode(BaseNode node)
        {
            switch (node.Type)
            {
                case NodeType.Person: 
                    return CreateSuspectPhoto(node.Name);
                
                case NodeType.Document: 
                    string category = (node is DocumentNode doc) ? doc.Category : "Document";
                    return CreateDocument(category);
                
                case NodeType.Item: 
                    return CreateEvidenceItem(node.Name);
                
                case NodeType.Location: 
                    return CreateLocationMarker(node.Name);
                
                default: 
                    return CreateGenericEvidence(node.Name);
            }
        }

        private static GameObject CreateSuspectPhoto(string name)
        {
            GameObject root = new GameObject("PhotoRoot");

            GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frame.transform.SetParent(root.transform);
            frame.transform.localPosition = Vector3.zero;
            frame.transform.localScale = new Vector3(0.5f, 0.02f, 0.6f);
            frame.GetComponent<Renderer>().material.color = Color.white;

            GameObject photo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            photo.transform.SetParent(root.transform);
            photo.transform.localPosition = new Vector3(0, 0.011f, 0.06f); 
            photo.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
            photo.transform.localRotation = Quaternion.Euler(90, 0, 0);
            photo.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);
            
            AddCrispText(root, name.ToUpper(), new Vector3(0, 0.015f, -0.5f), 1.4f, true, new Vector2(1.0f, 0.2f));
            return root;
        }

        private static GameObject CreateDocument(string typeName)
        {
            GameObject root = new GameObject("DocumentRoot");

            GameObject paper = GameObject.CreatePrimitive(PrimitiveType.Cube);
            paper.transform.SetParent(root.transform);
            paper.transform.localPosition = Vector3.zero;
            paper.transform.localScale = new Vector3(0.65f, 0.02f, 0.85f);
            paper.GetComponent<Renderer>().material.color = new Color(0.95f, 0.92f, 0.84f);
            
            string cleanType = typeName.Replace("_", " ").ToUpper();
            AddCrispText(root, cleanType, new Vector3(0, 0.015f, -0.6f), 1.6f, true, new Vector2(1.2f, 0.2f));
            return root;
        }

        private static GameObject CreateEvidenceItem(string name)
        {
            GameObject root = new GameObject("ItemRoot");
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.transform.SetParent(root.transform);
            item.transform.localScale = new Vector3(0.3f, 0.1f, 0.3f);
            item.GetComponent<Renderer>().material.color = Color.gray;

            AddCrispText(root, name.ToUpper(), new Vector3(0, 0.015f, -0.45f), 1.3f, true, new Vector2(1.0f, 0.2f));
            return root;
        }

        private static GameObject CreateLocationMarker(string name)
        {
            GameObject root = new GameObject("LocationRoot");
            GameObject loc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            loc.transform.SetParent(root.transform);
            loc.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
            loc.GetComponent<Renderer>().material.color = new Color(0.7f, 0.2f, 0.2f);

            AddCrispText(root, name.ToUpper(), new Vector3(0, 0.015f, -0.4f), 1.3f, true, new Vector2(1.2f, 0.2f));
            return root;
        }

        private static GameObject CreateGenericEvidence(string name)
        {
            return GameObject.CreatePrimitive(PrimitiveType.Sphere);
        }

        private static void AddCrispText(GameObject root, string textContent, Vector3 localPos, float fontSize, bool isCentered, Vector2 boxSize)
        {
            GameObject textObj = new GameObject("CrispText");
            textObj.transform.SetParent(root.transform);
            textObj.transform.localPosition = localPos;
            textObj.transform.localRotation = Quaternion.Euler(90, 0, 0);
            textObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            TextMeshPro tmpro = textObj.AddComponent<TextMeshPro>();
            tmpro.text = textContent;
            
            tmpro.color = Color.white; 
        
            tmpro.fontSize = fontSize * 10f; 
            //tmpro.fontStyle = FontStyles.Bold;
            
            tmpro.alignment = isCentered ? TextAlignmentOptions.Center : TextAlignmentOptions.TopLeft;
            tmpro.textWrappingMode = TextWrappingModes.Normal;
            tmpro.rectTransform.sizeDelta = boxSize * 10f;
            
            GameObject shadowObj = new GameObject("CrispText_Shadow");
            shadowObj.transform.SetParent(textObj.transform);
            shadowObj.transform.localPosition = new Vector3(0.2f, -0.2f, 0.05f); 
            shadowObj.transform.localRotation = Quaternion.identity;
            shadowObj.transform.localScale = Vector3.one;
        }
    }
}