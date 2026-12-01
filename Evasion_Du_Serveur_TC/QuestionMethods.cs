using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class QuestionMethods
    {

        public static void HandleQuestion(Dictionary<string, object> questionsDictionnary)
        {
            List<string> listeReponses = new();
            listeReponses.Add(questionsDictionnary["Reponse_Correcte"].ToString());
            listeReponses.Add(questionsDictionnary["Reponse_Fausse_1"].ToString());
            listeReponses.Add(questionsDictionnary["Reponse_Fausse_2"].ToString());

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(listeReponses));

            Dictionary<int, string> indexOfAnswer = new();
            MyMethods.FastWriteLine($"{questionsDictionnary["Question"]}\n");
            foreach (string reponse in listeReponses)
            {
                int index = listeReponses.IndexOf(reponse);
                MyMethods.FastWriteLine($"{index + 1}. {reponse}\n");
                indexOfAnswer[index + 1] = reponse;
            }
            if (GlobalVariable.inventaireHero.Contains("Hache"))
            {
                MyMethods.FastWriteLine("4. Utiliser une hache\n");
            }
            Console.WriteLine("Faite votre choix.");
            string choixQuestion = Console.ReadLine();
            if (GlobalVariable.inventaireHero.Contains("Hache"))
            {
                while (choixQuestion != "1" && choixQuestion != "2" && choixQuestion != "3" && choixQuestion != "4")
                {
                    Console.WriteLine("INPUT ERROR");
                    Console.WriteLine("Tapez 1, 2, 3 ou 4");
                    choixQuestion = Console.ReadLine();
                }
            }
            else
            {
                while (choixQuestion != "1" && choixQuestion != "2" && choixQuestion != "3")
                        {
                                Console.WriteLine("INPUT ERROR");
                                Console.WriteLine("Tapez 1, 2, ou 3");
                                choixQuestion = Console.ReadLine();
                        }
            }
            
            if (choixQuestion == "4" && GlobalVariable.inventaireHero.Contains("Hache"))
            {
                UtiliserHache();
            }
            else if (indexOfAnswer[int.Parse(choixQuestion)] == questionsDictionnary["Reponse_Correcte"].ToString() || choixQuestion == "4")
            {
                Console.WriteLine("Bonne réponse !");
                MyMethods.AttendreContinuer();
            }
            else
            {
                HeroStats.PrendreDegat();
            }
        }

        public static void CycleQuestions(int numeroSalle)
        {
            int compteurEnigmesFinie = 0;
            List<int> questionsDejaUtilise = new();
            while (compteurEnigmesFinie < 5)
            {
                Console.Clear();
                Dictionary<string, object> nouvelleQuestion = DatabaseClass.ObtainRandomQuestion(1);
                while (questionsDejaUtilise.Contains(Convert.ToInt32(nouvelleQuestion["ID"])))
                {
                    nouvelleQuestion = DatabaseClass.ObtainRandomQuestion(numeroSalle);
                }
                MyMethods.FastWriteLine($"Question {compteurEnigmesFinie + 1}/5");
                HandleQuestion(nouvelleQuestion);
                questionsDejaUtilise.Add(Convert.ToInt32(nouvelleQuestion["ID"]));
                compteurEnigmesFinie++;
            }
        }
        public static void UtiliserHache()
        {
            if (GlobalVariable.inventaireHero.Contains("Hache"))
            {
                Console.Clear();
                MyMethods.RegularWriteLine(StoryText.Get("UtiliserHache1", GlobalVariable.nomHero));
                MyMethods.AttendreContinuer();
                GlobalVariable.hacheUtilisees++;
                GlobalVariable.inventaireHero.Remove("Hache");
            }
            else
            {

            }
        }
    }
}
