using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class Salle_5
    {
        public static void JeuSalle5()
        {
            while (GlobalVariable.salleActuelle == 5 && GlobalVariable.pvRestant > 0)
            {
                Console.Clear();
                Console.WriteLine(HeroStats.CreateHeaderUI());
                MyMethods.RegularWriteLine("Que faire ?");
                MyMethods.WriteMenu(GlobalVariable.menuSalle5);
                string choix1 = Console.ReadLine();

                while (choix1 != "1")
                {
                    MyMethods.RegularWriteLine("Entrez 1 pour continuer.");
                    choix1 = Console.ReadLine();
                }

                switch (choix1)
                {
                    case "1":
                        if (!GlobalVariable.terminalSalle5Inspecte)
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("TerminalSalle5", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            GlobalVariable.menuSalle5["1"] = "Tenter de résoudre une énigme";
                            GlobalVariable.terminalSalle5Inspecte = true;
                        }
                        else if (!GlobalVariable.finiEnigmesSalle5)
                        {
                            QuestionMethods.CycleQuestions(5);
                            MyMethods.RegularWriteLine(StoryText.Get("Batch1EnigmeSalle5Fini", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            QuestionMethods.CycleQuestionsGuardians(5);
                            GlobalVariable.finiEnigmesSalle5 = true;
                        }
                        else
                        {
                            Console.Clear();
                            MyMethods.RegularWriteLine(StoryText.Get("Victoire1", GlobalVariable.nomHero));
                            MyMethods.AttendreContinuer();
                            break;
                        }
                        break;
                }
            }
        }

    }
}
