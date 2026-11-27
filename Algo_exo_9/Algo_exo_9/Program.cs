namespace Algo_exo_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string texte = "";
            int taille_texte = 0;
            int indice = 0;
            int position_alphabet = 0;
            char lettre_actuelle;

            // Un tableau de 26 cases pour stocker les totaux (toutes les cases commencent à 0 automatiquement en C#)
            int[] compteurs_lettres = new int[26];

            // 1. ÉTAPE DE SÉCURITÉ : VÉRIFICATION DE LA TAILLE
            // Le "Répéter ... Tant que" se traduit par un "do { ... } while (...);"
            do
            {
                Console.WriteLine("Veuillez entrer un texte d'au moins 120 caractères :");
                texte = Console.ReadLine(); // L'utilisateur tape son texte au clavier
                taille_texte = texte.Length; // On mesure la longueur du texte

                if (taille_texte < 120)
                {
                    Console.WriteLine("Erreur : Le texte est trop court ! Il fait seulement " + taille_texte + " caractères.");
                    Console.WriteLine(); // Saute une ligne pour faire propre
                }

            } while (taille_texte < 120);

            // 2. PRÉPARATION DU TABLEAU DES SCORES
            // Note de débutant : En C#, les cases d'un tableau d'entiers sont DÉJÀ à 0 par défaut. 
            // Mais pour respecter fidèlement votre algorithme, on le fait explicitement ici :
            for (position_alphabet = 0; position_alphabet <= 25; position_alphabet++)
            {
                compteurs_lettres[position_alphabet] = 0;
            }

            // 3. ANALYSE DU TEXTE (Lettre par lettre)
            indice = 0;

            while (indice < taille_texte)
            {
                // On prend la lettre actuelle et on la met en MAJUSCULE grâce à "char.ToUpper"
                lettre_actuelle = char.ToUpper(texte[indice]);

                // On vérifie si c'est bien une lettre de l'alphabet entre A et Z
                if (lettre_actuelle >= 'A' && lettre_actuelle <= 'Z')
                {
                    // ASTUCE MAGIQUE POUR GROS DÉBUTANT :
                    // En informatique, les lettres ont des valeurs numériques cachées (le code ASCII).
                    // Si on fait la soustraction (lettre_actuelle - 'A'), on obtient directement sa position !
                    // Exemple : 'A' - 'A' = 0 | 'B' - 'A' = 1 | 'C' - 'A' = 2 ... jusqu'à 'Z' - 'A' = 25.
                    position_alphabet = lettre_actuelle - 'A';

                    // On ajoute 1 au compteur de cette lettre
                    compteurs_lettres[position_alphabet] = compteurs_lettres[position_alphabet] + 1;
                }

                indice = indice + 1; // On passe à la lettre suivante dans le texte
            }

            // 4. AFFICHAGE DES RÉSULTATS
            Console.WriteLine("\nRésultat du comptage :");

            for (position_alphabet = 0; position_alphabet <= 25; position_alphabet++)
            {
                // ASTUCE INVERSE :
                // On transforme le numéro de la case (0 à 25) en vraie lettre en rajoutant 'A'.
                lettre_actuelle = (char)('A' + position_alphabet);

                // On n'affiche la lettre que si elle est apparue au moins 1 fois
                if (compteurs_lettres[position_alphabet] > 0)
                {
                    Console.WriteLine("La lettre " + lettre_actuelle + " apparaît " + compteurs_lettres[position_alphabet] + " fois.");
                }
            }
            Console.ReadKey();

        }
    }
}
