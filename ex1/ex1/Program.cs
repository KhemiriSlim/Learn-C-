namespace ex1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double grade;
            bool ok;

            do
            {
                Console.Write("Grade: ");
                string? input = Console.ReadLine();
                ok = double.TryParse(input, out grade);

                if (!ok || grade < 0 || grade > 20)
                {
                    Console.WriteLine("Invalid, try again.");
                }
            } while (!ok || grade < 0 || grade > 20);

            string mention = grade switch
            {
                >= 16 => "Très bien",
                >= 12 => "Bien",
                >= 10 => "Passable",
                _ => "Ajourné"
            };

            string result = grade >= 10 ? "Admis" : "Ajourné";

            Console.WriteLine($"Mention: {mention}");
            Console.WriteLine($"Result: {result}");
        }
    }
}