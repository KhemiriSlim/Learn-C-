using System;
using System.Collections.Generic;
using System.Text;

namespace School_Management_System
{
    public abstract class Personne
    {
        public string Nom { get; private set; }
        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Age must be positive");

                _age = value;
            }
        }
        public Personne(string nom, int age)
        {
            Nom = nom;
            Age = age;
            if (Age < 0)
            {
                throw new ArgumentException("check age");
            }
        }
        public abstract string AfficherRole();
        public virtual string SePresenter()
        {
            return $"Je suis {Nom} et j'ai {Age} ans";
        }
        public override string ToString()
        {
            return $"Nom: {Nom}, Age: {Age}";
        }
    }
}
