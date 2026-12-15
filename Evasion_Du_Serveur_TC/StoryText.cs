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

            ["CasierFouiller"] ="{0} fouille les casiers et placards\n" +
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


            ["FontaineAEau"] = "Une fontaine à eau se tient dans un coin de la salle, sa bombonne pas encore vide.\n" +
                "{0} se désaltère, l'eau a un bon goût d'électrolyte.\n" +
                "{0} se sent en meilleure forme !",

            ["UtiliserHache1"] = "Face à la peur de se tromper, {0} commence à paniquer\n" +
                "Une mauvaise réponse pourrait être fatale.\n" +
                "{0} décide de tenter sa chance et frappe la machine avec une hache !\n" +
                "Une méthode basse mais étonnament efficace ! La machine glitche et compte la question comme réussie !\n" +
                "La hache utilisée rend l'âme après tant de violence, cela dit.\n",

            ["Défaite1"] = "\"AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA" +
                "AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA" +
                "AHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHAAHAHAHAHAHAHAHA\"\n",
            ["Défaite1.1"] = "\"Ahhhhhhh, c'est drôle à chaque fois.\"\n"

        };

        public static string Get(string cle, params object[] args)
        {
            return string.Format(textes[cle], args);
        }
    }
}
