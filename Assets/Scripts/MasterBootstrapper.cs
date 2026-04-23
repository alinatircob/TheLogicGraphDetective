using UnityEngine;
using The_Detective.Core;
using The_Detective.Core.States;
using The_Detective.Visuals;
using The_Detective.ProceduralGeneration;
using The_Detective.Events;
using The_Detective.Model;
using The_Detective.Logic;
using The_Detective.ProceduralText;

namespace The_Detective
{
    [RequireComponent(typeof(EnvironmentBuilder))]
    [RequireComponent(typeof(BoardLayoutManager))]
    [RequireComponent(typeof(MindPalaceController))]
    public class MasterBootstrapper : MonoBehaviour
    {
        public GameStateManager StateManager { get; private set; }
        private CaseManager _currentCase;

        [Header("Referințe Auto-Completate")]
        public BoardInteractionManager interactionManager;
        public BoardLayoutManager layoutManager;
        public EnvironmentBuilder envBuilder;
        public MindPalaceController mpController;

        private bool _isGameOver;
        private string _endGameMessage;
        
        private bool _showInspector;
        private string _inspectorTitle;
        private string _inspectorType;
        private string _inspectorContent;

        private void Awake()
        {
            LineRenderer[] strayLines = FindObjectsByType<LineRenderer>(FindObjectsInactive.Include);
            foreach (var lr in strayLines)
            {
                Destroy(lr.gameObject); 
            }

            StateManager = new GameStateManager();
            envBuilder = GetComponent<EnvironmentBuilder>();
            layoutManager = GetComponent<BoardLayoutManager>();
            mpController = GetComponent<MindPalaceController>();
    
            interactionManager = GetComponent<BoardInteractionManager>();
            if (interactionManager == null) 
                interactionManager = gameObject.AddComponent<BoardInteractionManager>();
        }

        private void Start()
        {
            LineRenderer[] allLines = FindObjectsByType<LineRenderer>(FindObjectsInactive.Include);
            foreach (var lr in allLines)
            {
                lr.positionCount = 0;
                lr.startWidth = 0;
                lr.endWidth = 0;
                lr.enabled = false;
                if (lr.gameObject.name != "PerfectStringTemplate") Destroy(lr.gameObject);
            }
            
            ApplyVisualTheme();
            envBuilder.BuildEnvironment();

            interactionManager.neutralStringMaterial = envBuilder.NeutralStringMat;
            interactionManager.confirmedStringMaterial = envBuilder.ConfirmedStringMat;
            
            mpController.Initialize(this);
            mpController.boardCamera = envBuilder.BoardCameraObj;
            mpController.mindPalaceCamera = envBuilder.MindPalaceCameraObj;

            CaseGenerator generator = new CaseGenerator();
            _currentCase = generator.GenerateProceduralCase();

            layoutManager.LayoutBoard(_currentCase.TruthGraph);

            StateManager.ChangeState(new InvestigationState());

            GameEventManager.OnUIStringConnected += HandleConnection;
            GameEventManager.OnSolveCaseRequested += HandleSolve;
            GameEventManager.OnPinRightClicked += HandlePinInspectionRequest;
            GameEventManager.OnShowNodeUI += HandleShowUI;
            GameEventManager.OnGameEnded += HandleGameEnded;
            GameEventManager.OnContradictionFound += HandleLogicContradiction;
            GameEventManager.OnRequestConnectionDelete += HandleConnectionDeleteRequest;
        }

        private void Update()
        {
            if (StateManager == null) return;
            StateManager.Update();
            
            if (interactionManager != null)
                interactionManager.canInteract = (StateManager.CurrentState is InvestigationState) && !_showInspector && !_isGameOver;
        }

        private void ApplyVisualTheme()
        {
            Color darkBackground = new Color(0.02f, 0.03f, 0.06f); 
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = darkBackground;
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
            }
    
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.15f, 0.17f, 0.25f);
            
