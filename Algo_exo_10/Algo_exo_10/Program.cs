namespace Algo_exo_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- VARIABLES ---
            string texte = "";
            int taille_texte;
            int indice;
            int position_alphabet;
            char lettre_actuelle;

            // Le tableau des scores (26 cases remplies de 0)
            int[] compteurs_lettres = new int[26];

            // Notre alphabet de référence pour nous aider (Facile à comprendre !)
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            // --- 1. SÉCURITÉ : TEXTE LONG OBLIGATOIRE ---
            do
            {
                Console.WriteLine("Veuillez entrer un texte d'au moins 120 caractères :");
                texte = Console.ReadLine();
                taille_texte = texte.Length;

                if (taille_texte < 120)
                {
                    Console.WriteLine("Erreur : Le texte est trop court !");
                    Console.WriteLine();
                }

            } while (taille_texte < 120);

            // --- 2. PRÉPARATION DU TABLEAU DES SCORES ---
            for (position_alphabet = 0; position_alphabet <= 25; position_alphabet++)
            {
                compteurs_lettres[position_alphabet] = 0;
            }

            // --- 3. ANALYSE DU TEXTE ---
            indice = 0;

            while (indice < taille_texte)
            {
                lettre_actuelle = char.ToUpper(texte[indice]);

                // On cherche si la lettre existe dans notre chaîne alphabet.
                // IndexOf donne sa place (0 pour A, 1 pour B...). Si elle n'y est pas, il donne -1.
                position_alphabet = alphabet.IndexOf(lettre_actuelle);

                // Si position_alphabet est plus grand ou égal à 0, c'est que c'est bien une lettre !
                if (position_alphabet >= 0)
                {
                    // On ajoute +1 dans sa case de score
                    compteurs_lettres[position_alphabet] = compteurs_lettres[position_alphabet] + 1;
                }

                indice = indice + 1;
            }

            // --- 4. AFFICHAGE DES RÉSULTATS ---
            Console.WriteLine("\nRésultat du comptage :");

            for (position_alphabet = 0; position_alphabet <= 25; position_alphabet++)
            {
                // On récupère la lettre directement dans notre texte alphabet grâce à sa position
                lettre_actuelle = alphabet[position_alphabet];

                if (compteurs_lettres[position_alphabet] > 0)
                {
                    Console.WriteLine("La lettre " + lettre_actuelle + " apparaît " + compteurs_lettres[position_alphabet] + " fois.");
                }
            }

            Console.ReadKey();
        }
    }
}

