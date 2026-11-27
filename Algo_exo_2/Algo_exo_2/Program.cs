namespace Algo_exo_2
{
    internal class Program
    {
        static void Main(string[] args)

        {
            // Déclaration des variables pour débutant (n sert à tester, i à compter)
            long nombre, i;
            bool pRemier;

            // Écrire "Entrez le nombre entier : "
            Console.Write("Entrez le nombre entier : ");

            // Lire n (en convertissant le texte tapé en nombre entier)
            nombre = int.Parse (Console.ReadLine());        

            // Si n <= 1 alors pRemier devient Faux, sinon pRemier devient Vrai
            if (nombre <= 1)
            {
                pRemier = false;
            }
            else
            {
                pRemier = true;
            }

            // Pour i De 2 À n - 1 Faire
            for (i = 2; i <= nombre - 1; i++)
            {
                // Si n % i == 0 (modulo sans reste donc il y a un diviseur)
                if (nombre % i == 0)
                {
                    pRemier = false; // pRemier devient Faux
                }
            }

            // Si pRemier == Vrai alors afficher que c'est un nombre premier
            if (pRemier == true)
            {
                Console.WriteLine(nombre + " est un nombre premier.");
            }
            else
            {
                Console.WriteLine(nombre + " n'est pas un nombre premier.");
            }
                                Console.ReadKey();
            }
           
        }                
    }
