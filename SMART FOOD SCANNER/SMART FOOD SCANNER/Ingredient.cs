using System;

namespace SMART_FOOD_SCANNER
{
    public class Ingredient
    {
        private string _name = string.Empty;
        private string _originStatus = "Unknown";

        public int Id { get; private set; }
        public bool IsAllergen { get; private set; }
        public bool IsAnimalOrigin { get; private set; }

        public string Name
        {
            get { return _name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ingredient name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string OriginStatus
        {
            get { return _originStatus; }
            private set
            {
                _originStatus = string.IsNullOrWhiteSpace(value) ? "Unknown" : value.Trim();
            }
        }

        public Ingredient(int id, string name, bool isAllergen, bool isAnimalOrigin, string originStatus)
        {
            if (id <= 0)
                throw new ArgumentException("Ingredient Id must be positive.");

            Id = id;
            Name = name;               
            IsAllergen = isAllergen;
            IsAnimalOrigin = isAnimalOrigin;
            OriginStatus = originStatus;
        }

        public override string ToString()
        {
            return $"Ingredient: {Name}, Allergen: {(IsAllergen ? "Yes" : "No")}, " +
                   $"Animal Origin: {(IsAnimalOrigin ? "Yes" : "No")}, Origin Status: {OriginStatus}";
        }
    }
}