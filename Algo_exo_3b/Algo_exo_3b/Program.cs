namespace Algo_exo_3b
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int age;
            int i;
            int nbPersonnes;

            // (BOOLEEN)
            bool desJeunes;
            bool desVieux;

            desJeunes = false; // FAUX
            desVieux = false;  // FAUX
            nbPersonnes = 20;

            // Pour i de 1 à nbPersonnes Faire
            for (i = 1; i <= nbPersonnes; i++)
            {
                Console.Write("Saisir l'âge de la personne " + i + " : ");

                int age = int.Parse(Console.ReadLine());

                if (age < 20)
                { //Alors
                    desJeunes = true;
                }
                else
                { //Sinon
                    desVieux = true;
                }
            }

            // Remplacement du '&' par '&&' pour être homogène et optimal
            if (desJeunes == true && desVieux == false)
            {
                // Alors           
                Console.WriteLine("TOUTES LES PERSONNES ONT MOINS DE 20 ANS");
            }
            // Sinon Si 
            else if (desJeunes == false && desVieux == true)
            {
                // Alors
                Console.WriteLine("TOUTES LES PERSONNES ONT 20 ANS OU PLUS");
            }
            else //Sinon
            {
                Console.WriteLine("IL Y A DES JEUNES ET DES VIEUX");
            }

            Console.ReadKey();
        }
    }
}
