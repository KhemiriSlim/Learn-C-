namespace School_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Addresse adr1 = new Addresse("Mateur", "Bizert");
            Addresse adr2 = new Addresse("Gooba", "Tunis");
            Console.WriteLine(adr1 == adr2);
        }
    }
}
