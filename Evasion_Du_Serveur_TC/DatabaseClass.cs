using Microsoft.Data.Sqlite;

namespace Evasion_Du_Serveur_TC
{
    internal class DatabaseClass
    {
        public static SqliteConnection databaseConnection = new SqliteConnection("DataSource=DatabaseEvasionServeur.db");
        
        public static void CreateDatabase()
        {
            databaseConnection.Open();
            var tableCmd = databaseConnection.CreateCommand();
            tableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Partie(
                ID INTEGER,
                Nom_Joueur TEXT NOT NULL,
                Nom_Hero TEXT NOT NULL,
                PV_Hero INTEGER NOT NULL,
                Deja_Perdu_PV INTEGER NOT NULL,
                Hache_Dans_Inventaire INTEGER NOT NULL,
                Hache_Utilisees INTEGER NOT NULL,
                ID_Salle INTEGER NOT NULL,
                PRIMARY KEY(ID AUTOINCREMENT),
                UNIQUE(Nom_Joueur),
                FOREIGN KEY(ID_Salle) REFERENCES Salle(ID)
            )STRICT;

            CREATE TABLE IF NOT EXISTS Salle(
                ID INTEGER,
                Nom_Salle TEXT NOT NULL,
                PRIMARY KEY(ID AUTOINCREMENT),
                UNIQUE(Nom_Salle)
            )STRICT;

            CREATE TABLE IF NOT EXISTS Enigmes(
                ID INTEGER,
                Question TEXT NOT NULL,
                Reponse_Correcte TEXT NOT NULL,
                Reponse_Fausse_1 TEXT NOT NULL,
                Reponse_Fausse_2 TEXT NOT NULL,
                ID_Salle INTEGER NOT NULL,
                PRIMARY KEY(ID AUTOINCREMENT),
                UNIQUE(Question),
                UNIQUE(Reponse_Correcte),
                FOREIGN KEY(ID_Salle) REFERENCES Salle(ID)
            )STRICT;

            CREATE TABLE IF NOT EXISTS Enigmes_Guardians(
                ID INTEGER,
                Question TEXT NOT NULL,
                Reponse_Correcte TEXT NOT NULL,
                Reponse_Fausse_1 TEXT NOT NULL,
                Reponse_Fausse_2 TEXT NOT NULL,
                ID_Salle INTEGER NOT NULL,
                PRIMARY KEY(ID AUTOINCREMENT),
                UNIQUE(Question),
                UNIQUE(Reponse_Correcte),
                FOREIGN KEY(ID_Salle) REFERENCES Salle(ID)
            )STRICT;

            CREATE TABLE IF NOT EXISTS Sauvegarder(
                ID_Partie INTEGER,
                ID_Salle INTEGER,
                PRIMARY KEY(ID_Partie, ID_Salle),
                FOREIGN KEY(ID_Partie) REFERENCES Partie(ID),
                FOREIGN KEY(ID_Salle) REFERENCES Salle(ID)
            )STRICT;";
            tableCmd.ExecuteNonQuery();
            databaseConnection.Close();
        }
        public static void FillDatabaseWithInitialValues()
        {
            databaseConnection.Open();
            var tableCmd = databaseConnection.CreateCommand();
            tableCmd.CommandText =
                @"INSERT OR IGNORE INTO Salle (Nom_Salle) VALUES ('Bureau'), ('Salle de repos'), ('Cour intérieure'), ('Couloir'), ('Salle des serveurs');

                INSERT OR IGNORE INTO Enigmes (Question, Reponse_Correcte, Reponse_Fausse_1, Reponse_Fausse_2, ID_Salle) Values
                    ('Quel type de donnée permet de stocker des nombres entier ?','Integer', 'String', 'Bool', 1),
                    ('Que permet une boucle FOR ?','Itérer un bout de code un nombre de fois précis', 'Préciser à quoi sert une partie de code', 'A représenter le nombre 4', 1),
                    ('Dans lequel de ces cas parle-t-on de concaténation ?', 'Coller ensemble des textes en format string', 'Additionner des nombres', 'Supprimer une base de donnée', 1),
                    ('Que permet une boucle WHILE ?','Itérer un bout de code un nombre de fois inconnu', 'Faire marcher un bout de code en parallèle à un autre', 'Uniquement rendre des saisies de données incassables', 1),
                    ('Quelle est la différence entre un type DOUBLE et un type FLOAT', 'Le type double stocke des chiffres à un plus grand degré de précision après la virgule', 'Ils sont identiques', 'Le type float stocke des chiffres à un plus grand degré de précision après la virgule', 1),
                    ('Quel est le nom entier du type BOOL en francais','Booléen','Booling','Boolvar', 1),
                    ('En C#, est il nécessaire de préciser le type d''une variable lors de sa déclaration?', 'Oui, c''est nécessaire', 'Non', 'Il n''est possible de déclarer des variables que en Python', 1),
                    ('Une boucle while(true) s''exécute combien de fois ?','Un nombre infini de fois sans forcer la sortie de la boucle', '1 fois', '4 fois car il y a 4 lettres dans true', 1),
                    ('Deux conditions IF peuvent elles être imbriquées l''une dans l''autre ?', 'Oui, elles le peuvent', 'Non', 'Uniquement si le language local du système est configuré en Portugais', 1),
                    ('Quel est le résultat de 17%3 ?', '2', '3', '3.4', 1),
                    ('En C#, quel opérateur logique représente OU ?', '||', '<>', 'OR', 1),
                    ('En C#, si (int a = 9; integer b = 10;), quel est le résultat de (b + a) ?', 'Une erreur, integer n''est pas un type utilisable en C#', '19', '21', 1),
                    ('A quoi sert un SWITCH CASE ?', 'Exécuter différents bouts de code en fonction de la valeur d''une variable', 'Changer de case dans un tableau Excel', 'Le SWITCH CASE n''existe pas', 1),
                    ('Que se passe-t-il si une condition IF est définie sans ELSE', 'La condition IF est testée et le code continue à s''exécuter', 'Le programme plante', 'Le programme tourne à l''infini en cherchant un ELSE', 1),
                    ('Quelle valeur a 0 quand traduit en BOOL ?', 'False', 'True', 'NULL', 1),
                    ('Quel est le numéro du premier indice d''un tableau', '0', '1', 'Les tableaux n''ont pas d''indices', 1),
                    ('Comment écrire (i = i+1) de façon raccourcie ?', 'i++', 'i+1', 'i>>1' , 1),

                    ('Lequel de ces instruments est un ''Instrument à vent'' ?', 'Trompette', 'Guitare', 'Harpe laser', 2),
                    ('Combien de musiciens composent un quatuor ?', 'Quatre', 'Seize', 'Quarante', 2),
                    ('Comment s''appelle chanter sans accompagnement instrumental ?', 'A capella', 'A piccante', 'Arrivederci', 2),
                    ('Qu''est ce qu''un solo dans une chanson ?', 'Quand un instrument prend le devant sur les autres', 'Une oeuvre n''utilisant qu''un seul instrument', 'Une chanson arrivant au numéro 1 des chartes', 2),
                    ('Qu''est ce qu''une note de musique ?', 'Un son avec une hauteur précise', 'Une quantification de la qualité d''une chanson donnée par les critiques musicaux', 'Le cout de production d''un album', 2),
                    ('Laquelle de ces trois notes n''existe pas ?', 'Ja', 'Fa', 'La', 2),
                    ('Lequel de ces trois formats de fichier peut traduire du son ?', 'mp3', 'txt', 'dds', 2),
                    ('Lequel de ces formats de fichier permet d''enregistrer des instructions musicales ?', 'midi', 'jpg', 'webp', 2),
                    ('Quel nom désigne de manière générale les instruments qui créent des sons à partir de signaux électriques ?', 'Synthétiseur', 'Moog', 'Multimètre', 2),
                    ('Lequel de ces instruments est un ''Instrument à corde'' ?', 'Guitare', 'Tambour', 'Triangle', 2),
                    ('Une basse est-elle une guitare ?', 'Oui, une basse est une guitare', 'Non, ce sont des instruments complètement différents', 'Ca dépend du nombre de cordes', 2),
                    ('Qu''est que l''autotune ?', 'Un logiciel permettant d''ajuster la hauteur de sons dans une chanson', 'Une chanson qui est assurée de faire plein de sous à son créateur', 'une technique vocale pour toujours sonner juste', 2),
                    ('Lequel de ces instruments est un ''Instrument à percussion'' ?', 'Batterie', 'Didjeridoo', 'Violon', 2),
                    ('D''ou vient le son d''une guitare électrique ?', 'Les vibrations des cordes sont détectées et transformées en un signal électrique transmis à un amplificateur', 'Les cordes sont électrifiées, ce qui produit le son caractéristique', 'Le principe est le même qu''une guitare acoustique, le son vient de la caisse de résonnance, les cordes en métal font la différence de son entre les deux instruments', 2),
                    ('Qu''est ce que la musique électronique ?', 'Un genre de musique incorporant des sons créés à partir d''appareils électroniques', 'C''est la musique créée par IA', 'Des chansons faites pour bercer les robots', 2),
                    ('Dans un séquenceur ou un lecteur musical, à quoi sert la fonction Boucle ?', 'Répéter automatiquement un passage ou une liste de lecture', 'Supprimer définitivement la piste audio', 'Lier deux pistes pour toujours être jouées l''une après l''autre', 2),
                    ('Quelle unité mesure couramment le débit d''un flux audio compressé ?', 'kbps', 'ppm', 'bpm', 2),
                    ('Sur une plateforme de streaming de chansons en ligne, que fait ce qui est communément référé en tant qu''Algorithme ? ', 'Analyser vos écoutes et proposer des chansons et artistes qui pourrait vous plaire', 'Précharger les chansons arrivant dans la playlist afin de ne pas avoir de pause entre les pistes', 'Empêcher les comptes sous contrôle parental d''écouter des chansons vulgaires ou choquantes', 2),
                    ('Comment s''appelle la technique de séparer différents sons ou instruments d''une même chanson sur plusieurs pistes ?', 'Le multipiste', 'Le croisé-chemin', 'Le trifecta', 2),
                    ('Que sont les canaux en audio ?', 'Les signaux sonores indépendants contenus dans un fichier', 'Les systèmes de création de musique sur ordinateur', 'Les librairies de sons libres de droit', 2)


                    ;

                 INSERT OR IGNORE INTO Enigmes_Guardians (Question, Reponse_Correcte, Reponse_Fausse_1, Reponse_Fausse_2, ID_Salle) VALUES
                    ('Que fait l''instruction break à l''intérieur d''une boucle ?', 'Elle interrompt immédiatement la boucle en cours', 'Elle recommence l''itération courante depuis le début', 'Elle met le programme en pause pendant une seconde', 1),
                    ('Que fait l''instruction continue à l''intérieur d''une boucle ?', 'Elle passe directement à l''itération suivante', 'Elle quitte définitivement la boucle', 'Elle relance le programme depuis la première ligne', 1),
                    ('Quel est le résultat de l''expression (true && false) || true en logique booléenne ?', 'true', 'false', 'Une erreur de compilation', 1),
                    ('En C#, quelle est la différence principale entre un type valeur (struct, int) et un type référence (class) ?', 'Le type valeur copie sa donnée, le type référence partage une référence vers l''objet', 'Le type référence ne peut jamais être nul', 'Le type valeur est toujours stocké sur le tas (heap)', 1),
                    ('Que se passe-t-il si on accède à un index hors limites d''un tableau en C# ?', 'Une exception IndexOutOfRangeException est levée', 'Le tableau s''agrandit automatiquement pour inclure l''index', 'La valeur retournée est toujours 0 sans erreur', 1),
                    ('Quel est le résultat de la division entière 7 / 2 en C# ?', '3', '3.5', '4', 1),
                    ('À quoi sert le mot-clé return dans une fonction ou méthode ?', 'Renvoie une valeur et met fin à l''exécution de la fonction', 'Déclare une variable globale accessible partout', 'Répète la fonction tant que la condition est vraie', 1),
                    ('Quelle est la différence entre l''opérateur == et l''opérateur = ?', '== compare deux valeurs, = affecte une valeur à une variable', '= compare deux valeurs, == affecte une valeur à une variable', 'Ils sont strictement équivalents dans la majorité des langages', 1),
                    ('Pourquoi utilise-t-on une boucle do...while plutôt qu''une boucle while ?', 'Pour exécuter le bloc au moins une fois avant de tester la condition', 'Pour garantir que la boucle s''arrête après dix itérations', 'Pour parcourir uniquement des tableaux à deux dimensions', 1),
                    ('En C#, que représente le mot-clé null affecté à une variable de type référence ?', 'L''absence de référence vers un objet en mémoire', 'La valeur numérique zéro', 'Une chaîne de caractères vide de longueur nulle', 1),
                    ('Quel est le rôle d''un paramètre dans une fonction ?', 'Recevoir une valeur passée lors de l''appel de la fonction', 'Sauvegarder définitivement un fichier sur le disque', 'Remplacer toutes les boucles par des conditions', 1),
                    ('Dans une structure switch, à quoi sert le bloc default ?', 'Exécuter un traitement si aucun cas (case) ne correspond', 'Initialiser la variable évaluée à zéro', 'Forcer l''exécution de tous les cas précédents', 1),
                    ('Quel est le résultat de !(5 > 10) ?', 'true', 'false', '5', 1),
                    ('Qu''est-ce que la portée (scope) d''une variable ?', 'La zone du code où la variable est accessible et utilisable', 'La taille maximale en octets que la variable peut occuper', 'La vitesse d''exécution de la variable dans le processeur', 1),
                    ('En C#, quel type numérique est le plus adapté pour stocker un montant monétaire précis ?', 'decimal', 'float', 'sbyte', 1),

                    ('Qu''est ce qu''un tempo ?', 'La vitesse globale d''une musique', 'Un instrument à percussion', 'Une signature rythmique', 2),
                    ('Qu''est ce qu''un riff en musique ?', 'Une courte progression répétée dans une chanson servant à accrocher l''écouteur ou supporter un solo', 'Une erreur d''enregistrement laissée sur le produit fini', 'Une sorte de logiciel permettant de nettoyer une piste audio de tout bruits et temps morts', 2),
                    ('Quelle différence distingue principalement une guitare basse électrique d''une guitare électrique standard ?', 'Elle est accordée une octave plus bas et joue généralement un rôle rythmique et harmonique grave', 'Elle fonctionne uniquement avec des cordes en nylon et sans amplificateur', 'Elle possède obligatoirement 12 cordes accordées à l''unisson', 2),
                    ('En musique, que désigne le terme « BPM » ?', 'Le nombre de battements par minute qui mesure le tempo', 'La bande passante maximale d''un câble audio', 'Le niveau de compression d''un fichier MP3', 2),
                    ('Quelle est la différence fondamentale entre un fichier WAV et un fichier MP3 ?', 'Le WAV est généralement non compressé tandis que le MP3 utilise une compression avec perte', 'Le MP3 ne peut contenir que des instruments à vent, contrairement au WAV', 'Le WAV est un format d''image vectorielle et le MP3 un format de partition', 2),
                    ('Dans un synthétiseur soustractif, à quoi sert un filtre ?', 'Atténuer certaines fréquences du signal sonore pour sculpter le timbre', 'Transformer un fichier MIDI en partition imprimable', 'Accorder automatiquement l''instrument sur la gamme de Do majeur', 2),
                    ('Qu''est-ce que la stéréophonie (son stéréo) en audio ?', 'La diffusion ou l''enregistrement sur deux canaux distincts pour créer une spatialisation', 'La lecture d''un morceau à double vitesse sans changer la hauteur', 'L''enregistrement d''une seule voix sans aucun effet', 2),
                    ('Pourquoi un signal MIDI n''est-il pas un enregistrement audio en soi ?', 'Il ne transporte que des instructions interprétées ensuite par un synthétiseur ou un sampleur', 'Il ne peut être lu que sur une cassette analogique', 'Il compresse la voix humaine en retirant les consonnes', 2),
                    ('En informatique audio, qu''appelle-t-on la Latence ?', 'Le délai entre une action et la perception du son qui en résulte', 'La résolution d''affichage de la fenêtre d''un logiciel', 'La capacité maximale d''un disque dur externe', 2),
                    ('Quel est le rôle d''un compresseur audio dans le mixage ?', 'Réduire l''écart entre les passages les plus forts et les plus faibles d''un signal', 'Supprimer tous les bruits de fond en remplaçant les silences par des notes', 'Convertir un fichier stéréo en fichier texte', 2),
                    ('Que signifie le Crescendo sur une partition ?', 'L''augmentation progressive de l''intensité sonore', 'Jouer de plus en plus lentement jusqu''à l''arrêt', 'Jouer chaque note de manière très courte et détachée', 2),
                    ('En audio numérique, que représente la profondeur de bits?', 'La précision de mesure de l''amplitude de chaque échantillon (liée à la dynamique et au bruit de fond)', 'Le nombre de pistes musicales pouvant être lues simultanément', 'La fréquence de rafraîchissement de l''écran d''ordinateur', 2),
                    ('Quelle est la différence entre la hauteur d''un son et son intensité ?', 'La hauteur dépend de la fréquence, tandis que l''intensité correspond au niveau sonore', 'L''intensité correspond au nom de la note et la hauteur au volume', 'Elles désignent exactement la même propriété physique d''une onde', 2),
                    ('Qu''est-ce qu''un Sample dans la production musicale moderne ?', 'Un court extrait audio enregistré ou découpé pouvant être rejoué, modifié ou déclenché', 'Un type de câble reliant deux enceintes passives', 'Une règle grammaticale propre aux paroles de chanson', 2),
                    ('À quoi sert une égalisation (EQ) sur une piste audio ?', 'Ajuster le niveau de différentes bandes de fréquences', 'Changer la langue des menus du logiciel audio', 'Protéger un fichier musical contre la copie', 2)
                    ;";
            tableCmd.ExecuteNonQuery();
            databaseConnection.Close();
        }

