namespace Algo_exo_12
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                // 1. Demander la phrase à l'utilisateur
                Console.WriteLine("Entrez une phrase se terminant par un point :");
                string phrase = Console.ReadLine();

                // 2. Vérifier si la chaîne est vide (si elle ne contient qu'un point)
                if (phrase == ".")
                {
                    Console.WriteLine("LA CHAINE EST VIDE");
                }
                else
                {
                    // Déclaration des variables exactes de votre énoncé
                    int n;
                    int gauche;
                    int droite;
                    bool est_un_palindrome;

                    // 3. Préparer le terrain
                    // En C#, Length donne la taille totale. On fait -1 pour ignorer le point.
                    n = phrase.Length - 1;

                    gauche = 0;              // On commence à la première lettre (case 0)
                    droite = n - 1;          // On commence à la dernière lettre avant le point
                    est_un_palindrome = true; // On est optimiste au départ

                    // 4. On compare les lettres des deux côtés en allant vers le milieu
                    while (gauche < droite && est_un_palindrome == true)
                    {
                        // Si on croise un espace à gauche, on saute par-dessus
                        if (phrase[gauche] == ' ')
                        {
                            gauche = gauche + 1;
                        }
                        // Si on croise un espace à droite, on saute par-dessus
                        else if (phrase[droite] == ' ')
                        {
                            droite = droite - 1;
                        }
                        // Sinon, on compare les deux lettres
                        else
                        {
                            if (phrase[gauche] != phrase[droite])
                            {
                                est_un_palindrome = false; // Raté, ce n'est pas un palindrome !
                            }

                            // On rapproche nos deux index vers le milieu
                            gauche = gauche + 1;
                            droite = droite - 1;
                        }
                    }

                    // 5. Affichage du résultat final
                    if (est_un_palindrome == true)
                    {
                        Console.WriteLine("La chaîne de caractères est un palindrome.");
                    }
                    else
                    {
                        Console.WriteLine("La chaîne de caractères n'est pas un palindrome.");
                    }
                }

                // Pour empêcher la console de se fermer tout de suite
                Console.ReadKey();
            }
        }
    }


