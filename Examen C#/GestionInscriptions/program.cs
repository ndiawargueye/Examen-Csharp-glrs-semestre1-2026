using System;
using GestionInscriptions.Services;

namespace GestionInscriptions
{
    class Program
    {
        static void Main(string[] args)
        {
            InscriptionService service = new InscriptionService();
            int choix;

            do
            {
                Console.WriteLine("\n1. Créer une classe");
                Console.WriteLine("2. Faire une inscription");
                Console.WriteLine("3. Lister les étudiants d'une classe");
                Console.WriteLine("4. Quitter");
                Console.Write("Choix : ");
                choix = int.Parse(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        Console.Write("Code classe : ");
                        string code = Console.ReadLine();
                        Console.Write("Libellé classe : ");
                        string libelle = Console.ReadLine();
                        service.CreerClasse(code, libelle);
                        break;

                    case 2:
                        Console.Write("Nom étudiant : ");
                        string nom = Console.ReadLine();
                        Console.Write("Prénom étudiant : ");
                        string prenom = Console.ReadLine();
                        Console.Write("Code classe : ");
                        string codeClasse = Console.ReadLine();
                        Console.Write("Montant : ");
                        double montant = double.Parse(Console.ReadLine());
                        service.FaireInscription(nom, prenom, codeClasse, montant);
                        break;

                    case 3:
                        Console.Write("Code classe : ");
                        string codeCl = Console.ReadLine();
                        var liste = service.ListerEtudiantsParClasse(codeCl);
                        foreach (var i in liste)
                        {
                            Console.WriteLine($"{i.Etudiant.Nom} {i.Etudiant.Prenom} - {i.Montant} FCFA - {i.Date}");
                        }
                        break;
                }

            } while (choix != 4);
        }
    }
}
