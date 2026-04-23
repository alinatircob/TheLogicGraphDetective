using UnityEngine;

namespace The_Detective.Visuals
{
    public class GameAssets : MonoBehaviour
    {
        private static GameAssets _instance;
        public static GameAssets Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<GameAssets>(); 
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("GameAssets (Auto)");
                        _instance = go.AddComponent<GameAssets>();
                    }
                }
                return _instance;
            }
        }
        
        public GameObject suspectPhotoPrefab;
        public GameObject documentPrefab;
        public GameObject itemPrefab;
        public GameObject locationPrefab;

        private void Awake()
        {
            _instance = this;
            
            if (suspectPhotoPrefab == null) suspectPhotoPrefab = Resources.Load<GameObject>("SuspectPhoto");
            if (documentPrefab == null) documentPrefab = Resources.Load<GameObject>("Document");
            if (itemPrefab == null) itemPrefab = Resources.Load<GameObject>("Item");
            if (locationPrefab == null) locationPrefab = Resources.Load<GameObject>("Location");
            
        }
    }
}