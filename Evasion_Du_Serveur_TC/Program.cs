using Evasion_Du_Serveur_TC;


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

        Salle_2.JeuSalle2();

        Salle_3.JeuSalle3();

        Salle_4.JeuSalle4();

    }
}