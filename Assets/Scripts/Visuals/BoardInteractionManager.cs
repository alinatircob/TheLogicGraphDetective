using System.Collections.Generic;
using UnityEngine;
using The_Detective.Events;
using UnityEngine.EventSystems;

namespace The_Detective.Visuals
{
    public class BoardInteractionManager : MonoBehaviour
    {
        [Header("Referințe Auto-Generabile")]
        public Camera mainCamera;
        public bool canInteract = true;
        
        [Header("Filtru Coliziuni")]
        public LayerMask interactableLayer;

        [Header("Materiale Ațe")]
        public Material neutralStringMaterial;
        public Material confirmedStringMaterial;
        
        private GameObject _pureStringPrefab;

        private PinInteractable _hoveredPin;
        private PinInteractable _selectedPinForString;
        private StringConnection _currentDrawingString;
        private Dictionary<string, StringConnection> _drawnStrings = new Dictionary<string, StringConnection>();

        private void Awake()
        {
            LineRenderer accidentalLine = GetComponent<LineRenderer>();
            if (accidentalLine != null) Destroy(accidentalLine);
        }

        private void Start()
        {
            if (mainCamera == null) mainCamera = Camera.main;

            if (interactableLayer.value == 0)
            {
                int layerId = LayerMask.NameToLayer("Interactable");
                if (layerId != -1) interactableLayer = 1 << layerId; 
                else interactableLayer = ~0; 
            }
            
            _pureStringPrefab = new GameObject("PerfectStringTemplate");
            LineRenderer lr = _pureStringPrefab.AddComponent<LineRenderer>();
            lr.startWidth = 0.03f;
            lr.endWidth = 0.03f;
            lr.numCapVertices = 5;
            lr.numCornerVertices = 5;
            lr.positionCount = 0; 
            
            _pureStringPrefab.AddComponent<StringConnection>();
            _pureStringPrefab.SetActive(false); 
        }

        private void Update()
        {
            if (!canInteract || mainCamera == null) return;
            HandleMouseHover();
            HandleMouseInput();
        }

        private void HandleMouseHover()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                if (_hoveredPin != null) { _hoveredPin.SetHighlight(false); _hoveredPin = null; }
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, interactableLayer))
            {
                PinInteractable pin = hit.collider.GetComponentInParent<PinInteractable>();
                if (pin != _hoveredPin)
                {
                    if (_hoveredPin != null) _hoveredPin.SetHighlight(false);
                    _hoveredPin = pin;
                    if (_hoveredPin != null) _hoveredPin.SetHighlight(true);
                }
            }
            else
            {
                if (_hoveredPin != null) { _hoveredPin.SetHighlight(false); _hoveredPin = null; }
            }
        }

        private void HandleMouseInput()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            if (Input.GetMouseButtonDown(0))
            {
                if (_hoveredPin != null) StartDrawingString(_hoveredPin);
            }

            if (Input.GetMouseButton(0) && _currentDrawingString != null)
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    if (hit.collider.gameObject != _selectedPinForString.gameObject)
                    {
                        _currentDrawingString.DynamicEndPoint = hit.point;
                    }
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (_currentDrawingString != null)
                {
                    if (_hoveredPin != null && _hoveredPin != _selectedPinForString)
                    {
                        CompleteStringConnection(_hoveredPin);
                    }
                    else
                    {
                        Destroy(_currentDrawingString.gameObject);
                        _currentDrawingString = null;
                        _selectedPinForString = null;
                    }
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                if (_hoveredPin != null) GameEventManager.TriggerPinRightClicked(_hoveredPin.NodeId);
            }
            
            if (Input.GetKeyDown(KeyCode.X))
            {
                if (_hoveredPin != null) DeleteConnectionsForPin(_hoveredPin);
            }
        }

        private void StartDrawingString(PinInteractable startPin)
        {
            _selectedPinForString = startPin;
    
            GameObject newString = new GameObject("ActiveString");
            LineRenderer lr = newString.AddComponent<LineRenderer>();
    
            lr.startWidth = 0.02f;
            lr.endWidth = 0.02f;
            lr.positionCount = 0; 
    
            lr.material = (neutralStringMaterial != null) ? neutralStringMaterial : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            lr.numCapVertices = 5;
            lr.numCornerVertices = 5;

            _currentDrawingString = newString.AddComponent<StringConnection>();
            _currentDrawingString.StartPin = startPin.transform;
            _currentDrawingString.DynamicEndPoint = startPin.transform.position;
            if (neutralStringMaterial != null)
                _currentDrawingString.GetComponent<LineRenderer>().material = neutralStringMaterial;
        }

        private void CompleteStringConnection(PinInteractable targetPin)
        {
            _currentDrawingString.EndPin = targetPin.transform;
            _currentDrawingString.AnchorConnection();

            string sourceId = _selectedPinForString.NodeId;
            string targetId = targetPin.NodeId;
            string visualEdgeId = $"{sourceId}_{targetId}";

            if (!_drawnStrings.ContainsKey(visualEdgeId)) _drawnStrings.Add(visualEdgeId, _currentDrawingString);

            if (neutralStringMaterial != null) _currentDrawingString.GetComponent<LineRenderer>().material = neutralStringMaterial;

            GameEventManager.TriggerUIStringConnection(sourceId, targetId);
            _currentDrawingString = null;
            _selectedPinForString = null;
        }

        public void ConfirmStringVisually(string sourceId, string targetId)
        {
            string vEdge1 = $"{sourceId}_{targetId}";
            string vEdge2 = $"{targetId}_{sourceId}";
            if (_drawnStrings.TryGetValue(vEdge1, out StringConnection str) || _drawnStrings.TryGetValue(vEdge2, out str))
            {
                if (confirmedStringMaterial != null) str.GetComponent<LineRenderer>().material = confirmedStringMaterial;
            }
        }

        public void BreakStringVisually(string sourceId, string targetId)
        {
            string vEdge1 = $"{sourceId}_{targetId}";
            string vEdge2 = $"{targetId}_{sourceId}";
            if (_drawnStrings.TryGetValue(vEdge1, out StringConnection str) || _drawnStrings.TryGetValue(vEdge2, out str))
            {
                Destroy(str.gameObject);
                _drawnStrings.Remove(vEdge1);
                _drawnStrings.Remove(vEdge2);
            }
        }
        
        private void DeleteConnectionsForPin(PinInteractable pin)
        {
            string pinId = pin.NodeId;
            List<string> keysToRemove = new List<string>();
            foreach (var key in _drawnStrings.Keys)
            {
                if (key.Contains(pinId)) keysToRemove.Add(key);
            }
            foreach (var key in keysToRemove)
            {
                if (_drawnStrings.TryGetValue(key, out StringConnection conn))
                {
                    Destroy(conn.gameObject);
                    _drawnStrings.Remove(key);
                }
            }
            GameEventManager.TriggerConnectionDelete(pinId);
        }
    }
}