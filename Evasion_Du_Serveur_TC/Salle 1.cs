using Evasion_Du_Serveur_TC;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Salle_1
    {
        public static void JeuSalle1()
        {
            while (GlobalVariable.salleActuelle == 1 && GlobalVariable.pvRestant > 0)
            {
                Console.Clear();
                Console.WriteLine(HeroStats.CreateHeaderUI());
                MyMethods.RegularWriteLine("Que faire ?");
                MyMethods.WriteMenu(GlobalVariable.menuSalle1);
                string choix1 = Console.ReadLine();

                if (GlobalVariable.inventaireHero.Count<1)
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
                Console.Clear();
                switch (choix1)
                {
                    case "1":
                        if (!GlobalVariable.terminalSalle1Inspecte)
                        {
                            MyMethods.RegularWriteLine(StoryText.Get("ApprocheTerminalSalle1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("ApprocheTerminalSalle1.2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("ApprocheTerminalSalle1.3"));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("ApprocheTerminalSalle1.4"));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.menuSalle1["1"] = "Tenter de résoudre une énigme";
                            GlobalVariable.terminalSalle1Inspecte = true;
                            break;
                        }
                        else if (!GlobalVariable.finiEnigmesSalle1)
                        {

                            MyMethods.RegularWriteLine(StoryText.Get("LectureEnigmeSalle1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestions(1);
                            MyMethods.RegularWriteLine(StoryText.Get("Batch1EnigmeSalle1Fini"));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestionsGuardians(1);
                            GlobalVariable.finiEnigmesSalle1 = true;
                            GlobalVariable.menuSalle1["1"] = "Sortir de la salle";
                            break;
                        }
                        else
                        {
                            if (GlobalVariable.inventaireHero.Count == 0 && GlobalVariable.hacheUtilisees == 0)
                            {
                                MyMethods.FastWriteLine("Cette action est irréversible. Est-vous sûr de vouloir quitter la salle ?");
                                MyMethods.RegularWriteLine("1. Sortir   2. Ne pas sortir tout de suite");
                                GlobalVariable.preventionSortieSalle1 = Console.ReadLine();
                            }
                            if (GlobalVariable.preventionSortieSalle1 == "2")
                            {
                                break;
                            }
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle1EtSalle2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.salleActuelle = 2;
                            break;
                        }
                    case "2":
                        GlobalVariable.inventaireHero.Add("Hache");
                        GlobalVariable.menuSalle1.Remove("2");
                        GlobalVariable.preventionSortieSalle1 = "";
                        MyMethods.RegularWriteLine(StoryText.Get("CasierFouiller", GlobalVariable.nomHero));
                        MyMethods.AttendreContinuer();
                        break;
                }
            }
        }
    }
}
