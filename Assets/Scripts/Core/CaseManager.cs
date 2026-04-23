using System.Collections.Generic;
using The_Detective.Model;
using The_Detective.Logic;
using The_Detective.ProceduralText;
using System;

namespace The_Detective.Core
{
    public class CaseManager
    {
        public LogicGraph TruthGraph { get; private set; }
        
        public PlayerInvestigationBoard PlayerBoard { get; private set; }
        
        private DocumentGenerator _docGenerator;

        public CaseManager()
        {
            TruthGraph = new LogicGraph();
            PlayerBoard = new PlayerInvestigationBoard();
            _docGenerator = new DocumentGenerator();
        }

        /// <summary>
        /// Generează scenariul "Hardcoded" pentru MVP. 
        /// Mai târziu, această metodă va fi înlocuită de un algoritm procedural complet.
        /// </summary>
        public void GenerateTestScenario()
        {
            var suspect1 = new PersonNode("p_radu", "Radu Popescu", 35);
            var location_bar = new LocationNode("loc_bar", "Barul 'Scânteia'");
            var location_home = new LocationNode("loc_home", "Apartamentul lui Radu");
            var time_murder = new TimeNode("time_22", "22:00");
            var weapon = new ItemNode("item_crowbar", "Rangă de fier");

            TruthGraph.AddNode(suspect1);
            TruthGraph.AddNode(location_bar);
            TruthGraph.AddNode(location_home);
            TruthGraph.AddNode(time_murder);
            TruthGraph.AddNode(weapon);

            TruthGraph.AddEdge(suspect1, location_bar, EdgeType.Evidence, "Locație confirmată");
            
            var receiptContext = new Dictionary<string, BaseNode>
            {
                { "Suspect", suspect1 },
                { "Location", location_bar },
                { "Time", time_murder },
                { "Item", weapon }
            };

            DocumentNode receipt = _docGenerator.GenerateDocument(
                "doc_receipt_01", 
                "Bon Fiscal Motocicletă", 
                "Receipt_Purchase", 
                receiptContext
            );
            
            TruthGraph.AddNode(receipt);
            
            Console.WriteLine("--- DOCUMENT GENERAT PROCEDURAL ---");
            Console.WriteLine(receipt.DocumentContent);
            Console.WriteLine("-----------------------------------");
        }
        
        public void DestroyCase()
        {
            PlayerBoard.Cleanup();
        }
    }
}