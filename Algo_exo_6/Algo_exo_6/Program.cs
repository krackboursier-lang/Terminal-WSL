namespace Algo_exo_6
{
    internal class Program
    {
        static void Main(string[] args) //C'est le "moteur" du programme.
        {

            {
                int scoreJoueur;
                int scoreOrdi;
                int choixJoueur;
                int choixOrdi;

                Random aleatoire = new Random();// C'est le dé

                scoreJoueur = 0;
                scoreOrdi = 0;

                while (scoreJoueur < 10 && scoreOrdi < 10)// Tant Que scoreJoueur < 10 ET scoreOrdi < 10 Faire
                {
                    Console.Write("Choisissez 0, 1 ou 2 (ou un nombre négatif pour arrêter) : ");
                    choixJoueur = int.Parse(Console.ReadLine());//convertit le texte saisi en chiffre

                    if (choixJoueur < 0)//est-ce que le joueur veut arrêter le jeu ?
                    {
                        // Alors : on rajoute 10 points à l'ordi pour stopper le jeu
                        scoreOrdi = 10;
                    }
                    else
                    {
                        // Sinon : Choix aléatoire de l'ordinateur (0, 1 ou 2)
                        choixOrdi = aleatoire.Next(0, 3);
                        Console.WriteLine("L'ordinateur a choisi : " + choixOrdi);

                        if (choixJoueur == choixOrdi)// Écart de 0 donc Égalité (aucun point)
                        {
                            Console.WriteLine("Égalité ! Aucun point marqué.");
                        }
                        if (choixJoueur - choixOrdi == 2)// Écart de 2 donc Le plus GRAND gagne 1 point
                        {
                            scoreJoueur = scoreJoueur + 1;
                            Console.WriteLine("Écart de 2 : Vous gagnez 1 point !");
                        }
                        if (choixOrdi - choixJoueur == 2)
                        {
                            scoreOrdi = scoreOrdi + 1;
                            Console.WriteLine("Écart de 2 : L'ordinateur gagne 1 point !");
                        }
                        if (choixJoueur - choixOrdi == 1)// Écart de 1 donc Le plus PETIT gagne 1 point
                        {
                            scoreOrdi = scoreOrdi + 1;
                            Console.WriteLine("Écart de 1 : L'ordinateur gagne 1 point !");
                        }
                        if (choixOrdi - choixJoueur == 1)
                        {
                            scoreJoueur = scoreJoueur + 1;
                            Console.WriteLine("Écart de 1 : Vous gagnez 1 point !");
                        }

                        Console.WriteLine("Scores actuels -> Vous : " + scoreJoueur + " | Ordinateur : " + scoreOrdi);
                        Console.WriteLine("--------------------------------------------------");
                    }
                } 
                Console.WriteLine("=== FIN DE LA PARTIE ===");

                if (scoreJoueur == 10)
                {
                    Console.WriteLine("Félicitations ! Vous avez gagné la partie !");
                }
                else if (scoreOrdi == 10)
                {
                    Console.WriteLine("L'ordinateur a gagné la partie !");
                }
                Console.ReadKey();
            }
        }
    }
}

