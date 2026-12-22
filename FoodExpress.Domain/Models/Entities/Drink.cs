namespace FoodExpress.Domain.Models.Entities
{
    public class Drink : MenuItem
    {
        private const int LargeVolumeMl = 1000;
        private const decimal LargeVolumeDiscount = 0.10m;

        public int VolumeMl { get; }

        public override string Details => $"{VolumeMl}ml";

        public Drink(string id, string restaurantId, string name, string category, decimal price, bool isAvailable,
            int volumeMl)
            : base(id, restaurantId, name, category, price, isAvailable)
        {
            if (volumeMl <= 0)
                throw new ArgumentOutOfRangeException(nameof(volumeMl), "Volume must be positive.");

            VolumeMl = volumeMl;
        }

        
        public override decimal GetFinalPrice() =>
            VolumeMl >= LargeVolumeMl
                ? Math.Round(Price * (1 - LargeVolumeDiscount), 2, MidpointRounding.AwayFromZero)
                : Price;

        public override string DisplayDetails() =>
            $"{base.DisplayDetails()} | Volume: {VolumeMl} ml";
    }
}
