namespace The_Detective.ProceduralGeneration
{
    public static class GameDatabase
    {
        public static readonly string[] FirstNames = { "Arthur", "Evelyn", "Victor", "Lucia", "Marcus", "Silvia", "Roland", "Isabella" };
        public static readonly string[] LastNames = { "Blackwood", "Vance", "Sterling", "Cross", "Graves", "Thorne", "Ashcroft" };
        
        public static readonly string[] Locations = { 
            "Conacul Părăsit 'Blackwood'", "Docurile Vechi - Depozitul 4", 
            "Teatrul Național (Culise)", "Biroul de Avocatură 'Sterling'", 
            "Clubul de Jazz 'Nota Albastră'", "Laboratorul Chimic" 
        };
        
        public static readonly string[] Items = { 
            "Pumnal Antic cu Mâner de Os", "Pistol Revolver .38 cu Amortizor", 
            "Fiolă de Cianură Lichidă", "Frânghie de Mătase", 
            "Statuetă de Bronz Masiv", "Scrisoare de Șantaj Arsă Parțial" 
        };

        public static readonly string[] Times = { "21:15", "22:00", "22:45", "23:30", "00:15", "01:00" };
        
        public static readonly string[] Motives = { 
            "O poliță de asigurare de 5 milioane de euro", 
            "Șantaj cu documente guvernamentale secrete", 
            "Răzbunare pentru o trădare în dragoste din trecut", 
            "Furtul unui brevet tehnologic revoluționar", 
            "Acoperirea unei alte crime mai vechi" 
        };
    }
}