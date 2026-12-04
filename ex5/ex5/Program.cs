namespace ex5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static bool EstBissextile(int annee)
            {
                return (annee % 4 == 0 && annee % 100 != 0) || (annee % 400 == 0);
            }
            bool ok = EstBissextile(2023);
            Console.WriteLine(ok);
        }
    }
}
