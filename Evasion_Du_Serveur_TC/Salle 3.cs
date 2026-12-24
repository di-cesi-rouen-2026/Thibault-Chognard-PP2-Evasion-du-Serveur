using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Salle_3
    {
        public static void JeuSalle3()
        {
            while (GlobalVariable.salleActuelle == 3 && GlobalVariable.pvRestant > 0)
            {
                Console.Clear();
                Console.WriteLine(HeroStats.CreateHeaderUI());
                MyMethods.RegularWriteLine("Que faire ?");
                MyMethods.WriteMenu(GlobalVariable.menuSalle3);
                string choix1 = Console.ReadLine();

               if (!GlobalVariable.secondeHacheObtenue)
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
                        if (!GlobalVariable.terminalSalle3Inspecte)
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle3.1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle3.2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle3.3", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.menuSalle3["1"] = "Tenter de résoudre une énigme";
                            GlobalVariable.terminalSalle3Inspecte = true;
                        }
                        else if (!GlobalVariable.finiEnigmesSalle3)
                        {
                            QuestionMethods.CycleQuestions(3);
                            MyMethods.RegularWriteLine(StoryText.Get("Batch1EnigmeSalle3Fini", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestionsGuardians(3);
                            GlobalVariable.finiEnigmesSalle3 = true;
                            GlobalVariable.menuSalle3["1"] = "Rentrer dans le batiment";
                        }
                        else
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle3EtSalle4.1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            MyMethods.RegularWriteLine(StoryText.Get("TransitionSalle3EtSalle4.2", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.salleActuelle = 4;
                            break;
                        }
                        break;
                    case "2":
                        Console.Clear();
                        MyMethods.RegularWriteLine(StoryText.Get("CourFouillee1", GlobalVariable.nomHero));
                        MyMethods.AttendreContinuer();
                        MyMethods.RegularWriteLine(StoryText.Get("CourFouillee2", GlobalVariable.nomHero));
                        MyMethods.AttendreContinuer();
                        GlobalVariable.inventaireHero.Add("Hache");
                        GlobalVariable.menuSalle3.Remove("2");
                        break;
                }
            }

        }

    }
}
