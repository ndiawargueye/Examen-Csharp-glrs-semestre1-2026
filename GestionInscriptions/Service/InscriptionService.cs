using System;
using System.Collections.Generic;
using System.Linq;
using GestionInscriptions.Entities;

namespace GestionInscriptions.Services
{
    public class InscriptionService
    {
        public List<Classe> Classes = new List<Classe>();
        public List<Inscription> Inscriptions = new List<Inscription>();
        public AnneeScolaire AnneeEncours;

        public InscriptionService()
        {
            AnneeEncours = new AnneeScolaire
            {
                Code = "2025",
                Libelle = "Année scolaire 2025-2026",
                Encours = true,
                Cloturer = false
            };
        }

        public void CreerClasse(string code, string libelle)
        {
            Classes.Add(new Classe { Code = code, Libelle = libelle });
        }

        public void FaireInscription(string nom, string prenom, string codeClasse, double montant)
        {
            Classe classe = Classes.FirstOrDefault(c => c.Code == codeClasse);
            if (classe == null) return;

            Inscription inscription = new Inscription
            {
                Date = DateTime.Now,
                Montant = montant,
                Etudiant = new Etudiant { Nom = nom, Prenom = prenom },
                Classe = classe,
                AnneeScolaire = AnneeEncours
            };

            Inscriptions.Add(inscription);
        }

        public List<Inscription> ListerEtudiantsParClasse(string codeClasse)
        {
            return Inscriptions
                .Where(i => i.Classe.Code == codeClasse)
                .ToList();
        }
    }
}
