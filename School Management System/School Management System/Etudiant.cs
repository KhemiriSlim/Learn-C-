using System;
using System.Collections.Generic;
using System.Text;

namespace School_Management_System
{
    public class Etudiant : Personne, IEnregistrable , IAffichable
    {
        public double Moyenne { get; private set; }
        public Niveau Niveau { get; set; }
        public Etudiant(string nom , int age, double moyenne, Niveau neveau) : base(nom, age)
        {
            Moyenne = moyenne;
            Niveau = neveau;
        }
        public override string AfficherRole() => "Je suis un étudiant";
        public override string SePresenter()
        {
            return $"{base.SePresenter()}, je suis dans le niveau {Niveau} et j'ai une moyenne de {Moyenne}";
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Moyenne: {Moyenne}, Niveau: {Niveau}";
        }
        public void Afficher()
        {
            Console.WriteLine(SePresenter());
        }
        public void Enregistrer()
        {
            Console.WriteLine("Etudiant enregistré avec succès");
        }
    }
}
