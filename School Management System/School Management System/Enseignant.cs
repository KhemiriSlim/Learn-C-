using System;
using System.Collections.Generic;
using System.Text;

namespace School_Management_System
{
    public class Enseignant : Personne , IAffichable
    {
        public string Specialite { get; set; }
        public decimal _salaire { get; set; }
        public decimal Salaire
        {
            get { return _salaire; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Salaire must be positive");
                _salaire = value;
            }
        }

        public Enseignant(string nom,int age, string specialite, decimal salaire) : base(nom, age)
        {
            Specialite = specialite;
            Salaire = salaire; 
        }
        public override string AfficherRole() => "Je suis un enseignant";
        public void Afficher()
        {
            Console.WriteLine(SePresenter());
        }
    }
}
