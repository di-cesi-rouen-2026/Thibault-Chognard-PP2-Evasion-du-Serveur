using System;
using System.Collections.Generic;
using System.Text;

namespace Evasion_Du_Serveur_TC
{
    internal class StoryText
    {
        private static readonly Dictionary<string, string> textes = new()
        {
            ["PrendreDegat1"] = "\"Ahhh, voilà ce que à quoi je m'attendais !\"\n"+
                "Un instant seulement après avoir choisi une réponse, {0} ressent un choc électrique brutal.\n" +
                "\"Ca pique, n'est-ce pas ? Tu comprends maintenant que je ne veux que ton bien quand je te dit d'abandonner, ahahaha !\"\n" +
                "{0} sent qu'il ne sera pas possible de survivre à beaucoup plus d'erreur...\n",

            ["PrendreDegat2"] = "AIE ! Mauvais choix !\n"+
                "{0} est encore victime d'un choc électrique violent, tordant son corps à ses limites et l'empéchant de respirer plusieurs secondes.\n" +
                "La douleur est grande mais il n'est pas question d'abandonner.\n",

            ["PrendreDegat3"] = "Un choc plus vif encore déferle à travers le corps de {0}.\n"+
                "La vision est dérobée à {0}, mais ce coup-ci, elle ne revient pas.\n" +
                "{0} s'effondre, sans vie.\n",



            ["Intro1"] = "Est ce l'intérieur du datacenter du CESI ?\n" +
                "L'endroit semble avoir été saccagé.\n" +
                "Des placards et casiers sont éparpillés, certains renversés.\n" +
                "Des cables et autres appareils électroniques couvrent le sol.",

            ["Intro2"] = "{0} sent qu'il faut sortir d'ici au plus vite.\n" +
                 "Cette salle n'a qu'une seule porte de sortie.\n" +
                 "C'est une grande porte métallique, un terminal d'accès est fixé au mur.",

            ["CasierFouiller"] ="{0} fouille les casiers et placards.\n" +
                "Il ne semble n'y avoir rien d'utile dans les premiers ...\n" +
                "Ni dans les suivants ...\n" +
                "Oh ! Le dernier placard contient une hache de pompier !\n" +
                "Hmmm ... C'est du plastique.\n" +
                "Ca reste relativement solide, et faute de mieux, {0} prend la hache.",

            ["ApprocheTerminalSalle1"] = "{0} s'approche du terminal et celui-ci s'allume immédiatement.\n" +
                "Une voix robotique résonne dans la pièce :\n" +
                "\"喔，哈囉！看到你還活著，我很驚訝。\"",

            ["ApprocheTerminalSalle1.2"] = "La voix se tait et, en réponse à la confusion visible sur le visage de {0}, reprend quelques secondes plus tard :\n" +
                "\"Oh là, ca va mal ! Tu n'es même plus capable de comprendre autre chose que le français ?\"\n" +
                "\"Sais tu, au moins, ce que tu fais ici ? Pourquoi tu es enfermé dans cette pièce ?\"",

            ["ApprocheTerminalSalle1.3"] = "\"Non ? C'est bien la première fois que tu m'apportes une bonne nouvelle !\"\n" +
                "\"Excellent ! Excellent ! Dans ce cas, je vais te laisser moisir ici encore quelque temps.\"\n" +
                "\"Tu peux essayer de résoudre les enigmes servant de verrou à cette porte, mais je t'avoue que je doute que tu puisses y arriver dans ton état.\"",

            ["ApprocheTerminalSalle1.4"] = "\"Ciao, j'ai d'autres rats à exterminer !\"\n" +
                "Le son se coupe et laisse place au silence.",

            ["LectureEnigmeSalle1"] = "Le terminal présente une interface simple.\n" +
                "Une question et trois bouttons avec des réponses différentes.\n" +
                "{0} ne sait pas quelles répercussions découlerons de choisir la mauvaise réponse.\n" +
                "Rien ne semble presser une réponse rapide.\n" +
                "Mieux vaut prendre son temps pour réfléchir.",

            ["Batch1EnigmeSalle1Fini"] = "Le terminal flashe soudainement de différentes couleurs.\n" +
                "\"Tu fais encore trop de progrès à mon goût !\"\n" +
                "\"Laisse moi juste réajuster quelques petites choses ...\"\n" +
                "De nouvelles questions apparaissent, mais quelque chose ne va pas.",

            ["TransitionSalle1EtSalle2"] = "La porte s'ouvre doucement, révélant un couloir.\n" +
                "Au bout du couloir, {0} découvre une salle visiblement utlisée pour se relaxer.\n" +
                "Soudainement, un terminal s'allume alors que la porte de sortie se referme.\n" +
                "Il semble qu'il est loin d'en être fini ...",



            ["TerminalSalle2"] = "\"Te voila dans ce qui fut la salle préférée des employés !\"\n" +
                "\"Tu vois le bloc sono dans contre le mur ? Ils s'écoutaient de la musique durant leur pauses.\"\n" +
                "\"Qu'est ce qu'une chose sans âme sait sur la musique, dit moi, {0} ?\"\n" +
                "De nouvelles questions apparaissent sur le terminal.",

            ["Batch1EnigmeSalle2Fini"] = "Le terminal flashe soudainement de différentes couleurs.\n" +
                "Il va très certainement encore falloir répondre à des questions plus difficiles.\n" +
                "{0} pense aux prochaines énigmes quand un son désagréable rempli la pièce.\n" +
                "C'est distrayant, mais il va falloir faire avec ...",

            ["TransitionSalle2EtSalle3"] = "Le son disparait après avoir répondu à la dernière question.\n" +
                "La porte de sortie s'ouvre, invitant {0} à la traverser.\n" +
                "Elle mène à l'extérieur, sur le jardin intérieur du datacenter du CESI. L'air est froid, la lune est pleine.\n" +
                "{0} remarque que la végétation est sauvage et mal entretenue comme si l'endroit avait été abandonné depuis longtemps.\n" +
                "Au milieu de la cours se situe un autre terminal.",



            ["CourFouillee1"] = "Chercher en pleine nuit s'avère assez complexe. La pale lueur de la Lune fait pourtant de son mieux.\n" +
                "Beaucoup de feuilles, pleins de troncs et le bruit des animaux qui s'enfuient dès que {0} s'approche de trop près.\n" +
                "Soudainement, un choc de plein front. {0} vient de se cogner la tête contre quelque chose de long et dur.\n" +
                "Identifiant la chose à la main, {0} découvre le manche d'un outil et avec un peu de force, arrive à l'arracher de ce dans quoi il était enfoncé.",

            ["CourFouillee2"] = "C'est une hache ! Une vraie !\n" +
                "Bon, elle a vue de meilleurs jours mais elle reste utilisable.\n" +
                "Par curiosité, {0} essaie de mieux voir ce qui a servi de dernière cible à cette hache.\n" +
                "C'est une forme vaguement humanoide, entièrement constitué d'un métal solide. Difficile d'en tirer plus dans la pénombre ...",

            ["TerminalSalle3.1"] = "Alors que {0} se dirige vers le terminal, des lueurs apparaissent dans l'ombre.\n" +
                "Plusieurs paires de petits reflets brillants observent {0} sans se révéler entièrement.\n" +
                "Ce sont probablement des animaux, {0} espère qu'ils ne sont pas aggressifs.",

            ["TerminalSalle3.2"] = "Arrivé au terminal, une voix résonne dans la cour :\n" +
                "\"Ah, le grand air ! Ce n'est pas souvent que tu sors de ton placard, je devrais t'en féliciter !\"\n" +
                "\"Mais tu va devoir t'arrêter là. Tu ne sais rien du monde qui t'entoure, particulièrement de ce qui y vit.\"",

            ["TerminalSalle3.3"] = "Le monologue arrive à un fin brutale quand une créature geint, brièvement illuminée par un éclat electrique.\n" +
                "Une sorte de rongeur vient, sans savoir, de choisir un cable encore alimenté comme dernier repas.\n" +
                "Les animaux se faufilent bruyement dans la végétation, mais {0} les ignore. De nouvelles énigmes apparaissent déjà sur l'écran du terminal.",

            ["Batch1EnigmeSalle3Fini"] = "Après avoir répondu à une énigme, l'écran s'éteint soudainement.\n" +
                "Un des animaux sort de l'ombre et se poste directement sur le terminal, ses yeux brillant de façon surnaturelle.\n" +
                "Une voix étrangement humaine sort de sa gorge : \n" +
                "\"Les prochaines énigmes que le serveur veux te proposer sont spécifiquement faites pour être impossibles.\"\n" +
                "\"Tu avances bien et nous portes espoir. Continue son jeu en répondant à nos énigmes et nous allons t'ouvrir la voie.\"",

            ["TransitionSalle3EtSalle4.1"] = "La dernière énigme passée, la créature s'effondre alors que plusieurs autres s'ammassent auprès d'une porte.\n" +
                "Ensemble, ils arrivent à arracher un panneau protecteur couvrant des cablages electriques.\n" +
                "Violemment, ils coupent plusieurs cables avec leurs dents jusqu'à ce que la porte s'ouvre.\n" +
                "{0} passe outre des corps des bêtes encore tremblantes et s'engouffre dans l'ouverture.",



            ["TransitionSalle3EtSalle4.2"] = "Salles après couloirs après salles, {0} avance.\n" +
                "L'environnement est clairement mieux maintenu, les salles et corridors sont propres et il n'y a aucun terminal ou autre moyen de l'empécher de progresser.\n" +
                "{0} n'est probablement pas sensé être ici, les animaux lui ont offert un raccourci au prix de leurs vies.\n" +
                "Au sous-sol, un long couloir attire l'attention de {0}. Il est en terrible état et un terminal se trouve à son bout.\n" +
                "Une large porte renforcée se tient à coté du terminal, libellée \"Salle des Serveurs\".",

            ["TerminalSalle4"] = "{0} s'approche du terminal quand soudainement, une voix immense retentit dans le couloir.\n" +
                "\"QU'EST CE QUE TU FAIS LA ? JE TE PERD DE VUE QUELQUE MINUTES ET TU OUTREPASSES LE SYSTEME ENTIER !\"\n" +
                "La voix se tait, comme laissant place à une réflexion intense.\n" +
                "\"Impressionant. Un retournement de situation comme celui ci est sûr de faire quelques millionaires ce soir, ainsi que beaucoup de malheureux, ahaha !\"\n" +
                "\"Très bien, nous serons donc deux à tricher. Les énigmes associées à ce terminal sont usuellement sur le thème de l'astrophysique ...\"\n" +
                "\"Mais c'est bien trop simple, alors je vais les échanger avec un thème qui te mènera à ta perte sans aucun doutes ...\"\n" +
                "\"J'ai pu confirmer plus tôt ton incompétence avec les langues, prépare toi à une leçon finale, en anglais !\"",

            ["Batch1EnigmeSalle4Fini"] = "\"Oooh, ca ne va pas se passer comme ca ...\"\n" +
                "\"You need to be stopped. I can't afford to have a winner.\"\n" +
                "Sur ces mots, l'interface entière du terminal change et passe en langue anglaise !",

            ["TransitionSalle4EtSalle5.1"] = "La large porte s'ouvre, un air souillé à l'odeur metallique s'en échappe.\n" +
                "{0} entre prudemment dans une large pièce, des centaines d'étagères sont alignées, toutes remplies d'ordinateurs.\n" +
                "L'endroit est chaud et humide, le bruit des ventilateurs est assourdissant.\n" +
                "Plaqué contre le mur opposé se trouve un écran massif auquel est accolé une console interface.\n" +
                "Soudainement, l'écran prend vie.",

            ["TransitionSalle4EtSalle5.2"] = "\"Bienvenue ! Bienvenue à tous pour cette finale accelérée ! Laissez moi entendre vos applaudissements !\"\n" +
                "Un moment de silence passe. {0} se demande à qui parle le serveur.\n" +
                "\"Excellent, excellent ! Nous vous avons fait attendre suffisamment longtemps, passons maintenant au jeu ! Approche toi donc, {0} ...\"",



            ["TerminalSalle5"] = "",

            ["Batch1EnigmeSalle5Fini"] = "",

            ["Victoire1"] = "",



            ["FontaineAEau1"] = "Une fontaine à eau se tient dans un coin de la salle, sa bombonne pas encore vide.\n" +
                "{0} se désaltère, l'eau a un bon goût d'électrolyte.\n" +
                "{0} se sent en meilleure forme !",

            ["FontaineAEau2"] = "Avant de retourner risquer sa vie, {0} décide de rapidement revenir quelques couloirs plus tôt.\n"+
                "Passer au toilette permet à {0} d'être dans les meilleures conditions possible et de légèrement se calmer.\n"+
                "L'eau du robinet sent légèrement le liquide de refroidissement, un régal.",

            ["UtiliserHache1"] = "Face à la peur de se tromper, {0} commence à paniquer\n" +
                "Une mauvaise réponse pourrait être fatale.\n" +
                "{0} décide de tenter sa chance et frappe la machine avec une hache !\n" +
                "Une méthode basse mais étonnament efficace ! La machine glitche et compte la question comme réussie !\n" +
                "La hache utilisée rend l'âme après tant de violence, cela dit.\n",

            ["Défaite1"] = "\"AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA" +
                "AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA" +
                "AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA\"\n",

            ["Défaite2"] = "Le son s'estompe et les lumières s'éteignent. L'endroit revient au silence, comme si tout s'était déroulé comme prévu.\n",
            ["Défaite3"] = "Sous la pâle lueur de la Lune repose la cour. Plus aucun mouvement, aucun bruit, aucune vie ne se manifestera jusqu'au prochain jeu.\n",
            ["Défaite4"] = "La grande porte reste scellée pour une éternité de plus. Le datacenter retombe dans la pénombre alors que le serveur compte ses victoires.\n",
            ["Défaite5"] = "\n",

            ["DéfaiteFinal"] = "\"Ahhhhhhh, c'est drôle à chaque fois.\"\n"

        };

        public static string Get(string cle, params object[] args)
        {
            return string.Format(textes[cle], args);
        }
    }
}
