namespace Algo_exo_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // choir un de ces prenoms afin qu' il selectionne lui meme le rang
            string[] Table_prenoms = { "agathe", "berthe", "chloé", "cunégonde", "olga", "raymonde", "sidonie" };

            // Toutes vos variables déclarées simplement
            int n = 7;
            int debut = 0;      // En C#, la première case est la case 0
            int fin = n - 1;    // La dernière case est la case 6
            int milieu;
            int indice_trouve = 0;
            string prenom_recherche = "agathe";
            bool trouve = false;

            // 2. TANT QUE la zone de recherche existe ET qu'on n'a pas trouvé
            while (debut <= fin && trouve == false)
            {
                // On calcule le milieu de la zone
                milieu = (debut + fin) / 2;

                // CAS 1 : C'est le prénom exact !
                if (Table_prenoms[milieu] == prenom_recherche)
                {
                    trouve = true;
                    indice_trouve = milieu + 1; // On fait +1 pour correspondre à votre image (1 à 7)
                }

                // CAS 2 : Le prénom cherché est PLUS LOIN dans l'alphabet
                else if (string.Compare(prenom_recherche, Table_prenoms[milieu]) > 0)
                {
                    debut = milieu + 1; // On décale le début vers la droite
                }

                // CAS 3 : Le prénom cherché est MOINS LOIN dans l'alphabet
                else
                {
                    fin = milieu - 1; // On décale la fin vers la gauche
                }
            }

            // 3. Affichage du résultat final
            if (trouve == true)
            {
                Console.WriteLine("Le prénom a été trouvé à la case : " + indice_trouve);
            }
            else
            {
                Console.WriteLine("Le prénom n'est pas dans la table. Résultat : 0");
            }

            // Bloque la console pour pouvoir lire le résultat
            Console.ReadKey();
        }
    }
}
