namespace Algo_exo_3a
{
    
        internal class Program
        {
            static void Main(string[] args)
            {
                
                int nbJeunes; // Compter les jeunes
                int i;        // Pour les tours de boucle
                int age;      // Stocker l'âge 

                
                nbJeunes = 0; // compteur au départ à 0

            for (i = 1; i <= 20; i++)
            {
                Console.Write("Saisir l'âge de la personne " + i + " : ");

                
                age = int.Parse(Console.ReadLine());//Evite de declarer deux fois la meme variable

                if (age < 20)
                {

                    nbJeunes = nbJeunes + 1; //incrementer +1
                }

            }
               
                Console.WriteLine("Le nombre de personnes de moins de 20 ans est : " + nbJeunes);

                Console.ReadKey();
            }
        }
    }




