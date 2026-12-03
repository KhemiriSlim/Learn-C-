namespace ex2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("donner une phrase : ");
            string ch = Console.ReadLine() ?? "";
            string trimmed = ch.Trim();

            Console.WriteLine($"Length : {trimmed.Length}");

            string voyelles = "AEIOU";
            int nbV = 0;
            foreach (char c in trimmed)
            {
                if (voyelles.Contains(char.ToUpper(c)))
                {
                    nbV++;
                }
            }
            Console.WriteLine($"Voyelles : {nbV}");


            Console.WriteLine($"Majuscules : {trimmed.ToUpper()}");

            string[] words = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"Words : {words.Length}");

            string first = "none";
            foreach (string w in words)
            {
                if (w.ToLower().Contains('a'))
                {
                    first = w;
                    break;
                }
            }
            Console.WriteLine($"First word with 'a' : {first}");
        }
    }
}