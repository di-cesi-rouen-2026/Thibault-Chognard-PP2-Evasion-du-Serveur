using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class GlobalVariable
    {
        public static Random rand = new Random();
        public static string nomJoueur = "";
        public static string nomHero = "";
        public static int pvRestant = 3;
        public static bool dejaPerduPV = false;
        public static int hacheUtilisees = 0;
        public static int fontaineUtilisees = 0;
        public static int nombreQuestionsRepondues = 0;

        public static List<string> inventaireHero = new();
        public static int salleActuelle = 1;

        public static Dictionary<string, string> menuSalle1 = new Dictionary<string, string>
        {
            ["1"] = "S'approcher du terminal",
            ["2"] = "Fouiller les casiers"
        };
        public static bool terminalSalle1Inspecte = false;
        public static bool finiEnigmesSalle1 = false;
        public static string preventionSortieSalle1 = "";
        
        public static Dictionary<string, string> menuSalle2 = new Dictionary<string, string>
        {
            ["1"] = "S'approcher du terminal",
            ["2"] = "Tester la fontaine à eau"
        };
        public static bool terminalSalle2Inspecte = false;
        public static bool finiEnigmesSalle2 = false;


        public static Dictionary<string, string> menuSalle3 = new Dictionary<string, string>
        {
            ["1"] = "S'approcher du terminal",
            ["2"] = "Fouiller la cour"
        };
        public static bool secondeHacheObtenue = false;
        public static bool terminalSalle3Inspecte = false;
        public static bool finiEnigmesSalle3 = false;

        public static Dictionary<string, string> menuSalle4 = new Dictionary<string, string>
        {
            ["1"] = "S'approcher du terminal",
            ["2"] = "Faire une pause toilettes"
        };
        public static bool toilettesVisite = false;
        public static bool terminalSalle4Inspecte = false;
        public static bool finiEnigmesSalle4 = false;
    
        public static Dictionary<string, string> menuSalle5 = new Dictionary<string, string>
        {
            ["1"] = "S'approcher du terminal",
        };
        public static bool terminalSalle5Inspecte = false;
        public static bool finiEnigmesSalle5 = false;
    }
}
