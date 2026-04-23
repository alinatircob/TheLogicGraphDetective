using System.Linq;
using The_Detective.Model;

namespace The_Detective.Logic
{
    public static class VictoryValidator
    {
        public static bool EvaluateCase(LogicGraph truthGraph, LogicGraph playerGraph, out string feedback)
        {
            LogicEdge murderAct = truthGraph.GetAllEdges().FirstOrDefault(e => e.Type == EdgeType.MurderAct);
            
            if (murderAct == null)
            {
                feedback = "Eroare critică: Cazul nu a fost generat corect.";
                return false;
            }

            BaseNode realKiller = murderAct.Source;
            BaseNode realVictim = murderAct.Target;
            
            BaseNode realWeapon = truthGraph.GetEdgesForNode(realKiller.Id).FirstOrDefault(e => e.Target.Type == NodeType.Item)?.Target;
            BaseNode realLocation = truthGraph.GetEdgesForNode(realKiller.Id).FirstOrDefault(e => e.Target.Type == NodeType.Location)?.Target;

            bool hasKillerToVictim = false;
            bool hasKillerToWeapon = false;
            bool hasKillerToLocation = false;

            foreach (var pEdge in playerGraph.GetAllEdges())
            {
                if (pEdge.Source.Id == realKiller.Id || pEdge.Target.Id == realKiller.Id)
                {
                    var otherNode = pEdge.Source.Id == realKiller.Id ? pEdge.Target : pEdge.Source;
                    
                    if (otherNode.Id == realVictim.Id) hasKillerToVictim = true;
                    if (otherNode.Id == realWeapon?.Id) hasKillerToWeapon = true;
                    if (otherNode.Id == realLocation?.Id) hasKillerToLocation = true;
                }
            }

            if (hasKillerToVictim && hasKillerToWeapon && hasKillerToLocation)
            {
                feedback = $"EXCEPȚIONAL, DETECTIVULE!\n\nAi dedus corect: {realKiller.Name} a comis crima folosind {realWeapon.Name} la {realLocation.Name}. Cazul este închis!";
                return true;
            }
            else
            {
                feedback = "TEORIA TA ESTE INCOMPLETĂ SAU GREȘITĂ!\n\nAsigură-te că ai legat criminalul corect de Victimă, Arma Crimei și Locația exactă. Mai caută dovezi pe tablă.";
                return false;
            }
        }
    }
}