        public static Dictionary<string,object> ObtainRandomQuestion(int salle)
        {
            databaseConnection.Open();
            List<Dictionary<string, object>> listeEnigme = new List<Dictionary<string,object>>();
            int tableSize = -1;
            string SQLiteQuery = $"SELECT * FROM Enigmes WHERE ID_Salle = {salle};";
            using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
            {
                using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
                {
                    while (databaseReader.Read())
                    {
                        var ligneDeLaTable = new Dictionary<string, object>();

                        for (int i = 0; i < databaseReader.FieldCount; i++)
                        {
                            ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.GetValue(i);
                        }

                        listeEnigme.Add(ligneDeLaTable);
                        tableSize += 1;
                    }
                    databaseConnection.Close();
                    int idEnigmeChoisie = Random.Shared.Next(0, tableSize + 1);

                    return listeEnigme[idEnigmeChoisie];
                }
            }
            
        }
        public static Dictionary<string,object> ObtainRandomQuestionGuardians(int salle)
        {
            databaseConnection.Open();
            List<Dictionary<string, object>> listeEnigme = new List<Dictionary<string,object>>();
            int tableSize = -1;
            string SQLiteQuery = $"SELECT * FROM Enigmes_Guardians WHERE ID_Salle = {salle};";
            using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
            {
                using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
                {
                    while (databaseReader.Read())
                    {
                        var ligneDeLaTable = new Dictionary<string, object>();

                        for (int i = 0; i < databaseReader.FieldCount; i++)
                        {
                            ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.GetValue(i);
                        }

                        listeEnigme.Add(ligneDeLaTable);
                        tableSize += 1;
                    }
                    databaseConnection.Close();
                    int idEnigmeChoisie = Random.Shared.Next(0, tableSize + 1);

                    return listeEnigme[idEnigmeChoisie];
                }
            }
            
        }
        public static string ObtainRoomName()
        {
            databaseConnection.Open();
            List<Dictionary<string, object>> listeSalle = new List<Dictionary<string,object>>();
            string SQLiteQuery = $"SELECT * FROM Salle WHERE ID = {GlobalVariable.salleActuelle};";
            using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
            {
                using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
                {
                    while (databaseReader.Read())
                    {
                        var ligneDeLaTable = new Dictionary<string, object>();

                        for (int i = 0; i < databaseReader.FieldCount; i++)
                        {
                            ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.GetValue(i);
                        }

                        listeSalle.Add(ligneDeLaTable);
                    }
                    databaseConnection.Close();

                    return listeSalle[0]["Nom_Salle"].ToString();
                }
            }
            
        }

