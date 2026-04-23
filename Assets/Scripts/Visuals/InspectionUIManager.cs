using UnityEngine;
using TMPro;
using The_Detective.Events;

namespace The_Detective.Visuals
{
    public class InspectionUIManager : MonoBehaviour
    {
        [Header("Referințe Obiecte UI")]
        public GameObject inspectionPanel; 
        
        [Header("Referințe Text (TextMeshPro)")]
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI typeText;
        public TextMeshProUGUI contentText;

        private void Start()
        {
            GameEventManager.OnShowNodeUI += DisplayData;
            inspectionPanel.SetActive(false);
        }

        private void DisplayData(string title, string type, string content)
        {
            titleText.text = title;
            typeText.text = $"[ TIP INDICIU: {type.ToUpper()} ]";
            contentText.text = content;

            inspectionPanel.SetActive(true);
        }

        public void ClosePanel()
        {
            inspectionPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            GameEventManager.OnShowNodeUI -= DisplayData;
        }
    }
}