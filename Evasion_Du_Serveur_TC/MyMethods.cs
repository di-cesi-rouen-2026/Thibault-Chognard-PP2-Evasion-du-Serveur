namespace Evasion_Du_Serveur_TC;

using System.Linq.Expressions;
using System.Runtime.InteropServices;

public class MyMethods
{
    public static Random rand = new Random();
    public static void AttendreContinuer()
    {
        Console.WriteLine();
        Console.Write("Appuyer sur Entrée pour continuer");
        Console.ReadLine();
        Console.Clear();
    }

    public static void RegularWriteLine(string message)
    {
        for (int i = 0; i < message.Length; i++)
        {
            if (i<message.Length-1)
            {
                Console.Write(message[i]);
            }
            else
            {
                Console.WriteLine(message[i]);
            }
            Thread.Sleep(10);
        }
        
    }
    public static void FastWriteLine(string message)
    {
        for (int i = 0; i < message.Length; i++)
        {
            if (i<message.Length-1)
            {
                Console.Write(message[i]);
            }
            else
            {
                Console.WriteLine(message[i]);
            }

            if (i%2==0)
            {
                Thread.Sleep(10);
            }
            
        }
        
    }
    public static void SlowWriteLine(string message)
    {
        for (int i = 0; i < message.Length; i++)
        {
            if (i<message.Length-1)
            {
                Console.Write(message[i]);
            }
            else
            {
                Console.WriteLine(message[i]);
            }
            Thread.Sleep(15);
            
            
        }
        
    }

    public static string CreerTexteGarbage()
    {
        string texte = "";
        int longueurReponse = Random.Shared.Next(6, 40);
        for(int i = 0; i < longueurReponse; i++)
        {
            int jet = Random.Shared.Next(100);
            if (jet < 32)
            {
                texte+="░";
            }
            else if(jet < 65)
            {
                texte+="▒";
            }
            else
            {
                texte += "▓";
            }
        }
        return texte;
    }
    public static void WriteMenu(Dictionary<string, string> menuItems)
    {
        foreach (var kvp in menuItems)
        {
            MyMethods.FastWriteLine($"{kvp.Key}. {kvp.Value}\n");
        }
    }

    public static bool ChangerIntEnBool(int nombre)
    {
        if(nombre == 0)
        {
            return false;
        }
        else if(nombre == 1)
        {
            return true;
        }
        else
        {
            throw new ArgumentException($"Cannot cast {nombre} as a boolean !");
        }
    }

    public static void DefaiteHero()
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.Clear();
        if (GlobalVariable.salleActuelle == 1)
        {
            MyMethods.FastWriteLine(StoryText.Get("Défaite1", GlobalVariable.nomHero));
            AttendreContinuer();
        }
        else if(GlobalVariable.salleActuelle == 2)
        {
            MyMethods.RegularWriteLine(StoryText.Get("Défaite2", GlobalVariable.nomHero));
            AttendreContinuer();
        }
        else if(GlobalVariable.salleActuelle == 3)
        {
            MyMethods.RegularWriteLine(StoryText.Get("Défaite3", GlobalVariable.nomHero));
            AttendreContinuer();
        }
        else if(GlobalVariable.salleActuelle == 4)
        {
            MyMethods.RegularWriteLine(StoryText.Get("Défaite4", GlobalVariable.nomHero));
            AttendreContinuer();
        }
        else if(GlobalVariable.salleActuelle == 5)
        {
            MyMethods.RegularWriteLine(StoryText.Get("Défaite5", GlobalVariable.nomHero));
            AttendreContinuer();
        }
        MyMethods.SlowWriteLine(StoryText.Get("DéfaiteFinal", GlobalVariable.nomHero));
        AttendreContinuer();
        Environment.Exit(0);
    }
    public static void VictoireHero()
    {

    }
}