            RenderSettings.fog = true;
            RenderSettings.fogColor = darkBackground;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.035f; 
        }

        private void HandleConnection(string sId, string tId)
        {
            var sourceNode = _currentCase.TruthGraph.GetNode(sId);
            var targetNode = _currentCase.TruthGraph.GetNode(tId);

            if (sourceNode == null || targetNode == null) return;

            GameEventManager.TriggerNodeConnection(sourceNode, targetNode, EdgeType.Evidence);

            bool isActuallyTrue = false;
            foreach (var edge in _currentCase.TruthGraph.GetAllEdges())
            {
                if ((edge.Source.Id == sId && edge.Target.Id == tId) ||
                    (edge.Source.Id == tId && edge.Target.Id == sId))
                {
                    isActuallyTrue = true;
                    break;
                }
            }

            if (isActuallyTrue && interactionManager != null)
            {
                interactionManager.ConfirmStringVisually(sId, tId);
                Debug.Log("<color=green>BRAVO!</color> Ai găsit o legătură reală.");
            }
        }

        private void HandleSolve()
        {
            bool isVictory = VictoryValidator.EvaluateCase(_currentCase.TruthGraph, _currentCase.PlayerBoard.PlayerGraph, out string feedback);
            GameEventManager.TriggerGameEnded(isVictory, feedback);
        }

        private void HandlePinInspectionRequest(string nodeId)
        {
            var node = _currentCase.TruthGraph.GetNode(nodeId);
            if (node != null)
            {
                string content = "Nicio informație suplimentară.";

                if (node is DocumentNode docNode)
                {
                    content = docNode.DocumentContent;
                }
                else if (node is PersonNode personNode)
                {
                    bool isVictim = false;
                    foreach (var edge in _currentCase.TruthGraph.GetAllEdges())
                    {
                        if (edge.Type == EdgeType.MurderAct && edge.Target.Id == personNode.Id)
                        {
                            isVictim = true;
                            break;
                        }
                    }

                    string status = isVictim ? "<color=red>VICTIMĂ DECEDATĂ</color>" : "Suspect în caz";
                    content = $"Vârstă: {personNode.Age} ani.\nStatut: {status}\nVerificați alibiul cu atenție.";
                }
                else if (node is ItemNode)
                {
                    content =
                        "Obiect ridicat de la fața locului. Echipa de criminalistică caută amprente și urme de ADN.";
                }
                else if (node is LocationNode)
                {
                    content =
                        "Zonă securizată cu bandă de poliție. Agenții verifică posibilele căi de acces și camerele de supraveghere din zonă.";
                }

                GameEventManager.TriggerShowNodeUI(node.Name, node.Type.ToString(), content);
            }
        }

        private void HandleShowUI(string title, string type, string content)
        {
            _showInspector = true;
            _inspectorTitle = title;
            _inspectorType = type;
            _inspectorContent = content;
        }

        private void HandleGameEnded(bool isVictory, string feedback)
        {
            _isGameOver = true;
            _endGameMessage = feedback;
        }

        private void OnGUI()
        {
            GUI.skin.box.fontSize = 16;
            GUI.skin.label.fontSize = 16;
            GUI.skin.button.fontSize = 18;

            if (_showInspector && !_isGameOver)
            {
                GUI.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
                GUI.Box(new Rect(20, 20, 420, 320), "");
                GUI.color = Color.white;
    
                GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
                GUIStyle contentStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };

                DrawShadowText(new Rect(40, 40, 380, 30), _inspectorTitle.ToUpper(), titleStyle, new Color(0.2f, 0.8f, 1f), Color.black);
    
                GUI.Label(new Rect(40, 75, 380, 20), $"<color=#888888><i>{_inspectorType}</i></color>", contentStyle);
                GUI.Label(new Rect(40, 110, 380, 160), _inspectorContent, contentStyle);

                if (GUI.Button(new Rect(40, 280, 380, 40), "ÎNCHIDE DOSARUL"))
                {
                    _showInspector = false;
                }
            }

            if (!_isGameOver)
            {
                if (GUI.Button(new Rect(Screen.width - 220, 20, 200, 60), "REZOLVĂ CAZUL"))
                {
                    HandleSolve();
                }
            }

            if (_isGameOver)
            {
                GUI.Box(new Rect(Screen.width / 2f - 300, Screen.height / 2f - 150, 600, 300), "");
                
                GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                GUI.Label(new Rect(Screen.width / 2f - 300, Screen.height / 2f - 130, 600, 40), "<color=white>REZULTAT INVESTIGAȚIE</color>", titleStyle);
                
                GUIStyle contentStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                GUI.Label(new Rect(Screen.width / 2f - 280, Screen.height / 2f - 70, 560, 100), _endGameMessage, contentStyle);

                if (GUI.Button(new Rect(Screen.width / 2f - 125, Screen.height / 2f + 50, 250, 50), "GENEREAZĂ CAZ NOU"))
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                }
            }
        }
        
        private void HandleLogicContradiction(LogicEdge faultyEdge, string reason)
        {
            if (interactionManager != null)
            {
                interactionManager.BreakStringVisually(faultyEdge.Source.Id, faultyEdge.Target.Id);
            }
        }
        
        private void HandleConnectionDeleteRequest(string nodeId)
        {
            if (_currentCase != null && _currentCase.PlayerBoard != null)
            {
                _currentCase.PlayerBoard.PlayerGraph.RemoveEdgesForNode(nodeId);
            }
        }
        
        private void DrawShadowText(Rect rect, string text, GUIStyle style, Color textColor, Color shadowColor)
        {
            style.normal.textColor = shadowColor;
            GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), text, style);
            style.normal.textColor = textColor;
            GUI.Label(rect, text, style);
        }

        private void OnDestroy()
        {
            GameEventManager.OnUIStringConnected -= HandleConnection;
            GameEventManager.OnSolveCaseRequested -= HandleSolve;
            GameEventManager.OnPinRightClicked -= HandlePinInspectionRequest;
            GameEventManager.OnShowNodeUI -= HandleShowUI;
            GameEventManager.OnGameEnded -= HandleGameEnded;
            GameEventManager.OnContradictionFound -= HandleLogicContradiction;
            GameEventManager.OnRequestConnectionDelete -= HandleConnectionDeleteRequest;
        }
    }
}