        public static void CréerNouvellePartie(string nomJoueur, string nomHero)
        {
            databaseConnection.Open();
            var tableCmd = databaseConnection.CreateCommand();
            tableCmd.CommandText = @$"INSERT INTO Partie
                                   SET (Nom_Joueur, Nom_Hero, PV_Hero, Deja_Perdu_PV, Hache_Dans_Inventaire, Hache_Utilisees)
                                   VALUES (@NomJoueur, @NomHero,@PV_Hero, @DejaPerduPV, @HacheDansInventaire, @HacheUtilisees);";
            tableCmd.Parameters.AddWithValue("@NomJoueur", nomJoueur);
            tableCmd.Parameters.AddWithValue("@NomHero", nomHero);
            tableCmd.Parameters.AddWithValue("@PV_Hero", 3);
            tableCmd.Parameters.AddWithValue("@DejaPerduPV", 0);
            tableCmd.Parameters.AddWithValue("@HacheDansInventaire", 0);
            tableCmd.Parameters.AddWithValue("@HacheUtilisees", 0);

            tableCmd.ExecuteNonQuery();
            databaseConnection.Close();
        }
        public static void EnregistrerPartie(string nomJoueur, string nomHero, string salle, int pvRestant, int hacheObtenue, int hacheUtilisee)
        {
            databaseConnection.Open();
            var tableCmd = databaseConnection.CreateCommand();
            tableCmd.CommandText = $"UPDATE Partie SET (PV_Hero = {pvRestant}, Hache_Obtenue = {hacheObtenue}, Hache_Utilisee = {hacheUtilisee}, ID_Salle = {salle}) WHERE Nom_Hero = @nomHero AND Nom_Joueur = @nomJoueur;";
            tableCmd.Parameters.AddWithValue("@nomJoueur", nomJoueur);
            tableCmd.Parameters.AddWithValue("@nomHero", nomHero);

            tableCmd.ExecuteNonQuery();
            databaseConnection.Close();
        }
        public static void ChargerPartie(string nomJoueur, string nomHero)
        {
            databaseConnection.Open();
            var listeObjetDansTable = new Dictionary<string, object>();
            var SQLiteQuery = $"Select * FROM Partie WHERE Nom_Hero = {nomHero} AND Nom_Joueur = {nomJoueur};";

            using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
            {
                using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
                {
                    while (databaseReader.Read())
                    {
                        var ligneDeLaTable = new Dictionary<string, object>();

                        for (int i = 0; i < databaseReader.FieldCount; i++)
                        {
                            ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.GetValue(i);
                        }

                        listeObjetDansTable = ligneDeLaTable;
                    }
                    databaseConnection.Close();
                    GlobalVariable.nomHero = listeObjetDansTable["Nom_Hero"].ToString();
                    GlobalVariable.pvRestant = Convert.ToInt32(listeObjetDansTable["PV_Hero"]);
                    GlobalVariable.dejaPerduPV = MyMethods.ChangerIntEnBool(Convert.ToInt32(listeObjetDansTable["Deja_Perdu_PV"]));
                    GlobalVariable.salleActuelle = (Convert.ToInt32(listeObjetDansTable["ID_Salle"]));
                }
            }

            databaseConnection.Close();
        }
    }
}
