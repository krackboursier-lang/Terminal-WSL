namespace Algo_exo_1

{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nombre, diviseur, nbDiviseur;
            nbDiviseur = 0;

            Console.WriteLine("veuillez saisir un nombre entier");
            nombre = int.Parse(Console.ReadLine());
            if (nombre <= 1)
            {
                Console.WriteLine(" erreur le nombre doit être supérieur à 1 ");
            }
            else
            {
                Console.WriteLine("Nous allons rechercher les diviseurs de " + nombre + " autre que 1 et lui-même");
            }
            for (diviseur = 2; diviseur < nombre - 1; diviseur++)
            {
                if (nombre % diviseur == 0)
                {
                    Console.WriteLine(diviseur + " est un diviseur de :" + nombre);
                    nbDiviseur++;


                }

            }

            if (nbDiviseur == 0)
            { Console.WriteLine(" le nombre :" + nombre + " est un nombre premier"); }
            else
            {
                Console.WriteLine(" le nombre n'est  pas premier car il a " + nbDiviseur + " diviseurs!");
            }
            Console.ReadKey();
        }
    }
}
