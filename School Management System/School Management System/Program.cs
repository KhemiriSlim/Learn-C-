
using System;
using System.Collections.Generic;

namespace School_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Enseignant ens1 = new Enseignant(
                "Ahmed", 35, "Mathematiques", 2500m);
            Etudiant e1 = new Etudiant(
                "Slim", 21, 11, Niveau.Debutant);

            Etudiant e2 = new Etudiant(
                "Sara", 20, 17, Niveau.Avance);

            Etudiant e3 = new Etudiant(
                "Ali", 22, 14, Niveau.Intermediaire);
            Console.WriteLine("\n=== INTERFACES ===");
            e1.Afficher();
            e1.Enregistrer();

            ens1.Afficher();

            Cours cours = new Cours("C#", ens1);

            cours.AjouterEtudiant(e1);
            cours.AjouterEtudiant(e2);
            cours.AjouterEtudiant(e3);

            Console.WriteLine("\n=== COURS ===");
            cours.AfficherCours();
            Console.WriteLine("\n=== POLYMORPHISM ===");

            List<Personne> personnes = new List<Personne>();

            personnes.Add(ens1);
            personnes.Add(e1);
            personnes.Add(e2);
            personnes.Add(e3);

            foreach (Personne p in personnes)
            {
                Console.WriteLine(p.SePresenter());
                Console.WriteLine(p.AfficherRole());
            }


            Console.WriteLine("\n=== IS OPERATOR ===");

            Personne p1 = e1;

            if (p1 is Etudiant etudiant)
            {
                etudiant.Afficher();
            }

  
            Console.WriteLine("\n=== AS OPERATOR ===");

            Etudiant e4 = p1 as Etudiant;

            if (e4 != null)
            {
                e4.Afficher();
            }


            Console.WriteLine("\n=== STATIC ===");
            Ecole.AfficherNombrePersonnes();


            Console.WriteLine("\n=== DIRECTEUR ===");

            Directeur directeur = new Directeur("Mohamed", 50);
            Console.WriteLine(directeur.SePresenter());
            Console.WriteLine(directeur.AfficherRole());


            Console.WriteLine("\n=== FIN DU PROGRAMME ===");
        }
    }
}
