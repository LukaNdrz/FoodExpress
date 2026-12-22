using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
    public class Pizza : MenuItem
    {
        private const decimal StuffedDoughFee = 3.00m;

        public PizzaSize Size { get; }
        public DoughType Dough { get; }

        public override string Details => $"{Size};{Dough}";

        public Pizza(string id, string restaurantId, string name, string category, decimal price, bool isAvailable,
            PizzaSize size, DoughType dough)
            : base(id, restaurantId, name, category, price, isAvailable)
        {
            Size = size;
            Dough = dough;
        }

        
        public override decimal GetFinalPrice() =>
            Dough == DoughType.Stuffed ? Price + StuffedDoughFee : Price;

        public override string DisplayDetails() =>
            $"{base.DisplayDetails()} | Size: {Size}, Dough: {Dough}";
    }
}
