namespace Ex6
{
    internal class Program
    {

        static string Mention(double moyenne)
        {
            if (moyenne < 10) return "Ajourné";
            if (moyenne < 12) return "Passable";
            if (moyenne < 14) return "Assez bien";
            if (moyenne < 16) return "Bien";
            return "Très bien";
        }
        static void AfficherBulletin(string nom, double moyenne)
        {
            string res = Mention(moyenne);
            Console.WriteLine($"l'étudiant {nom} a la mention {res}");

        }

        static void Main(string[] args)
        {
            Console.WriteLine("donner le nom");
            string nom = Console.ReadLine();
            while(nom.Length == 0)
            {
                Console.WriteLine("le nom ne peut pas être vide");
                nom = Console.ReadLine();
            }
            Console.WriteLine("donner la moyenne");
            string SMoyenne = Console.ReadLine();
            bool ok = double.TryParse(SMoyenne, out double moyenne);
            while(ok == false || moyenne < 0 || moyenne > 20)
            {
                Console.WriteLine("la moyenne doit être un nombre entre 0 et 20");
                SMoyenne = Console.ReadLine();
                ok = double.TryParse(SMoyenne, out moyenne);
            }
            AfficherBulletin(nom, moyenne);
        }
    }
}
