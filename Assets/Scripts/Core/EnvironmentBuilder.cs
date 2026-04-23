using UnityEngine;
using Unity.Cinemachine; 

namespace The_Detective.Core
{
    public class EnvironmentBuilder : MonoBehaviour
    {
        public Material tableMaterial;
        public Material mindPalaceMaterial;

        public Material NeutralStringMat { get; private set; }
        public Material ConfirmedStringMat { get; private set; }
        public GameObject BoardCameraObj { get; private set; }
        public GameObject MindPalaceCameraObj { get; private set; }

        public void BuildEnvironment()
        {
            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "DetectiveBoard";
            board.layer = 2;
            board.transform.position = Vector3.zero;
            board.transform.localScale = new Vector3(10f, 0.2f, 6f); 
            
            Material baseMat = board.GetComponent<Renderer>().sharedMaterial;
            
            Material darkBoardMat = new Material(baseMat) { color = new Color(0.1f, 0.1f, 0.12f) };
            board.GetComponent<Renderer>().material = darkBoardMat;

            GenerateRuntimeMaterials(baseMat);
            GenerateLighting();
            SetupCinemachineCameras();
        }

        private void SetupCinemachineCameras()
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.backgroundColor = new Color(0.01f, 0.01f, 0.01f); 
                if (mainCam.GetComponent<CinemachineBrain>() == null) mainCam.gameObject.AddComponent<CinemachineBrain>();
            }

            BoardCameraObj = new GameObject("VCam_Board");
            CinemachineCamera vcamBoard = BoardCameraObj.AddComponent<CinemachineCamera>();
            BoardCameraObj.transform.position = new Vector3(0f, 7f, -4.5f);
            BoardCameraObj.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
            vcamBoard.Priority = 10; 

            MindPalaceCameraObj = new GameObject("VCam_MindPalace");
            CinemachineCamera vcamMp = MindPalaceCameraObj.AddComponent<CinemachineCamera>();

            MindPalaceCameraObj.transform.position = new Vector3(0f, 4f, -2.5f); 
            MindPalaceCameraObj.transform.rotation = Quaternion.Euler(45f, 0f, 25f);
            vcamMp.Priority = 5;

            BoardCameraObj.SetActive(true);
            MindPalaceCameraObj.SetActive(false);
        }

        private void GenerateRuntimeMaterials(Material safeBaseMaterial)
        {
            NeutralStringMat = CreateMaterial(safeBaseMaterial, new Color(0.8f, 0.8f, 0.9f), false);
            ConfirmedStringMat = CreateMaterial(safeBaseMaterial, Color.green, true);
        }

        private Material CreateMaterial(Material safeBaseMaterial, Color baseColor, bool isNeon)
        {
            Material mat = new Material(safeBaseMaterial) { color = baseColor };
            if (isNeon)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", baseColor * 3.0f); 
            }
            return mat;
        }

        private void GenerateLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.05f);
            
            GameObject deskLightObj = new GameObject("DeskSpotlight");
            Light deskLight = deskLightObj.AddComponent<Light>();
            deskLight.type = LightType.Spot;
            deskLight.color = new Color(1f, 0.9f, 0.8f);
            deskLight.intensity = 15f; 
            deskLight.range = 20f;
            deskLight.spotAngle = 75f;
            deskLight.innerSpotAngle = 40f;
            deskLightObj.transform.position = new Vector3(0, 6f, 0);
            deskLightObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject mindPalaceLightObj = new GameObject("MindPalaceSpotlight");
            Light mpLight = mindPalaceLightObj.AddComponent<Light>();
            mpLight.type = LightType.Spot;
            mpLight.color = new Color(1f, 0f, 0.3f); // Roșu Cyberpunk
            mpLight.intensity = 0f;
            mpLight.range = 30f;
            mpLight.spotAngle = 100f;
            mindPalaceLightObj.transform.position = new Vector3(0, 5f, 0); 
            mindPalaceLightObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f); 
        }
    }
}