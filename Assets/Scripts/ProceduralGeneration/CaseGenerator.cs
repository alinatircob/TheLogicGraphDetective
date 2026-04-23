using System;
using System.Collections.Generic;
using System.Linq;
using The_Detective.Model;
using The_Detective.Core;
using The_Detective.Events;
using The_Detective.ProceduralText; 

namespace The_Detective.ProceduralGeneration
{
    public class CaseGenerator
    {
        private Random _rng;
        private DocumentGenerator _docGenerator; 

        public CaseGenerator()
        {
            _rng = new Random();
            _docGenerator = new DocumentGenerator();
        }

        public CaseManager GenerateProceduralCase()
        {
            CaseManager newCase = new CaseManager();
            LogicGraph truthGraph = newCase.TruthGraph;

            List<PersonNode> suspects = GenerateSuspects(5, truthGraph);
            List<LocationNode> locations = GenerateLocations(4, truthGraph);
            List<ItemNode> items = GenerateItems(3, truthGraph);
            
            TimeNode murderTime = new TimeNode("time_murder", GameDatabase.Times[_rng.Next(GameDatabase.Times.Length)]);
            truthGraph.AddNode(murderTime);

            ShuffleList(suspects);

            PersonNode victim = suspects[0]; 
            PersonNode killer = suspects[1];
            LocationNode murderLocation = locations[0]; 
            ItemNode murderWeapon = items[0];         
            
            string motive = GameDatabase.Motives[_rng.Next(GameDatabase.Motives.Length)];

            truthGraph.AddEdge(killer, victim, EdgeType.MurderAct, "A ucis-o pe");
            truthGraph.AddEdge(killer, murderWeapon, EdgeType.Evidence, "A folosit arma");
            truthGraph.AddEdge(killer, murderLocation, EdgeType.Evidence, "Era la scena crimei");
            truthGraph.AddEdge(killer, victim, EdgeType.Motive, motive);

            GenerateMysteryWeb(truthGraph, suspects, locations, items, murderTime, killer, victim, murderLocation, murderWeapon);

            GameEventManager.TriggerCaseGenerated(truthGraph);
            return newCase;
        }

