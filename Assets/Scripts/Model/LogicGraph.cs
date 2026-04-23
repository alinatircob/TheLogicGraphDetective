using System.Collections.Generic;
using System.Linq;

namespace The_Detective.Model
{
    public class LogicGraph
    {
        private readonly Dictionary<string, BaseNode> _nodes = new Dictionary<string, BaseNode>();
        
        private readonly Dictionary<NodeType, List<BaseNode>> _nodesByType = new Dictionary<NodeType, List<BaseNode>>();
        
        private readonly List<LogicEdge> _edges = new List<LogicEdge>();

        public void AddNode(BaseNode node)
        {
            if (!_nodes.ContainsKey(node.Id))
            {
                _nodes.Add(node.Id, node);
                
                if (!_nodesByType.ContainsKey(node.Type))
                {
                    _nodesByType[node.Type] = new List<BaseNode>();
                }
                _nodesByType[node.Type].Add(node);
            }
        }

        public void AddEdge(BaseNode source, BaseNode target, EdgeType type, string description)
        {
            if (_nodes.ContainsKey(source.Id) && _nodes.ContainsKey(target.Id))
            {
                var edge = new LogicEdge(source, target, type, description);
                _edges.Add(edge);
            }
        }

        public BaseNode GetNode(string id)
        {
            return _nodes.TryGetValue(id, out var node) ? node : null;
        }

        public IEnumerable<LogicEdge> GetEdgesForNode(string nodeId)
        {
            return _edges.Where(e => e.Source.Id == nodeId || e.Target.Id == nodeId);
        }

        public IEnumerable<LogicEdge> GetStatementsByPerson(string personId)
        {
            return _edges.Where(e => e.Source.Id == personId && e.Type == EdgeType.Statement);
        }
        
        public IEnumerable<T> GetNodesByType<T>(NodeType targetType) where T : BaseNode
        {
            if (_nodesByType.TryGetValue(targetType, out var list))
            {
                return list.Cast<T>();
            }
            return Enumerable.Empty<T>();
        }
        
        public IEnumerable<BaseNode> GetAllNodes() => _nodes.Values;
        
        public IEnumerable<LogicEdge> GetAllEdges() => _edges;
        
        public void RemoveEdgesForNode(string nodeId)
        {
            _edges.RemoveAll(e => e.Source.Id == nodeId || e.Target.Id == nodeId);
        }
    }
}