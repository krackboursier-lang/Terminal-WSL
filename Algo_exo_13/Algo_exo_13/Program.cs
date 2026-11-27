namespace Algo_exo_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Déclaration des variables de votre énoncé (uniquement du texte et des nombres)
            string mot_secret = "";
            string mot_cache = "";
            string lettre = ""; // On utilise un string simple au lieu d'un char
            int longueur_mot = 0;
            int erreurs = 0;
            int i;
            bool trouve;

            // --- ÉTAPE 1 : CHOIX DU MOT (JOUEUR 1) ---
            do
            {
                Console.WriteLine("Joueur 1, tapez un mot de 5 lettres ou plus :");
                mot_secret = Console.ReadLine();
                longueur_mot = mot_secret.Length;

                if (longueur_mot < 5)
                {
                    Console.WriteLine("Mot trop court ! Recommencez.");
                }
            }
            while (longueur_mot < 5);

            Console.Clear(); // On efface l'écran pour le Joueur 2


            // --- ÉTAPE 2 : CRÉATION DES TIRETS ---
            // On commence par ajouter la première lettre du mot secret
            mot_cache = mot_cache + mot_secret[0];

            // On ajoute un tiret pour chaque lettre du milieu
            for (i = 1; i <= longueur_mot - 2; i++)
            {
                mot_cache = mot_cache + "-";
            }

            // On ajoute la dernière lettre du mot secret
            mot_cache = mot_cache + mot_secret[longueur_mot - 1];

            erreurs = 0; // Aucune erreur au début


            // --- ÉTAPE 3 : LA PARTIE COMMENCE (JOUEUR 2) ---
            while (erreurs < 6 && mot_cache != mot_secret)
            {
                Console.WriteLine("Le mot à deviner est : " + mot_cache);
                Console.WriteLine("Erreurs : " + erreurs + " sur 6");

                Console.WriteLine("Joueur 2, proposez une lettre :");
                lettre = Console.ReadLine(); // Lecture ultra simple de la lettre

                trouve = false;

                // --- L'ASTUCE SANS TABLEAU ---
                // Comme on ne peut pas modifier un texte directement, on va fabriquer 
                // un NOUVEAU mot caché temporaire lettre par lettre
                string nouveau_mot_cache = "";

                // On recopie la première lettre
                nouveau_mot_cache = nouveau_mot_cache + mot_cache[0];

                // On vérifie les lettres du milieu une par une
                for (i = 1; i <= longueur_mot - 2; i++)
                {
                    // Si le joueur a deviné la lettre
                    // On transforme le caractère en texte avec .ToString() pour comparer facilement
                    if (mot_secret[i].ToString() == lettre)
                    {
                        nouveau_mot_cache = nouveau_mot_cache + lettre; // On met la lettre découverte
                        trouve = true;
                    }
                    else
                    {
                        nouveau_mot_cache = nouveau_mot_cache + mot_cache[i]; // On laisse ce qu'il y avait (tiret ou ancienne lettre)
                    }
                }

                // On recopie la dernière lettre
                nouveau_mot_cache = nouveau_mot_cache + mot_cache[longueur_mot - 1];

                // Notre mot caché prend la valeur du nouveau mot qu'on vient de construire
                mot_cache = nouveau_mot_cache;

                // Est-ce que le Joueur 2 s'est trompé ?
                if (trouve == false)
                {
                    Console.WriteLine("Faux ! Cette lettre n'y est pas.");
                    erreurs = erreurs + 1;
                }
                else
                {
                    Console.WriteLine("Bravo ! Vous avez trouvé une lettre.");
                }

                Console.WriteLine("-----------------------------------");
            }


            // --- ÉTAPE 4 : GAGNÉ OU PERDU ---
            if (mot_cache == mot_secret)
            {
                Console.WriteLine("BRAVO ! Vous avez gagné ! Le mot était : " + mot_secret);
            }
            else
            {
                Console.WriteLine("PERDU ! Vous avez atteint 6 erreurs. Le mot était : " + mot_secret);
            }

            Console.ReadKey();
        }
    }
}