        private void GenerateMysteryWeb(LogicGraph graph, List<PersonNode> suspects, List<LocationNode> locations, List<ItemNode> items, TimeNode time, PersonNode killer, PersonNode victim, LocationNode murderLocation, ItemNode murderWeapon)
        {
            int docId = 0;
            bool strongRedHerringGenerated = false;

            List<TimeNode> alternateTimes = new List<TimeNode>();
            foreach(var t in GameDatabase.Times) 
            {
                if (t != time.Name) alternateTimes.Add(new TimeNode($"time_{t}", t));
            }

            foreach (PersonNode person in suspects)
            {
                if (person == victim) continue;

                var context = new Dictionary<string, BaseNode> { { "Suspect", person }, { "Time", time } };

                if (person == killer)
                {
                    LocationNode fakeLocation = locations[_rng.Next(1, locations.Count)]; 
                    context["Location"] = fakeLocation;
                    DocumentNode falseStatement = _docGenerator.GenerateDocument($"doc_{docId++}", $"Declarație {person.Name}", "Suspect_Alibi", context);
                    graph.AddNode(falseStatement);
                    graph.AddEdge(falseStatement, person, EdgeType.Statement, "Alibi Fals");

                    context["Location"] = murderLocation;
                    context["Item"] = murderWeapon; 
                    
                    string evidenceType = _rng.Next(2) == 0 ? "CCTV_Footage" : "Forensic_Report";
                    DocumentNode slipUpDoc = _docGenerator.GenerateDocument($"doc_{docId++}", "<color=#8B0000>DOVADĂ INCRIMINATORIE</color>", evidenceType, context);
                    graph.AddNode(slipUpDoc);
                    graph.AddEdge(slipUpDoc, person, EdgeType.Evidence, "Pus la fața locului (CRIMINAL)");
                }
                else
                {
                    bool isRedHerring = !strongRedHerringGenerated && (_rng.Next(0, 2) == 0 || person == suspects.Last());

                    if (isRedHerring)
                    {
                        strongRedHerringGenerated = true;
                        
                        TimeNode innocentTime = alternateTimes[_rng.Next(alternateTimes.Count)];
                        ItemNode innocentItem = items.First(i => i != murderWeapon); 

                        context["Location"] = murderLocation;
                        context["Time"] = innocentTime;
                        context["Item"] = innocentItem;

                        DocumentNode partStatement = _docGenerator.GenerateDocument($"doc_{docId++}", $"Declarație {person.Name}", "Suspect_Alibi", context);
                        graph.AddNode(partStatement);
                        graph.AddEdge(partStatement, person, EdgeType.Statement, "A fost acolo, dar la altă oră");
                        
                        string evidenceType = _rng.Next(2) == 0 ? "CCTV_Footage" : "Forensic_Report";
                        DocumentNode redHerringDoc = _docGenerator.GenerateDocument($"doc_{docId++}", "<color=#CC4400>DOVADĂ INCRIMINATORIE</color>", evidenceType, context);
                        graph.AddNode(redHerringDoc);
                        graph.AddEdge(redHerringDoc, person, EdgeType.Evidence, "Pus la fața locului (INOCENT)");
                    }
                    else
                    {
                        LocationNode trueLocation = locations[_rng.Next(1, locations.Count)]; 
                        context["Location"] = trueLocation;

                        DocumentNode trueStatement = _docGenerator.GenerateDocument($"doc_{docId++}", $"Declarație {person.Name}", "Suspect_Alibi", context);
                        graph.AddNode(trueStatement);
                        graph.AddEdge(trueStatement, person, EdgeType.Statement, "Alibi Adevărat");
                    }
                }
            }
            
            DocumentNode motiveDoc = new DocumentNode($"doc_motive", "<color=#4B0082>Ziar: Scandal</color>", "Gossip", $"Zvonurile spun că {killer.Name} era implicat într-un caz grav vizând: {graph.GetEdgesForNode(killer.Id).First(e => e.Type == EdgeType.Motive).Description}.");
            graph.AddNode(motiveDoc);
        }

        private List<string> GetUniqueElements(string[] sourceArray, int count)
        {
            List<string> pool = new List<string>(sourceArray);
            ShuffleList(pool);
            return pool.Take(count).ToList();
        }

        private List<PersonNode> GenerateSuspects(int count, LogicGraph graph)
        {
            List<PersonNode> list = new List<PersonNode>();
            var uniqueFirst = GetUniqueElements(GameDatabase.FirstNames, count);
            var uniqueLast = GetUniqueElements(GameDatabase.LastNames, count);
            for (int i = 0; i < count; i++)
            {
                PersonNode person = new PersonNode($"p_{i}", $"{uniqueFirst[i]} {uniqueLast[i]}", _rng.Next(25, 65));
                graph.AddNode(person);
                list.Add(person);
            }
            return list;
        }

        private List<LocationNode> GenerateLocations(int count, LogicGraph graph)
        {
            List<LocationNode> list = new List<LocationNode>();
            var uniqueLocs = GetUniqueElements(GameDatabase.Locations, count);
            for (int i = 0; i < count; i++)
            {
                LocationNode loc = new LocationNode($"loc_{i}", uniqueLocs[i]);
                graph.AddNode(loc);
                list.Add(loc);
            }
            return list;
        }

        private List<ItemNode> GenerateItems(int count, LogicGraph graph)
        {
            List<ItemNode> list = new List<ItemNode>();
            var uniqueItems = GetUniqueElements(GameDatabase.Items, count);
            for (int i = 0; i < count; i++)
            {
                ItemNode item = new ItemNode($"item_{i}", uniqueItems[i]);
                graph.AddNode(item);
                list.Add(item);
            }
            return list;
        }

        private void ShuffleList<T>(List<T> list)
        {
            int n = list.Count;  
            while (n > 1) {  
                n--;  
                int k = _rng.Next(n + 1);  
                T value = list[k];  
                list[k] = list[n];  
                list[n] = value;  
            }  
        }
    }
}