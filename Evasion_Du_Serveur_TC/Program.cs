using Evasion_Du_Serveur_TC;
using System.Numerics;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;
        Console.ForegroundColor = ConsoleColor.DarkGreen;

        DatabaseClass.CreateDatabase();
        DatabaseClass.FillDatabaseWithInitialValues();

        // Syntaxe =>  MyMethods.SlowWriteLine(StoryText.Get("CléDuTexte", GlobalVariable.heroName si besoin));

        Intro.JeuIntro();

        Salle_1.JeuSalle1();



    }
}