using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Intro
    {
        public static void JeuIntro()
        {
            Console.WriteLine("Entrer votre nom de joueur:");
            GlobalVariable.nomJoueur = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(GlobalVariable.nomJoueur) || string.IsNullOrEmpty(GlobalVariable.nomJoueur) || GlobalVariable.nomJoueur.Length > 16)
            {
                MyMethods.RegularWriteLine("Entrez un nom adéquat (moins de 16 charactères)");
                GlobalVariable.nomJoueur = Console.ReadLine();
            }





            Console.WriteLine("Entrer le nom de votre personnage :");
            GlobalVariable.nomHero = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(GlobalVariable.nomHero) || string.IsNullOrEmpty(GlobalVariable.nomHero) || GlobalVariable.nomHero.Length > 16)
            {
                MyMethods.RegularWriteLine("Entrez un nom adéquat (moins de 16 charactères)");
                GlobalVariable.nomHero = Console.ReadLine();
            }

            Console.Clear();

            MyMethods.RegularWriteLine($"{GlobalVariable.nomHero} s'éveille sur une table dans un endroit inattendu.");
            MyMethods.AttendreContinuer();
            MyMethods.RegularWriteLine(StoryText.Get("Intro1"));
            MyMethods.AttendreContinuer();
            MyMethods.RegularWriteLine(StoryText.Get("Intro2", GlobalVariable.nomHero));
            MyMethods.AttendreContinuer();

        }
    }
}
