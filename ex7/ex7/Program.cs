namespace ex7
{
    internal class Program
    {
        static bool Estremier(int n)
        {
            if (n == 0 || n == 1) return false;
            for (int i =2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        static long Factorielle(int n)
        {
            if (n == 0) return 1;
            long fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            return fact;
        }
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++)
                Console.WriteLine(Estremier(i));
        }
    }
}
