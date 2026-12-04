namespace School_Management_System
{
    public sealed class Directeur : Personne
    {
        public Directeur(string nom, int age) : base(nom, age)
        {
        }

        public override string AfficherRole()
        {
            return "Je suis le directeur";
        }
    }
}