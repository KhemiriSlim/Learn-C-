namespace ex3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] t = new int[8];
            for (int i = 0; i < t.Length; i++)
            {
                bool ok;
                do
                {
                    Console.Write($"Entier {i + 1} : ");
                    ok = int.TryParse(Console.ReadLine(), out t[i]);
                    if (!ok)
                    {
                        Console.WriteLine("Invalid, try again.");
                    }
                } while (!ok);
            }

            // 2. Second largest (different from the max)
            int max = t.Max();
            int second = int.MinValue;
            bool found = false;
            foreach (int x in t)
            {
                if (x == max) continue;
                if (x > second)
                {
                    second = x;
                    found = true;
                }
            }
            if (found)
                Console.WriteLine($"Second largest : {second}");
            else
                Console.WriteLine("Second largest : none (all values are equal)");


            int sum = 0;
            foreach (int x in t) sum += x;
            double avg = (double)sum / t.Length;
            int above = 0;
            foreach (int x in t)
            {
                if (x > avg) above++;
            }
            Console.WriteLine($"Average : {avg:F2} | Above average : {above}");

            bool isPalindrome = true;
            for (int i = 0; i < t.Length / 2; i++)
            {
                if (t[i] != t[t.Length - 1 - i])
                {
                    isPalindrome = false;
                    break;
                }
            }
            Console.WriteLine($"Palindrome : {(isPalindrome ? "yes" : "no")}");

            for (int i = 0; i < t.Length - 1; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < t.Length; j++)
                {
                    if (t[j] > t[maxIndex])
                    {
                        maxIndex = j;
                    }
                }
                int aux = t[i];
                t[i] = t[maxIndex];
                t[maxIndex] = aux;
            }

            Console.Write("Sorted desc : ");
            foreach (int x in t)
            {
                Console.Write(x + " ");
            }
            Console.WriteLine();
        }
    }
}