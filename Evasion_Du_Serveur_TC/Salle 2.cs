using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Salle_2
    {
        public static void JeuSalle2()
        {
            while (GlobalVariable.salleActuelle == 2 && GlobalVariable.pvRestant > 0)
            {
                Console.Clear();
                Console.WriteLine(HeroStats.CreateHeaderUI());
                MyMethods.RegularWriteLine("Que faire ?");
                MyMethods.WriteMenu(GlobalVariable.menuSalle2);
                string choix1 = Console.ReadLine();

                if (GlobalVariable.fontaineUtilisees < 1)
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
                        if (!GlobalVariable.terminalSalle2Inspecte)
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.menuSalle2["1"] = "Tenter de résoudre une énigme";
                            GlobalVariable.terminalSalle2Inspecte = true;
                        }
                        else if (!GlobalVariable.finiEnigmesSalle2)
                        {
                            QuestionMethods.CycleQuestions(2);
                            MyMethods.RegularWriteLine(StoryText.Get("Batch1EnigmeSalle2Fini", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestionsGuardians(2);
                            GlobalVariable.finiEnigmesSalle2 = true;
                            GlobalVariable.menuSalle2["1"] = "Sortir de la salle";
                        }
                        else
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle2EtSalle3", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.salleActuelle = 3;
                            break;
                        }
                        break;
                    case "2":
                        Console.Clear();
                        MyMethods.RegularWriteLine(StoryText.Get("FontaineAEau1", GlobalVariable.nomHero));
                        MyMethods.AttendreContinuer();
                        GlobalVariable.pvRestant += 1;
                        GlobalVariable.fontaineUtilisees += 1;
                        GlobalVariable.menuSalle2.Remove("2");
                        break;
                }
            }

        }



    }
}
