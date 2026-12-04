namespace ank_Account_Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        class Compte
        {
            private decimal solde;
            public decimal Solde
            {
                get { return solde; }
            }
            public void Deposer(decimal montant)
            {
                solde += montant;
            }
            public bool Retirer(decimal montant)
            {
                if (montant <= solde)
                {
                    solde -= montant;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
