namespace Algo_exo_4
{

    class Program
    {
        static void Main()
        {
            Random random = new Random();
            int N = random.Next(0, 101); // Fourchette de 0 à 100 inclus
            int borneMin = 0;
            int borneMax = 100;
            int essai = -1; // Valeur negative par defaut pour forcer le while des le debut. 


            Console.WriteLine("Devinez le nombre choisi par l'ordinateur entre 0 et 100.");
            while (essai != N) // Il faut continuer jusqu'a decrocher le bon numéro
            {
                Console.WriteLine("Le nombre est entre " + borneMin + " et " + borneMax);
                Console.WriteLine("Entrez votre proposition :");

                // Lecture de la proposition du joueur (convertie en nombre entier)
                essai = int.Parse(Console.ReadLine()); //Sert a convertir le texte et le traduit en int

                if (essai < N)
                {//Alors
                    Console.WriteLine("Trop petit !");
                    borneMin = essai + 1; // Ajuste la limite basse
                }
                else if (essai > N)
                {//Sinon si
                    Console.WriteLine("Trop grand !");
                    borneMax = essai - 1; // Ajuste la limite haute
                }
            }
            Console.WriteLine("Gagné ! Le nombre était bien " + N);
            Console.ReadKey();
        }
    }
}