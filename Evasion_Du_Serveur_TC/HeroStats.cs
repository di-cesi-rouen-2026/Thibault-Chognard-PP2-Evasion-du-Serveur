using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class HeroStats
    {
        public static string CreateHeaderUI()
        {
            string header = "┌";

            List<string> colonneDeGauche = new List<string>
            {
            $"Nom : {GlobalVariable.nomHero}",
            $"Salle : {DatabaseClass.ObtainRoomName()}",
            BarreDeVie()
            };
            List<string> colonneDeDroite = new();

            foreach(string objet in GlobalVariable.inventaireHero)
            {
                colonneDeDroite.Add(objet);
            }
            int colonneDeDroiteCount = colonneDeDroite.Count;

            for(int i = 0 + colonneDeDroiteCount; i< 3;i++)
            {
                colonneDeDroite.Add("");
            }

            int largeurTotalBoite = 40;
            string largeurBoiteASCII = "";
            for(int i = 0; i < largeurTotalBoite; i++)
            {
                largeurBoiteASCII += "─";
            }
            header += largeurBoiteASCII +"┐\n";
            for(int i = 0; i < 3; i++)
            {
                int espacement = largeurTotalBoite - (colonneDeGauche[i].Length + colonneDeDroite[i].Length + 4);
                string espace = "";
                for(int o = 0; o < espacement; o++)
                {
                    espace += " ";
                }
                header += "│  " + colonneDeGauche[i] + espace + colonneDeDroite[i] + "  │\n";
            }
            header += "└" + largeurBoiteASCII + "┘";
            return header;
        }

        public static int ModifierPV(int modification)
        {
            GlobalVariable.pvRestant += modification;
            return GlobalVariable.pvRestant;
        }
        public static string BarreDeVie()
        {
            if (!GlobalVariable.dejaPerduPV)
            {
                return "";
            }
            string barreDeVie = "Vie : ";
            string coeurEntier = "♥ ";
            string coeurBrise = "✕ ";

            for (int i = 0; i < GlobalVariable.pvRestant; i++)
            {
                barreDeVie += coeurEntier;
            }
            for (int i = 0; i < 3 - GlobalVariable.pvRestant; i++)
            {
                barreDeVie += coeurBrise;
            }
            return barreDeVie;
        }

        public static void PrendreDegat()
        {
            if (!GlobalVariable.dejaPerduPV)
            {
                GlobalVariable.dejaPerduPV = true;
                Console.Clear();
                MyMethods.RegularWriteLine(StoryText.Get("PrendreDegat1", GlobalVariable.nomHero));
                MyMethods.AttendreContinuer();
            }
            else if (GlobalVariable.pvRestant > 1)
            {
                Console.Clear();
                MyMethods.RegularWriteLine(StoryText.Get("PrendreDegat2", GlobalVariable.nomHero));
                MyMethods.AttendreContinuer();
            }
            else
            {
                Console.Clear();
                MyMethods.RegularWriteLine(StoryText.Get("PrendreDegat3", GlobalVariable.nomHero));
                MyMethods.AttendreContinuer();
            }
            ModifierPV(-1);
            if (GlobalVariable.pvRestant <= 0)
            {
                MyMethods.DefaiteHero();
            }
        }
    }
}
