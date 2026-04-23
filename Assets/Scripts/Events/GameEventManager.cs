using System;
using The_Detective.Model;

namespace The_Detective.Events
{
    public static class GameEventManager
    {
        public static event Action<Model.BaseNode, Model.BaseNode, Model.EdgeType> OnPlayerConnectedNodes;

        public static event Action<Model.LogicEdge, string> OnContradictionFound;

        public static event Action<string, string> OnUIStringConnected;

        public static event Action<string> OnPinRightClicked;

        public static event Action<string, string, string> OnShowNodeUI;
        
        public static event Action<Model.LogicGraph> OnCaseGenerated;
        
        public static event Action OnSolveCaseRequested;
        public static event Action<bool, string> OnGameEnded;
        
        public static event Action<string> OnRequestConnectionDelete;

        public static void TriggerConnectionDelete(string nodeId)
        {
            OnRequestConnectionDelete?.Invoke(nodeId);
        }

        public static void TriggerNodeConnection(Model.BaseNode source, Model.BaseNode target, Model.EdgeType type)
        {
            OnPlayerConnectedNodes?.Invoke(source, target, type);
        }

        public static void TriggerContradiction(Model.LogicEdge edge, string reason)
        {
            OnContradictionFound?.Invoke(edge, reason);
        }
        
        public static void TriggerUIStringConnection(string sourceId, string targetId)
        {
            OnUIStringConnected?.Invoke(sourceId, targetId);
        }
        
        public static void TriggerPinRightClicked(string nodeId)
        {
            OnPinRightClicked?.Invoke(nodeId);
        }

        public static void TriggerShowNodeUI(string title, string type, string content)
        {
            OnShowNodeUI?.Invoke(title, type, content);
        }
        
        public static void TriggerCaseGenerated(Model.LogicGraph graph)
        {
            OnCaseGenerated?.Invoke(graph);
        }
        
        public static void TriggerSolveCaseRequested()
        {
            OnSolveCaseRequested?.Invoke();
        }

        public static void TriggerGameEnded(bool isVictory, string feedbackMessage)
        {
            OnGameEnded?.Invoke(isVictory, feedbackMessage);
        }
    }
}