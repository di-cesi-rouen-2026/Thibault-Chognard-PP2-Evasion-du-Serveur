using Evasion_Du_Serveur_TC;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Salle_4
    {
        public static void JeuSalle4()
        {
            while (GlobalVariable.salleActuelle == 4 && GlobalVariable.pvRestant > 0)
            {
                Console.Clear();
                Console.WriteLine(HeroStats.CreateHeaderUI());
                MyMethods.RegularWriteLine("Que faire ?");
                MyMethods.WriteMenu(GlobalVariable.menuSalle4);
                string choix1 = Console.ReadLine();

                if (!GlobalVariable.toilettesVisite)
                {
                    while (choix1 != "1" && choix1 != "2")
                    {
                        MyMethods.RegularWriteLine("Entrez 1 ou 2 pour choisir quoi faire.");
                        choix1 = Console.ReadLine();
                    }
                }
                else
                {
                    while (choix1 != "1")
                    {
                        MyMethods.RegularWriteLine("Entrez 1 pour continuer.");
                        choix1 = Console.ReadLine();
                    }
                }
                switch (choix1)
                {
                    case "1":
                        if (!GlobalVariable.terminalSalle4Inspecte)
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle4", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.menuSalle4["1"] = "Tenter de résoudre une énigme";
                            GlobalVariable.terminalSalle4Inspecte = true;
                        }
                        else if (!GlobalVariable.finiEnigmesSalle4)
                        {
                            QuestionMethods.CycleQuestions(4);
                            MyMethods.RegularWriteLine(StoryText.Get("Batch1EnigmeSalle4Fini", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestionsGuardians(4);
                            GlobalVariable.finiEnigmesSalle4 = true;
                            GlobalVariable.menuSalle4["1"] = "Entrer dans la salle des serveurs";
                        }
                        else
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle4EtSalle5.1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle4EtSalle5.2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.salleActuelle = 5;
                            break;
                        }
                        break;
                    case "2":
                        Console.Clear();
                        MyMethods.RegularWriteLine(StoryText.Get("FontaineAEau2", GlobalVariable.nomHero));
                        MyMethods.AttendreContinuer();
                        GlobalVariable.pvRestant += 1;
                        GlobalVariable.fontaineUtilisees += 1;
                        GlobalVariable.menuSalle4.Remove("2");
                        break;
                }
            }
        }
        
    }
}
