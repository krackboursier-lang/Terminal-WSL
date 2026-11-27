namespace Algo_exo_5
{
    internal class Program
    {
        static void Main(string[] args)//C'est le "moteur" du programme.
        {
            double S;           // Solde au départ//double pour valeur avec virgule
            double reste;       // Solde pendant les courses
            double depense;     // Dépense dans le magasin actuel
            int nbMagasins;     // Compteur du nombre de magasins visités

            Console.Write("Entrez la somme de départ (S) : ");

            S = double.Parse(Console.ReadLine()); // double.Parse convertit le texte saisi en chiffre type double 

            reste = S;          // Initialisation du reste avec la somme de départ
            nbMagasins = 0;     // Compteur magasins

            while (reste > 0)
            {//Tant qu'il reste de l'argent, on répète la boucle
                depense = (reste / 2) + 1;

                if (depense >= reste)
                {
                    // C'est le dernier magasin, il dépense tout ce qu'il lui reste
                    reste = 0;
                }
                else
                {
                    // Sinon, on retire la dépense de son argent actuel
                    reste = reste - depense;
                }

                // L'incrémentation doit se faire À L'INTÉRIEUR de la boucle while
                nbMagasins = nbMagasins + 1;
            }

            // Affichage À L'EXTÉRIEUR de la boucle while pour ne pas répéter le message à chaque magasin visité.!!!!!!
            Console.WriteLine("Barnabé a fait ses courses dans " + nbMagasins + " magasin(s).");
            Console.ReadKey();
        }
    }
}