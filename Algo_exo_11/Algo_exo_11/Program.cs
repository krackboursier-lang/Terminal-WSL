namespace Algo_exo_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] A = { 40, 10, 30, 20 };//Tableau de départ avec 4 nombres
            int n = 4; // Il y a 4 nombres dans le tableau

            int i;
            int j;
            int indice_du_plus_petit;

            // ÉTAPE 1 : On se place sur chaque case du tableau (sauf la dernière)
            for (i = 0; i < n - 1; i++)
            {
                // On dit que le plus petit nombre est celui où on est garé (i)
                indice_du_plus_petit = i;

                // ÉTAPE 2 : On regarde toutes les cases suivantes (j) pour vérifier
                for (j = i + 1; j < n; j++)
                {
                    // Si le nombre dans la case j est plus petit que notre favori
                    if (A[j] < A[indice_du_plus_petit])
                    {
                        indice_du_plus_petit = j; // Le nouveau plus petit est à la case j
                    }
                }

                // ÉTAPE 3 : Si on a trouvé un nombre plus petit plus loin, on les échange
                if (indice_du_plus_petit != i)
                {
                    // On utilise un troisième tiroir ("temporaire") pour ne rien casser
                    int temporaire = A[i];
                    A[i] = A[indice_du_plus_petit];
                    A[indice_du_plus_petit] = temporaire;
                }
            }

            // --- ÉTAPE BONUS : On affiche le résultat pour voir si ça a marché ! ---
            Console.WriteLine("Tableau trié :");
            for (int k = 0; k < n; k++)
            {
                Console.Write(A[k] + " ");
                Console.ReadKey();
            }
        }
    }
}
