using UnityEngine;
using TMPro;
using The_Detective.Model;
using The_Detective.ProceduralText;

namespace The_Detective.Visuals
{
    public class PinInteractable : MonoBehaviour
    {
        public string NodeId; 
        public Material defaultMaterial;
        public Material highlightMaterial;
        
        [Header("Referințe Interne (se fac automat)")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI bodyText;
        private Renderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<MeshRenderer>();
            if (defaultMaterial == null && _renderer != null)
            {
                defaultMaterial = _renderer.sharedMaterial;
            }
            
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0) titleText = texts[0];
            if (texts.Length > 1) bodyText = texts[1];
        }
        
        public void SetupVisualData(BaseNode node)
        {
            NodeId = node.Id;

            if (titleText != null)
                titleText.text = node.Name.ToUpper();

            if (bodyText != null)
            {
                if (node is DocumentNode doc)
                {
                    bodyText.text = doc.DocumentContent;
                }
                else if (node is PersonNode person)
                {
                    bodyText.text = $"Vârstă: {person.Age}";
                }
                else
                {
                    bodyText.text = ""; 
                }
            }
        }

        public void SetHighlight(bool isHighlighted)
        {
            if (_renderer != null && highlightMaterial != null && defaultMaterial != null)
            {
                _renderer.material = isHighlighted ? highlightMaterial : defaultMaterial;
            }
        }
    }
}