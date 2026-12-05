using System;
using System.Collections.Generic;

namespace SMART_FOOD_SCANNER
{
    public class Product
    {
        public int Id { get; private set; }
        public string Barcode { get; private set; }
        public string Name { get; private set; }
        public string Brand { get; private set; }
        public string Category { get; private set; }
        public List<Ingredient> Ingredients { get; private set; }
        public List<string> Traces { get; private set; }
        public double? EnergyKcal { get; private set; }
        public double? Proteins { get; private set; }
        public double? Carbs { get; private set; }
        public double? Sugars { get; private set; }
        public double? Fats { get; private set; }
        public double? Salt { get; private set; }

        public bool IsDataComplete =>
            Ingredients.Count > 0 &&
            EnergyKcal.HasValue && Proteins.HasValue && Carbs.HasValue &&
            Sugars.HasValue && Fats.HasValue && Salt.HasValue;

        public Product(int id, string barcode, string name, string brand, string category,
            List<Ingredient> ingredients,
            double? energyKcal, double? proteins, double? carbs,
            double? sugars, double? fats, double? salt)
        {
            if (id <= 0)
                throw new ArgumentException("Product Id must be positive.");
            if (string.IsNullOrWhiteSpace(barcode))
                throw new ArgumentException("Product barcode cannot be empty.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            Id = id;
            Barcode = barcode.Trim();
            Name = name.Trim();
            Brand = string.IsNullOrWhiteSpace(brand) ? "Unknown" : brand.Trim();
            Category = string.IsNullOrWhiteSpace(category) ? "Unknown" : category.Trim();

            Ingredients = ingredients != null
                ? new List<Ingredient>(ingredients)
                : new List<Ingredient>();
            Traces = new List<string>();

            EnergyKcal = Check(energyKcal, nameof(EnergyKcal));
            Proteins = Check(proteins, nameof(Proteins));
            Carbs = Check(carbs, nameof(Carbs));
            Sugars = Check(sugars, nameof(Sugars));
            Fats = Check(fats, nameof(Fats));
            Salt = Check(salt, nameof(Salt));
        }

        private static double? Check(double? value, string field)
        {
            if (value.HasValue && value.Value < 0)
                throw new ArgumentException($"Invalid value for {field}: {value.Value} (must be >= 0).");
            return value;
        }

        public override string ToString()
        {
            return $"[{Barcode}] {Name} - {Brand} ({Category})";
        }
    }
}