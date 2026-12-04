namespace ex4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("give me product price");
            string SPrice = Console.ReadLine();
            bool ok = decimal.TryParse(SPrice, out decimal price);
            while(ok == false || price <= 0)
            {
                Console.WriteLine("give me a write product price");
                 SPrice = Console.ReadLine();
                 ok = decimal.TryParse(SPrice, out  price);
            }
            Console.WriteLine("give me product quantity");
            string Squantity = Console.ReadLine();
            bool Okq = int.TryParse(Squantity, out int quantity);
            while (Okq == false || quantity <= 0) {
                Console.WriteLine("give me a correct product quantity");
                Squantity = Console.ReadLine();
                Okq = int.TryParse(Squantity, out quantity);
            }
            const decimal VAT = 0.19m;
            decimal totalWithoutVat = price * quantity;
            decimal vatAmount = VAT * totalWithoutVat;
            decimal totalWithVat = totalWithoutVat + vatAmount;
            Console.WriteLine($"TotalWithoutVat : {totalWithoutVat:F2} , VatAmount : {vatAmount:F2} , TotalWithVat : {totalWithVat:F2}");
        }
    }
}
