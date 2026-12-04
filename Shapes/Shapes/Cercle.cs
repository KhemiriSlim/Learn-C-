using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes
{
    class Cercle : Forme
    {
        public double Rayon { get; }  
        public override double Aire() => Math.PI *(Rayon * Rayon);
        public override double Perimetre() => 2 * Math.PI * Rayon;
        public Cercle(double rayon) : base("Cercle")
        {
            if(rayon <= 0)
                throw new ArgumentException("Le rayon doit être un nombre positif.");
            Rayon = rayon;
        }
    }
}
