using System;
using System.Collections.Generic;
using System.Text;

namespace School_Management_System
{
    public class Cours
    {
        public string NomCours { get; set; }
        public Enseignant Enseignant { get; set; }
        public List<Etudiant> Etudiants { get; set; }
        public Cours(string nomCours, Enseignant enseignant)
        {
            NomCours = nomCours;
            Enseignant = enseignant;
            Etudiants = new List<Etudiant>();
        }
        public void AjouterEtudiant(Etudiant e)
        {
            Etudiants.Add(e);
        }
        public void AfficherCours()
        {
            Console.WriteLine($"Cours: {NomCours}");

            foreach (Etudiant e in Etudiants)
            {
                e.Afficher();
            }
        }
    }
}
