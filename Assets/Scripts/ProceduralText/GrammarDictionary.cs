using System;
using System.Collections.Generic;

namespace The_Detective.ProceduralText
{
    public static class GrammarDictionary
    {
        private static Random _rng = new Random();

        public static readonly Dictionary<string, List<string>> Templates = new Dictionary<string, List<string>>
        {
            {
                "Forensic_Report", new List<string>
                {
                    "<b>RAPORT MEDICO-LEGAL</b>\nUrme microscopice de sânge găsite pe hainele aparținând suspectului <color=#a32626><b>{Suspect}</b></color>. Potrivire ADN confirmată.",
                    "<b>ANALIZĂ CRIMINALISTICĂ</b>\nAmprentele lui <color=#a32626><b>{Suspect}</b></color> au fost identificate clar pe <color=#4682B4><i>{Item}</i></color> la fața locului."
                }
            },
            {
                "CCTV_Footage", new List<string>
                {
                    "LOG CAMERE DE SUPRAVEGHERE\nOra: {Time}.\nSubiectul {Suspect} a fost surprins de camere părăsind în grabă locația: {Location}.",
                    "EXTRAS VIDEO\nLa ora {Time}, un individ cu trăsăturile lui {Suspect} a intrat în {Location} având asupra sa {Item}."
                }
            },
            {
                "Witness_Statement", new List<string>
                {
                    "DECLARAȚIE MARTOR\n\"Vă jur, domnule detectiv! L-am văzut clar pe {Suspect} la {Location} fix la ora {Time}! Părea foarte agitat.\"",
                    "NOTIȚE INTERVIU\nUn trecător confirmă prezența lui {Suspect} la {Location} în jurul orei {Time}."
                }
            },
            {
                "Suspect_Alibi", new List<string>
                {
                    "TRANSCRIS INTEROGATORIU\n{Suspect}: \"Eram la {Location} la ora {Time}. Nu am nicio legătură cu crima asta!\"",
                    "DECLARAȚIE OFICIALĂ\n{Suspect} susține cu tărie: \"La {Time} mă aflam la {Location}. Puteți verifica!\""
                }
            },
            {
                "Receipt_Purchase", new List<string>
                {
                    "CHITANȚĂ FISCALĂ\nLocație: {Location}\nOra: {Time}\nClient: {Suspect}\nStatus: Plată Confirmată.",
                }
            },
            {
                "Suspicious_Hint", new List<string>
                {
                    "RAPORT PATRULĂ\nUn ofițer a notat că {Suspect} a fost văzut dând târcoale în apropiere de {Location} cu o zi înainte de incident. Comportament agitat.",
                    "NOTĂ INFORMATIVĂ\nO sursă anonimă susține că {Suspect} s-a interesat recent de un obiect similar cu {Item}. De verificat urgent!"
                }
            }
        };

        public static string GetRandomTemplate(string category)
        {
            if (Templates.TryGetValue(category, out var list) && list.Count > 0)
            {
                return list[_rng.Next(list.Count)];
            }
            return "[ERR_TEMPLATE_NOT_FOUND]";
        }
    }
}