using System.Collections.Generic;
using The_Detective.Model;
using The_Detective.Events;
using The_Detective.Logic.Rules;
using UnityEngine;

namespace The_Detective.Logic
{
    public class PlayerInvestigationBoard
    {
        public LogicGraph PlayerGraph { get; private set; }
        private List<IValidationRule> _rules;

        public PlayerInvestigationBoard()
        {
            PlayerGraph = new LogicGraph();

            _rules = new List<IValidationRule>
            {
                new LocationAlibiRule(),
                new SimpleLogicRule() 
            };

            GameEventManager.OnPlayerConnectedNodes += HandlePlayerConnection;
        }

        public void Cleanup()
        {
            GameEventManager.OnPlayerConnectedNodes -= HandlePlayerConnection;
        }

        private void HandlePlayerConnection(BaseNode source, BaseNode target, EdgeType type)
        {
            PlayerGraph.AddNode(source);
            PlayerGraph.AddNode(target);

            var newEdge = new LogicEdge(source, target, type, "Conexiune creată de jucător");

            foreach (var rule in _rules)
            {
                if (rule.CheckForContradiction(PlayerGraph, newEdge, out string reason))
                {
                    Debug.Log($"<color=orange>[Logic Engine]</color> Contradicție detectată: {reason}");
                    GameEventManager.TriggerContradiction(newEdge, reason);
                    return;
                }
            }

            PlayerGraph.AddEdge(source, target, type, "Conexiune activă");
        }
    }

    public class SimpleLogicRule : IValidationRule
    {
        public bool CheckForContradiction(LogicGraph graph, LogicEdge newEdge, out string explanation)
        {
            explanation = string.Empty;
  
            if ((newEdge.Source.Type == NodeType.Item || newEdge.Source.Type == NodeType.Document) && 
                (newEdge.Target.Type == NodeType.Item || newEdge.Target.Type == NodeType.Document))
            {
                explanation = "Nu poți asocia două obiecte fizice/documente între ele fără un suspect!";
                return true; 
            }
            
            if (newEdge.Source.Type == NodeType.Location && newEdge.Target.Type == NodeType.Location)
            {
                explanation = "O locație nu poate fi conectată direct de altă locație!";
                return true; 
            }

            return false;
        }
    }
}