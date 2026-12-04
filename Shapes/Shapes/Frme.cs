namespace Shapes
{
    abstract class Forme
    {
        public string Nom { get; }

        public Forme(string nom)
        {
            Nom = nom;
        }

        public abstract double Aire();
        public abstract double Perimetre();

        public virtual string Decrire()
        {
            return $"{Nom} : aire {Aire():F2}, périmètre {Perimetre():F2}";
        }
    }
}