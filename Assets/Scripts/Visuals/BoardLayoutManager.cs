using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using The_Detective.Model;

namespace The_Detective.Visuals
{
    public class BoardLayoutManager : MonoBehaviour
    {
        [Header("Setări Tablă")]
        public Transform boardSurface;

        public void LayoutBoard(LogicGraph graph)
        {
            if (boardSurface == null) boardSurface = GameObject.Find("DetectiveBoard")?.transform ?? this.transform;
            
            Transform container = GameObject.Find("NodesContainer")?.transform;
            if (container == null)
            {
                container = new GameObject("NodesContainer").transform;
                container.position = boardSurface.position;
            }
            else
            {
                foreach (Transform child in container) { Destroy(child.gameObject); }
            }
            
            var allNodes = graph.GetAllNodes().ToList();
            var suspects = allNodes.Where(n => n.Type == NodeType.Person).ToList();
            var locationsAndItems = allNodes.Where(n => n.Type == NodeType.Location || n.Type == NodeType.Item).ToList();
            var documents = allNodes.Where(n => n.Type == NodeType.Document).ToList();

            int interactableLayer = LayerMask.NameToLayer("Interactable");
            if (interactableLayer == -1) interactableLayer = 0;
            
            LayoutRow(suspects, -1.8f, 1.5f, container, interactableLayer);
          
            LayoutRow(locationsAndItems, -0.2f, 1.35f, container, interactableLayer);
            
            if (documents.Count > 6)
            {
                int half = documents.Count / 2;
                LayoutRow(documents.Take(half).ToList(), 1.2f, 1.4f, container, interactableLayer);
                LayoutRow(documents.Skip(half).ToList(), 2.5f, 1.4f, container, interactableLayer);
            }
            else
            {
                LayoutRow(documents, 1.8f, 1.4f, container, interactableLayer);
            }
        }
        
        private void LayoutRow(List<BaseNode> nodes, float localZ, float spacingX, Transform container, int layer)
        {
            if (nodes.Count == 0) return;
            
            float totalWidth = (nodes.Count - 1) * spacingX;
            float startX = -totalWidth / 2f;

            for (int i = 0; i < nodes.Count; i++)
            {
                BaseNode node = nodes[i];
                GameObject spawnedNode = ProceduralAssetFactory.CreateVisualNode(node);
          
                float randomX = Random.Range(-0.08f, 0.08f);
                float randomZ = Random.Range(-0.08f, 0.08f);
                float randomRotY = Random.Range(-12f, 12f);

                float xPos = startX + (i * spacingX) + randomX;
                float zPos = localZ + randomZ;

                spawnedNode.transform.SetParent(container);
                spawnedNode.transform.position = boardSurface.position + new Vector3(xPos, 0.12f, zPos);
                spawnedNode.transform.rotation = Quaternion.Euler(0, randomRotY, 0);
                spawnedNode.name = $"VisualNode_{node.Name}";

                SetLayerRecursively(spawnedNode, layer);

                PinInteractable pin = spawnedNode.GetComponent<PinInteractable>() ?? spawnedNode.AddComponent<PinInteractable>();
                pin.NodeId = node.Id;
                pin.highlightMaterial = CreateHighlightMaterial();
            }
        }

        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            if (obj == null) return;
            obj.layer = newLayer;
            foreach (Transform child in obj.transform) SetLayerRecursively(child.gameObject, newLayer);
        }

        private Material CreateHighlightMaterial()
        {
            Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.color = new Color(1f, 0.9f, 0f, 0.5f); 
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.yellow * 0.5f);
            return m;
        }
    }
}