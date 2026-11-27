namespace Algo_exo_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Préparation de la liste et du nombre à chercher
            int[] tableau = { 10, 5, 20, 30, 15 }; // Notre liste de nombres
            int x = 30;                            // Le nombre que l'on cherche

            int taille = tableau.Length;           // Longueur du tableau (ici, 5 cases)
            int indice = 0;                        // On commence à la case 0
            bool trouve = false;                   // Faux au départ, car on n'a encore rien cherché

            // 2. On regarde chaque case une par une
            while (indice < taille && trouve == false)
            {
                if (tableau[indice] == x)
                {
                    trouve = true; // Gagné ! On a trouvé le nombre
                }
                else
                {
                    indice = indice + 1; // Perdu ! On passe à la case suivante
                }
            }

            if (trouve == true)
            {
                Console.WriteLine("Le nombre a été trouvé à l'indice : " + indice);
            }
            else
            {
                Console.WriteLine("Le nombre n'est pas dans le tableau.");
            }
            Console.ReadKey();
        }
    }
}
