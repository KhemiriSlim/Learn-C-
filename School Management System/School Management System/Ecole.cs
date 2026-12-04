using System;
using System.Collections.Generic;
using System.Text;

namespace School_Management_System
{
    public class Ecole
    {
        public static int NombrePersonnes { get; private set; }
        public static void AfficherNombrePersonnes()
        {
            Console.WriteLine($"Nombre de personnes dans l'école: {NombrePersonnes}");
        }
    }
}
