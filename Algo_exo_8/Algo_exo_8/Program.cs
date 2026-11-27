namespace Algo_exo_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Même sans point à la fin, ce code ne plantera plus !
            string phrase = "moto";//remplacer le phrase systematiquement tester les trois methodes.
            char lettre_cherchee = 'a';

            int indice;
            int compteur;
            char lettre_actuelle;

            // 1. ON VÉRIFIE SI LA PHRASE EST VIDE
            if (phrase == ".")
            {
                Console.WriteLine("LA CHAINE EST VIDE");
            }
            else
            {
                // 2. LA PHRASE N'EST PAS VIDE, ON PRÉPARE
                indice = 0;
                compteur = 0;
                lettre_actuelle = phrase[indice];

                // 3. ON REGARDE CHAQUE LETTRE UNE PAR UNE
                while (indice < phrase.Length && lettre_actuelle != '.')// On rajoute "indice < phrase.Length" pour ne pas dépasser la fin du texte
                {
                    if (lettre_actuelle == lettre_cherchee)
                    {
                        compteur = compteur + 1;
                    }

                    // On avance notre index
                    indice = indice + 1;

                    // Sécurité : On ne lit la lettre suivante que si elle existe vraiment !
                    if (indice < phrase.Length)
                    {
                        lettre_actuelle = phrase[indice];
                    }
                }

                Console.WriteLine("La lettre a été trouvée " + compteur + " fois.");
            }

            Console.ReadKey();
        }
    }
}
