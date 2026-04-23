using System.Linq;
using The_Detective.Model;

namespace The_Detective.Logic.Rules
{
    public class LocationAlibiRule : IValidationRule
    {
        public bool CheckForContradiction(LogicGraph graph, LogicEdge newEdge, out string explanation)
        {
            explanation = string.Empty;
            BaseNode nodeA = newEdge.Source;
            BaseNode nodeB = newEdge.Target;

            PersonNode person = (nodeA is PersonNode p) ? p : (nodeB is PersonNode p2 ? p2 : null);
            LocationNode location = (nodeA is LocationNode l) ? l : (nodeB is LocationNode l2 ? l2 : null);

            if (person != null && location != null)
            {
                var existingEdges = graph.GetEdgesForNode(person.Id);
                foreach (var edge in existingEdges)
                {
                    LocationNode oldLoc = (edge.Source is LocationNode sl) ? sl : (edge.Target is LocationNode tl ? tl : null);
            
                    if (oldLoc != null && oldLoc.Id != location.Id)
                    {
                        bool isConflict = (edge.Type == EdgeType.Statement && newEdge.Type == EdgeType.Evidence) ||
                                          (edge.Type == EdgeType.Evidence && newEdge.Type == EdgeType.Statement);

                        if (isConflict)
                        {
                            explanation = $"{person.Name} a fost plasat la {location.Name}, contrazicând prezența la {oldLoc.Name}!";
                            edge.State = EdgeState.Contradicted;
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}