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
                ('Que sont les canaux en audio ?', 'Les signaux sonores indépendants contenus dans un fichier', 'Les systèmes de création de musique sur ordinateur', 'Les librairies de sons libres de droit', 2),

                ('Quel language informatique partage son nom avec un serpent ?', 'Python', 'Basic', 'Cobra', 3),
                ('Quel animal sert de mascotte à Linux ?', 'Un pingouin', 'Une chauve-souris', 'Une baleine', 3),
                ('Quel périphérique informatique servant à utiliser un curseur partage son nom avec un petit rongeur ?', 'Une souris', 'Un tapir', 'Un hérisson', 3),
                ('Lequel de ces animaux est un bovidé ?', 'Le taureau', 'Le chien', 'Le pic-vert', 3),
                ('Lequel de ces animaux est un ongulé ?', 'La biche', 'Le dauphin', 'La moufette', 3),
                ('Lequel de ces animaux fait parti de la famille des chats ?', 'La panthère', 'Le panda', 'Le koala', 3),
                ('Quelle multinationale de l''informatique utilise une pomme pour son logo ?', 'Apple', 'IBM', 'Samsung', 3),
                ('Quel programme de base de donnée utilise une feuille verte comme logo ?', 'MongoDB', 'DBBrowser', 'MySQL', 3),
                ('Quel technique de structuration de donnée porte un nom partageant son origine avec des végétaux très communs ?', 'L''arborescence', 'Le buissonnage', 'Le feuilletage', 3),
                ('Quel réseau social très connu tient son nom du bruit que font les oiseaux ?', 'Twitter', 'Facebook', 'Snapchat', 3),
                ('Quel structure produites par certaines araignées partage son nom avec l''internet ?', 'La toile', 'Le pédipalpe', 'Le tunnel', 3),
                ('Quelle classe d''animaux partage son nom anglais avec les défauts rencontrés durant l''utilisation des machines ou de leurs programmes ?', 'Les insectes', 'Les félins', 'Les mammifères', 3),
                ('Comment appelle-t-on le cœur d''une structure de données ?', 'La racine', 'Le chat', 'Le jardin', 3),
                ('Quel type de programme malveillant se propage d''un ordinateur à un autre via le réseau de manière autonome', 'Un ver', 'Une taupe', 'Un lézard', 3),
                ('Quel navigateur incorpore un renard dans son logo ?', 'Firefox', 'Brave', 'Safari', 3),
                ('Quel navigateur incorpore un lion dans son logo ?', 'Brave', 'Firefox', 'Opera', 3),
                ('Laquelle de ces plantes est une plante grimpante ?', 'Le lierre', 'Le pissenlit', 'Le magnolia', 3),
                ('Laquelle de ces trois choses n''est pas une plante', 'Un cèpe', 'Une rose', 'Une orchidée', 3),

                ('Que signifie PC ?', 'Personal Computer', 'Physical Calculator', 'Premium Congregator', 4),
                ('Que signifie RAM ?', 'Random Access Memory', 'Real Access Media', 'Reverted Access Multiple', 4),
                ('Que signifie ROM ?', 'Read Only Memory', 'Real Order Media', 'Rim Ordinate Manual', 4),
                ('Qu''est ce qu''un firewall ?', 'Un pare-feu', 'Une box internet', 'Une clé USB', 4),
                ('Que signifie USB ?', 'Universal Serial Bus', 'United States of Bureautique', 'Unauthorized Selected Business', 4),
                ('Qu''est ce qu''un HDD ?', 'Hard Disk Drive', 'Hard Drive Divinity', 'Handle Direct Divert', 4),
                ('Qu''est ce qu''un SSD ?', 'Solid State Drive', 'Selected Similar Disk', 'Simulated Sand Divider', 4),
                ('Qu''est ce qu''un OS ?', 'Operating System', 'Original Sim', 'Ordinated Selector', 4),
                ('Que signifie ''Prendre un screenshot'' ?', 'Prendre une photo interne de ce qui est affiché sur un écran', 'Allumer un moniteur de PC', 'Enregistrer un fichier au format PNG', 4),
                ('Qu''est ce qu''un livestream ?', 'Un flux vidéo en direct', 'Un système de watercooling sur un PC', 'Un système d''exploitation', 4),
                ('Que signifie SQL ?', 'Structured Query Language', 'Subordinated Quantitative Library', 'Serial Quantum Listener', 4),
                ('Qu''est ce que le CRUD dans le cadre d''une base de donnée ?', 'Toutes les fonctions permettant de créer, modifier, lire et supprimer des données', 'Un diagramme d''action', 'L''ensemble des cardinalités reliant les tables de la base de donnée', 4),
                ('Que signifie IDE ?', 'Integrated Development Environment', 'Initial Dev Engineering', 'Integral Debugging Editor', 4),
                ('Que fait une jointure FULL OUTER en SQL ?', 'Elle joint toutes les données de deux table, même en présence de donnée NULL', 'Elle joint avec l''entièreté d''une des deux tables choisies', 'Elle joint uniquement sur les donnée répétées sur les deux tables', 4),
                ('Que signifie PDF ?', 'Portable Document Format', 'Polyvalent Digital File', 'Pan-Divided Folder', 4),
                ('Comment s''appelle un cheval de Troie en anglais ?', 'Trojan Horse', 'Troy''s Horse', 'Troie Virus', 4),
                ('Comment s''appelle l''interrupteur permettant d''arrêter immédiatement une machine en cas d''urgence ?', 'Killswitch', 'End Button', 'Hard Reset', 4),
                ('Comment s''appelle le type PILE en anglais ?', 'Stack', 'Pyle', 'Slot', 4),
                ('Que signifie PNG ?', 'Portable Network Graphics', 'Physical Noted Gimmick', 'Panasonic New Graphmode', 4),
                ('Que signifie GIF ?', 'Graphics Interchange Format', 'Generated Interchangeable File', 'Great Integrated Firewall', 4),
                ('Qu''est ce qu''un Wireframe dans le cadre de design d''interface ?', 'Une version de l''interface envisagée avec un niveau de détail faible ', 'Un format de fichier permettant d''enregistrer des maquettes d''interfaces', 'Une interface complète et prête à être déployée', 4),

                ('Quelle est la planète la plus proche du Soleil ?', 'Mercure', 'Vénus', 'Mars', 5),
                ('Quel est l''océan le plus vaste de la Terre ?', 'L''océan Pacifique', 'L''océan Atlantique', 'L''océan Indien', 5),
                ('Combien de minutes compte une heure ?', '60', '100', '24', 5),
                ('Quel gaz les plantes absorbent-elles principalement pour réaliser la photosynthèse ?', 'Le dioxyde de carbone (CO2)', 'L''oxygène', 'L''hélium', 5),
                ('En quelle année l''Homme a-t-il posé le pied sur la Lune pour la première fois ?', '1969', '1959', '1979', 5),
                ('Quel est l''ingrédient principal du guacamole ?', 'L''avocat', 'La mangue', 'La courgette', 5),
                ('Quel pays a pour capitale Tokyo ?', 'Le Japon', 'La Corée du Sud', 'La Thaïlande', 5),
                ('À quelle température l''eau bout-elle généralement au niveau de la mer (pression normale) ?', '100 °C', '50 °C', '0 °C', 5),
                ('Quel métal est liquide à température ambiante ?', 'Le mercure', 'Le fer', 'L''aluminium', 5),
                ('Combien y a-t-il de couleurs principales dans l''arc-en-ciel traditionnellement citées ?', '7', '5', '9', 5),
                ('Quel est le plus long fleuve d''Europe selon la plupart des classifications ?', 'La Volga', 'La Seine', 'Le Tage', 5),
                ('Quel organe humain pompe le sang dans tout le corps ?', 'Le cœur', 'Les poumons', 'Les reins', 5),
                ('Quel continent abrite le désert du Sahara ?', 'L''Afrique', 'L''Asie', 'L''Australie', 5),
                ('Quel est le symbole chimique de l''or ?', 'Au', 'Ag', 'Fe', 5),
                ('Quel instrument utilise-t-on pour observer les étoiles et les planètes à distance ?', 'Le télescope', 'Le stéthoscope', 'Le baromètre', 5),
                ('Quel peintre a réalisé La Nuit étoilée ?', 'Vincent van Gogh', 'Claude Monet', 'Pablo Picasso', 5),
                ('Quel est l''élément chimique le plus abondant dans l''Univers observable ?', 'L''hydrogène', 'L''oxygène', 'Le carbone', 5),
                ('Dans la mythologie grecque, quel dieu règne sur les océans ?', 'Poséidon', 'Apollon', 'Hermès', 5),
                ('Quelle est la capitale de l''Australie ?', 'Canberra', 'Sydney', 'Dublin', 5),
                ('Combien de côtés possède un hexagone régulier ?', '6', '5', '8', 5),
                ('Quel écrivain français a publié Les Misérables en 1862 ?', 'Victor Hugo', 'Émile Zola', 'Gustave Flaubert', 5),
                ('Quel est l''animal terrestre le plus rapide en course ?', 'Le guépard', 'L''antilope', 'Le lévrier', 5),
                ('Quelle planète du Système solaire possède un système d''anneaux particulièrement visible ?', 'Saturne', 'Uranus', 'Mars', 5),
                ('Quel pays a offert la statue de la Liberté aux États-Unis ?', 'La France', 'Cuba', 'L''Espagne', 5),
                ('Quel est le nom de la galaxie dans laquelle se situe la Terre ?', 'La Voie lactée', 'Andromède', 'Le Système Solaire', 5),
                ('Combien de joueurs composent une équipe de football sur le terrain (gardien inclus) ?', '11', '9', '12', 5),
                ('Quel est le plus grand mammifère vivant sur Terre ?', 'La baleine bleue', 'L''éléphant d''Afrique', 'Le diable de Tazmanie', 5),
                ('Quelle langue est la plus parlée au monde en nombre de locuteurs natifs ?', 'Le mandarin', 'L''espagnol', 'L''anglais', 5),
                ('Quel scientifique a formulé la théorie de la relativité restreinte et générale ?', 'Albert Einstein', 'Isaac Newton', 'Robert Galilée', 5),
                ('Quelle mer sépare l''Europe de l''Afrique du Nord ?', 'La mer Méditerranée', 'La mer Noire', 'La mer Baltique', 5),
                ('Quel instrument de mesure indique la pression atmosphérique ?', 'Le baromètre', 'L''hygromètre', 'Le manomètre', 5),
                ('En quelle année a eu lieu la chute du mur de Berlin ?', '1989', '1898', '1998', 5),
                ('Quel est l''arbre dont le fruit est le gland ?', 'Le chêne', 'Le bouleau', 'Le cyprès', 5),
                ('Quel matériau traditionnel sert à fabriquer le verre ?', 'La silice (sable)', 'Le gypse', 'Le mica', 5),
                ('Quelle est la monnaie officielle du Royaume-Uni ?', 'La livre sterling', 'L''euro', 'Le franc Anglais', 5),
                ('Quel sens est principalement associé à la cochlée de l''oreille interne ?', 'L''ouïe', 'L''odorat', 'Le goût', 5),
                ('Quel monument célèbre de Rome est un amphithéâtre antique ?', 'Le Colisée', 'Le Panthéon', 'La fontaine de Trevi', 5),
                ('Combien de jours compte une année bissextile dans le calendrier grégorien ?', '366', '365', '364', 5),
                ('Quel est le nom de l''échelle utilisée pour mesurer la magnitude des séismes ?', 'L''échelle de Richter', 'L''échelle de Beaufort', 'L''échelle de Mohs', 5),
                ('Quel pays est célèbre pour le Machu Picchu ?', 'Le Pérou', 'Le Chili', 'La Colombie', 5),
                ('Quelle est la couleur principale du Pokémon Pikachu ?','Jaune', 'Noir', 'Rouge'),
                ('En informatique, quel système de numération utilise uniquement les chiffres 0 et 1 ?', 'Le système binaire', 'Le système octogonal', 'Le système décimal', 5),
                ('Quel est le rôle d''un compilateur ?', 'Traduire du code source en code machine ou intermédiaire exécutable', 'Nettoyer la poussière des ventilateurs', 'Afficher des pages HTML dans un navigateur', 5),
                ('Qu''est-ce qu''une variable d''environnement ?', 'Une paire clé-valeur accessible au système ou aux processus (ex. : PATH)', 'Un composant matériel soudé sur le GPU', 'Un type de fichier audio compressé', 5),
                ('En sécurité informatique, que désigne l''authentification multifacteur (MFA) ?', 'Combiner au moins deux preuves d''identité distinctes pour accéder à un compte', 'Utiliser le même mot de passe sur tous les sites', 'Désactiver le pare-feu pendant une mise à jour', 5),
                ('Quel langage est principalement utilisé pour structurer le contenu d''une page web ?', 'HTML', 'SQL', 'Bash', 5),
                ('Qu''est-ce qu''un cache mémoire ?', 'Une zone de stockage rapide gardant des données fréquemment réutilisées', 'Un logiciel de compression d''archives ZIP', 'Un câble reliant un écran à une prise secteur', 5),
                ('En programmation, que signifie le terme « récursivité » ?', 'Une fonction qui s''appelle elle-même jusqu''à une condition d''arrêt', 'L''exécution simultanée de deux programmes sur deux PC', 'La conversion d''un entier en chaîne de caractères', 5)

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
                ('À quoi sert une égalisation (EQ) sur une piste audio ?', 'Ajuster le niveau de différentes bandes de fréquences', 'Changer la langue des menus du logiciel audio', 'Protéger un fichier musical contre la copie', 2),

                ('Quel animal est célèbre dans la méthode du « canard en plastique » (rubber duck debugging) utilisée par les développeurs pour repérer un bug ?', 'Le canard', 'Le castor', 'Le caméléon', 3),
                ('En algorithmique, quelle structure de données arborescente utilise deux couleurs inspirées de la nature pour rester équilibrée ?', 'L''arbre rouge-noir', 'L''arbre écorce-sève', 'L''arbre feuille-racine', 3),
                ('En intelligence artificielle et optimisation, quel mécanisme s''inspire du déplacement collectif d''un banc d''oiseaux ou d''un essaim ?', 'L''optimisation par essaim particulaire', 'Le tri par dormance', 'La compilation par migration', 3),
                ('Quel mammifère marin utilise l''écholocation pour se repérer, un principe proche du sonar dans la détection de signaux ?', 'Le dauphin', 'Le dugong', 'L''otarie à crinière', 3),
                ('Parmi ces végétaux, lequel est un gymnosperme (à graines non enfermées dans un fruit) plutôt qu''un angiosperme ?', 'Le pin sylvestre', 'Le pommier', 'Le coquelicot', 3),
                ('À quel ordre de mammifères appartiennent les chauves-souris, les seuls mammifères capables d''un vol actif soutenu ?', 'Les chiroptères', 'Les marsupiaux', 'Les ongulés', 3),
                ('En gestion de projets logiciels, qu''appelle-t-on un « arbre de dépendances » ?', 'La représentation hiérarchique des bibliothèques et paquets dont dépend un programme', 'La liste des fichiers supprimés lors d''une compilation', 'Le schéma physique des câbles réseau d''un bâtiment', 3),
                ('En botanique, quel tissu conducteur transporte principalement la sève brute (eau et sels minéraux) des racines vers les feuilles ?', 'Le xylème', 'Le phloème', 'L''épiderme', 3),
                ('En programmation orientée objet, que désigne la redéfinition (override) d''une méthode héritée d''une classe parente ?', 'Fournir une nouvelle implémentation dans une classe enfant pour la même signature de méthode', 'Supprimer définitivement la classe parente du programme', 'Transformer automatiquement une variable entière en chaîne de caractères', 3),
                ('Quel animal australien est un monotrème, c''est-à-dire un mammifère qui pond des œufs ?', 'L''ornithorynque', 'Le koala', 'Le diable de Tasmanie', 3),
                ('Dans un arbre binaire de recherche (ABR), quelle règle organise généralement les valeurs autour d''un nœud ?', 'Les clés plus petites sont à gauche et les plus grandes à droite', 'Chaque nœud doit avoir exactement trois enfants', 'La racine contient toujours la somme de toutes les feuilles', 3),
                ('Pourquoi les champignons (comme le cèpe) ne sont-ils plus classés parmi les plantes en classification moderne ?', 'Ils forment un règne distinct (Fungi) et ne pratiquent pas la photosynthèse', 'Ils se reproduisent uniquement par graines à fleurs', 'Ils possèdent un système nerveux central et des muscles', 3),
                ('En sécurité informatique, qu''est-ce qui distingue principalement un « ver » (worm) d''un virus classique ?', 'Il peut se propager de manière autonome sur le réseau sans nécessiter d''infecter un fichier hôte', 'Il n''agit que sur les cartes graphiques', 'Il corrige automatiquement les failles d''un système', 3),
                ('En écologie, qu''appelle-t-on la « niche écologique » d''une espèce ?', 'L''ensemble de son rôle fonctionnel, de ses ressources et de ses interactions dans l''écosystème', 'Uniquement l''arbre dans lequel l''animal fait son nid', 'La vitesse maximale de déplacement d''une population', 3),
                ('En algorithmique sur les graphes et les arbres, que fait un parcours en profondeur (DFS) ?', 'Il explore une branche jusqu''à son extrémité avant de revenir en arrière (backtracking)', 'Il visite tous les nœuds niveau par niveau en partant de la racine', 'Il trie les valeurs d''un tableau par ordre alphabétique', 3),
                ('En biologie végétale, qu''est-ce que la polyploïdie, fréquente chez certaines plantes cultivées comme le blé ?', 'La possession de plus de deux jeux complets de chromosomes', 'L''absence totale de chlorophylle dans les tiges', 'La germination des graines uniquement en hiver', 3),
                ('En réseau informatique, quel système associe un nom de domaine lisible (souvent inspiré d''un animal, d''une plante ou d''une marque) à une adresse IP ?', 'Le DNS', 'Le CSS', 'Le JSON', 3),
                ('Lequel de ces animaux est un arthropode doté d''un exosquelette et de pattes articulées ?', 'La mante religieuse', 'La salamandre', 'L''escargot de Bourgogne', 3),

                ('What does DNS stand for?', 'Domain Name System', 'Digital Network Server', 'Dynamic Node Switch', 4),
                ('What does HTTPS stand for?', 'HyperText Transfer Protocol Secure', 'High Transfer Textual System', 'Host Transmission Protocol Safe', 4),
                ('What does API stand for?', 'Application Programming Interface', 'Automated Program Index', 'Applied Protocol Instance', 4),
                ('What does JSON stand for?', 'JavaScript Object Notation', 'Joined Server Object Network', 'Journalized Syntax Object Node', 4),
                ('What does CI/CD stand for?', 'Continuous Integration / Continuous Delivery', 'Code Inspection / Core Deployment', 'Centralized Interface / Cloud Database', 4),
                ('What does ACID stand for in the context of databases?', 'Atomicity, Consistency, Isolation, Durability', 'Access, Compression, Indexing, Distribution', 'Audit, Control, Integration, Deployment', 4),
                ('What does SSH stand for?', 'Secure Shell', 'System Socket Handler', 'Session Storage Hub', 4),
                ('What does VPN stand for?', 'Virtual Private Network', 'Verified Proxy Node', 'Variable Packet Navigator', 4),
                ('What does GPU stand for?', 'Graphics Processing Unit', 'General Pipeline Utility', 'Global Pixel Unit', 4),
                ('What does CPU stand for?', 'Central Processing Unit', 'Core Program Utility', 'Control Path Unit', 4),
                ('What is the main difference between an NVMe SSD and a standard SATA SSD?', 'It uses the PCIe bus for significantly higher throughput', 'It relies solely on magnetic platters', 'It cannot store an operating system', 4),
                ('In a computer network, what is the main role of a router?', 'Directing data packets between different networks', 'Converting an analog signal into music', 'Compiling source code into binary', 4),
                ('In SQL, what is the main difference between DELETE and TRUNCATE?', 'DELETE can filter with WHERE and logs row by row, while TRUNCATE clears the table more broadly', 'TRUNCATE changes column types without deleting rows', 'DELETE permanently deletes the entire database', 4),
                ('What is a prepared statement in SQL?', 'A query that separates SQL structure from parameters to prevent SQL injection', 'An automated backup run every night', 'A join that ignores indexes', 4),
                ('What does DOM stand for in web development?', 'Document Object Model', 'Data Output Module', 'Dynamic Overlay Manager', 4),
                ('What does CORS stand for in a web browser?', 'Cross-Origin Resource Sharing', 'Client Output Routing System', 'Cached Object Request Service', 4),
                ('In UI/UX design, what is the main difference between a wireframe and an interactive prototype?', 'A wireframe is a static structural layout, while a prototype simulates user flows and interactions', 'A prototype is strictly a text document with no visuals', 'A wireframe already contains final production code', 4),
                ('What is a deadlock in concurrent programming?', 'Two or more processes wait on each other and remain blocked indefinitely', 'A virus that wipes the motherboard BIOS', 'An infinite loop that uses no CPU', 4),
                ('What does SEO stand for?', 'Search Engine Optimization', 'System Event Orchestrator', 'Secure Encryption Overlay', 4),
                ('What does ASCII stand for?', 'American Standard Code for Information Interchange', 'Automated System Control Input Index', 'Advanced Server Compression Interface', 4),
                ('In version control (such as Git), what does a rebase do compared to a merge?', 'It reapplies a series of commits on top of another branch to linearize history', 'It permanently deletes all feature branches', 'It compresses the repository into a ZIP archive', 4),

                ('Dans les jeux vidéo Pokémon, quelle est l''immunité de type du Pokémon Spiritomb (type Spectre / Ténèbres) ?', 'Les attaques de type Normal, Combat et Psy', 'Les attaques de type Fée, Eau et Vol', 'Les attaques de type Acier, Glace et Roche', 5),
                ('Quelle est la différence fondamentale entre un rhum agricole et un rhum traditionnel (ou industriel) ?', 'Le rhum agricole est distillé à partir de pur jus de canne frais, le rhum traditionnel à partir de mélasse', 'Le rhum agricole est vieilli uniquement sous terre, le rhum traditionnel en plein air', 'Le rhum agricole est fabriqué avec de la betterave sucrière, le rhum traditionnel avec de la canne à sucre', 5),
                ('Quel traité, signé en 1648, a mis fin à la guerre de Trente Ans en Europe ?', 'Les traités de Westphalie', 'Le traité de Tordesillas', 'Le traité de Versailles', 5),
                ('En physique, quel principe affirme qu''il est impossible de connaître simultanément et avec une précision infinie la position et la quantité de mouvement d''une particule ?', 'Le principe d''incertitude d''Heisenberg', 'Le principe d''exclusion de Pauli', 'La loi de Lenz', 5),
                ('Quelle est la capitale de la Nouvelle-Zélande ?', 'Wellington', 'Auckland', 'Christchurch', 5),
                ('Quel architecte a conçu la coupole de la cathédrale Santa Maria del Fiore à Florence ?', 'Filippo Brunelleschi', 'Michel-Ange', 'Léonard de Vinci', 5),
                ('En biologie cellulaire, quel organite est principalement responsable de la production d''ATP via la respiration cellulaire ?', 'La mitochondrie', 'L''appareil de Golgi', 'Le lysosome', 5),
                ('Quel est le seul métal capable de dissoudre l''or pur lorsqu''il est mélangé à de l''acide chlorhydrique pour former de l''eau régale ?', 'L''acide nitrique (ce n''est pas un métal mais un acide)', 'Le mercure liquide', 'L''acide sulfurique', 5),
                ('Quel roman de science-fiction de Frank Herbert se déroule principalement sur la planète désertique Arrakis ?', 'Dune', 'Fondation', 'Hypérion', 5),
                ('En astronomie, comment appelle-t-on le point de l''orbite d''une planète le plus proche du Soleil ?', 'Le périhélie', 'L''aphélie', 'Le périgée', 5),
                ('Quel fleuve traverse la ville de Budapest, en Hongrie ?', 'Le Danube', 'Le Rhin', 'L'Eure', 5),
                ('En économie, qu''appelle-t-on la « stagflation » ?', 'La combinaison d''une inflation élevée et d''une stagnation économique (avec fort chômage)', 'Une baisse généralisée et durable des prix accompagnée d''une forte croissance', 'L''augmentation rapide du taux de change d''une monnaie', 5),
                ('Quel peintre a réalisé Guernica ?', 'Pablo Picasso', 'Salvador Dalí', 'Francisco de Goya', 5),
                ('En chimie, quel est le numéro atomique du carbone ?', '6', '12', '8', 5),
                ('Quel empire antique avait pour capitale Persépolis ?', 'L''Empire achéménide (perse)', 'L''Empire babylonien', 'L''Empire hittite', 5),
                ('En médecine, que mesure un oxymètre de pouls ?', 'La saturation en oxygène dans le sang (SpO2) et la fréquence cardiaque', 'La pression artérielle systolique', 'Le taux de glycémie à jeun', 5),
                ('Quel instrument de musique à vent en bois possède la tessiture la plus grave parmi les instruments de base de la famille des bois ?', 'Le contrebasson', 'Le cor anglais', 'La clarinette piccolo', 5),
                ('Quel est le point le plus bas des océans de la Terre, situé dans la fosse des Mariannes ?', 'Challenger Deep', 'La fosse de Porto Rico', 'Le bassin de Java', 5),
                ('Dans la mythologie nordique, quel est le nom du frêne géant qui relie les neuf mondes ?', 'Yggdrasil', 'Bifröst', 'Valhalla', 5),
                ('En cinéma, quel réalisateur a dirigé 2001, l''Odyssée de l''espace (1968) ?', 'Stanley Kubrick', 'Ridley Scott', 'Steven Spielberg', 5),
                ('Quelle est l''unité du Système international utilisée pour mesurer la résistance électrique ?', 'L''ohm', 'Le farad', 'Le tesla', 5),
                ('Quel pays est traversé par la plus grande partie de la chaîne de montagnes du Caucase ?', 'La Russie (ainsi que la Géorgie et l''Azerbaïdjan)', 'La Norvège', 'La Roumanie', 5),
                ('Quel scientifique a découvert la pénicilline en 1928 ?', 'Alexander Fleming', 'Louis Pasteur', 'Robert Koch', 5),
                ('Dans le jeu d''échecs, qu''est-ce qu''une « prise en passant » ?', 'Une capture spéciale d''un pion adverse qui vient d''avancer de deux cases depuis sa position de départ', 'La possibilité pour la dame de sauter par-dessus un fou', 'Un échange simultané entre le roi et la tour', 5),
                ('Quel roi de France a fait révoquer l''édit de Nantes en 1685 par l''édit de Fontainebleau ?', 'Louis XIV', 'Louis CII', 'Henri I', 5),
                ('En anatomie humaine, quel os est le plus long et le plus résistant du squelette ?', 'Le fémur', 'L''humérus', 'Le tibia', 5),
                ('Quel langage de balisage est spécifiquement conçu pour décrire des données structurées de manière hiérarchique et auto-descriptive avec des balises personnalisées ?', 'XML', 'CSS', 'Markdown', 5)
               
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
