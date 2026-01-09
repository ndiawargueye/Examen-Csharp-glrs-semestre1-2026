using System;

namespace GestionInscriptions.Entities
{
    public class Inscription
    {
        public DateTime Date { get; set; }
        public double Montant { get; set; }
        public Etudiant Etudiant { get; set; }
        public Classe Classe { get; set; }
        public AnneeScolaire AnneeScolaire { get; set; }
    }
}
