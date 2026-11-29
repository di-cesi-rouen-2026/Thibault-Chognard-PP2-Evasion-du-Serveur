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

            Console.WriteLine("Faite votre choix.");
            string choixQuestion = Console.ReadLine();
            while (choixQuestion != "1" && choixQuestion != "2" && choixQuestion != "3")
            {
                Console.WriteLine("INPUT ERROR");
                Console.WriteLine("Tapez 1, 2 ou 3");
                choixQuestion = Console.ReadLine();
            }
            if (indexOfAnswer[int.Parse(choixQuestion)] == questionsDictionnary["Reponse_Correcte"].ToString())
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
                HandleQuestion(nouvelleQuestion);
                questionsDejaUtilise.Add(Convert.ToInt32(nouvelleQuestion["ID"]));
                compteurEnigmesFinie++;
            }
        }
    }
}
