namespace Ex_class_etudiant_admis_ou_non
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var slim = new Etudiant("slim", 12.5);
            slim.Afficher();
            Console.WriteLine($"Admis: {slim.EstAdmis()}");
        }
    }

    class Etudiant
    {
        public string Nom;
        public double Moyenne;

        public Etudiant(string nom, double moyenne)
        {
            Nom = nom;
            Moyenne = moyenne;
        }

        public void Afficher()
        {
            Console.WriteLine($"Nom: {Nom}, Moyenne: {Moyenne}");
        }

        public bool EstAdmis()
        {
            return Moyenne >= 10;
        }
        }
    }
