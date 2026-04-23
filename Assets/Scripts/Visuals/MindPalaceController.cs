using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using The_Detective.Events;
using The_Detective.Model;
using The_Detective.Core.States;

namespace The_Detective.Visuals
{
    public class MindPalaceController : MonoBehaviour
    {
        [Header("Referințe Auto-Completate")]
        public GameObject boardCamera;
        public GameObject mindPalaceCamera;
        
        [Header("Setări Estetice")]
        public Material hologramMaterial;
        public float levitationHeight = 1.5f; 
        public float rotationSpeed = 50f;     
        public float maxDilationScale = 1.8f; 

        private MasterBootstrapper _master;
        private Light _spotlight;
        private Light _ambientLight;

        public void Initialize(MasterBootstrapper master)
        {
            _master = master;
            _spotlight = GameObject.Find("MindPalaceSpotlight")?.GetComponent<Light>();
            _ambientLight = GameObject.Find("MainDirectionalLight")?.GetComponent<Light>();

            if (hologramMaterial != null) hologramMaterial.SetFloat("_GlitchIntensity", 0f);

            GameEventManager.OnContradictionFound += TriggerMindPalaceSequence;
        }

        private void TriggerMindPalaceSequence(LogicEdge faultyEdge, string reason)
        {
            StartCoroutine(MindPalaceRoutine());
        }

        private IEnumerator MindPalaceRoutine()
        {
            if (_master != null) _master.StateManager.ChangeState(new MindPalaceState());

            if (_ambientLight != null) StartCoroutine(FadeLight(_ambientLight, 0f, 0.5f));
            if (_spotlight != null) 
            {
                _spotlight.enabled = true;
                StartCoroutine(FadeLight(_spotlight, 15f, 1.0f));
            }

            boardCamera.SetActive(false);
            mindPalaceCamera.SetActive(true);

            PinInteractable[] pins = FindObjectsByType<PinInteractable>(FindObjectsInactive.Exclude);
            Dictionary<Transform, Vector3> startPositions = new Dictionary<Transform, Vector3>();
            Dictionary<Transform, Quaternion> startRotations = new Dictionary<Transform, Quaternion>();
            
            foreach(var p in pins) 
            {
                startPositions[p.transform] = p.transform.position;
                startRotations[p.transform] = p.transform.rotation;
            }
            
            float elapsed = 0;
            float tensionDuration = 2.0f;

            while (elapsed < tensionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / tensionDuration;
                float tensionCurve = Mathf.Pow(t, 3); 

                if (hologramMaterial != null)
                    hologramMaterial.SetFloat("_GlitchIntensity", tensionCurve * 0.8f);

                foreach (var p in pins)
                {
                    p.transform.position = startPositions[p.transform] + Vector3.up * (t * levitationHeight);
                    p.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime * (1 + tensionCurve * 5));
                    
                    Transform visualChild = p.transform.GetChild(0);
                    if (visualChild != null)
                    {
                        visualChild.localScale = Vector3.Lerp(visualChild.localScale, visualChild.localScale * 1.02f, tensionCurve * Time.deltaTime);
                    }
                }
                
                yield return null;
            }
            
            foreach (var p in pins)
            {
                Renderer r = p.GetComponentInChildren<Renderer>();
                if (r != null) r.enabled = false;
                
                Canvas c = p.GetComponentInChildren<Canvas>();
                if (c != null) c.enabled = false;

                CreateProceduralShatterEffect(p.transform.position, p.defaultMaterial != null ? p.defaultMaterial.color : Color.white);
            }

            if (hologramMaterial != null) hologramMaterial.SetFloat("_GlitchIntensity", 1f);
            yield return new WaitForSeconds(0.1f);
            yield return new WaitForSeconds(1.5f);
            
            foreach(var p in pins) 
            {
                p.transform.position = startPositions[p.transform];
                p.transform.rotation = startRotations[p.transform];
                
                Renderer r = p.GetComponentInChildren<Renderer>();
                if (r != null) r.enabled = true;

                Canvas c = p.GetComponentInChildren<Canvas>();
                if (c != null) c.enabled = true;
            }

            if (_ambientLight != null) StartCoroutine(FadeLight(_ambientLight, 1.2f, 0.5f));
            if (_spotlight != null) StartCoroutine(FadeLight(_spotlight, 0f, 0.5f));
            if (hologramMaterial != null) hologramMaterial.SetFloat("_GlitchIntensity", 0f);

            mindPalaceCamera.SetActive(false);
            boardCamera.SetActive(true);
            
            if (_master != null) _master.StateManager.ChangeState(new InvestigationState());
        }

        private void CreateProceduralShatterEffect(Vector3 position, Color objectColor)
        {
            GameObject particleObj = new GameObject("ProceduralShatter");
            particleObj.transform.position = position;

            ParticleSystem ps = particleObj.AddComponent<ParticleSystem>();
            ParticleSystemRenderer psRenderer = particleObj.GetComponent<ParticleSystemRenderer>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            psRenderer.renderMode = ParticleSystemRenderMode.Mesh;
            psRenderer.mesh = tempCube.GetComponent<MeshFilter>().sharedMesh;
            Destroy(tempCube); 

            psRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));

            var main = ps.main;
            main.duration = 1.0f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.0f, 2.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 10f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.06f); 
            main.startColor = objectColor;
            main.gravityModifier = 1.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.x = new ParticleSystem.MinMaxCurve(-360f, 360f);
            rot.y = new ParticleSystem.MinMaxCurve(-360f, 360f);
            rot.z = new ParticleSystem.MinMaxCurve(-360f, 360f);

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.0f, 80) }); 

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;

            ps.Play();
            Destroy(particleObj, 2.5f);
        }

        private IEnumerator FadeLight(Light light, float targetIntensity, float duration)
        {
            float startIntensity = light.intensity;
            float time = 0;
            while (time < duration)
            {
                time += Time.deltaTime;
                light.intensity = Mathf.Lerp(startIntensity, targetIntensity, time / duration);
                yield return null;
            }
            light.intensity = targetIntensity;
        }

        private void OnDestroy()
        {
            GameEventManager.OnContradictionFound -= TriggerMindPalaceSequence;
            if (hologramMaterial != null) hologramMaterial.SetFloat("_GlitchIntensity", 0f);
        }
    }
}