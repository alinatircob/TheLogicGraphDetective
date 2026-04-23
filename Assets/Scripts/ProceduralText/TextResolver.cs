using System.Collections.Generic;
using System.Text.RegularExpressions;
using The_Detective.Model;

namespace The_Detective.ProceduralText
{
    public class TextResolver
    {
        private static readonly Regex TokenRegex = new Regex(@"\{(\w+)\}", RegexOptions.Compiled);

        /// <summary>
        /// Primește un șablon și un "context" (un dicționar cu nodurile implicate)
        /// și returnează textul final procedural.
        /// </summary>
        public string ResolveText(string template, Dictionary<string, BaseNode> contextNodes)
        {
            // MatchEvaluator este un delegat care se rulează pentru fiecare {token} găsit în text
            return TokenRegex.Replace(template, match =>
            {
                // Extragem cuvântul din interiorul acoladelor (fără acolade)
                string tokenName = match.Groups[1].Value;

                // Verificăm dacă i-am dat acest token în context
                if (contextNodes.TryGetValue(tokenName, out BaseNode node))
                {
                    return node.Name; // Înlocuim token-ul cu numele real din Graf
                }

                // Dacă am uitat să trimitem nodul, afișăm o eroare în text 
                return $"[MISSING_NODE:{tokenName}]";
            });
        }
    }
}