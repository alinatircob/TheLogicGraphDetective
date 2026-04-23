using The_Detective.Model;

namespace The_Detective.Logic
{
    public interface IValidationRule
    {
        bool CheckForContradiction(LogicGraph graph, LogicEdge newEdge, out string explanation);
    }
}