using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
    public class Dessert : MenuItem
    {
        private const decimal SharingMultiplier = 1.5m;

        public PortionSize Portion { get; }

        public override string Details => Portion.ToString();

        public Dessert(string id, string restaurantId, string name, string category, decimal price, bool isAvailable,
            PortionSize portion)
            : base(id, restaurantId, name, category, price, isAvailable)
        {
            Portion = portion;
        }

       
        public override decimal GetFinalPrice() =>
            Portion == PortionSize.Sharing
                ? Math.Round(Price * SharingMultiplier, 2, MidpointRounding.AwayFromZero)
                : Price;

        public override string DisplayDetails() =>
            $"{base.DisplayDetails()} | Portion: {Portion}";
    }
}
