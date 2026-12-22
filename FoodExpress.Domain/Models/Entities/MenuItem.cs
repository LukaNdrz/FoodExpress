namespace FoodExpress.Domain.Models.Entities
{
    public abstract class MenuItem
    {
        public string Id { get; }
        public string RestaurantId { get; }
        public string Name { get; private set; }
        public string Category { get; private set; }
        public decimal Price { get; private set; }
        public bool IsAvailable { get; private set; }

       
        public abstract string Details { get; }

        protected MenuItem(string id, string restaurantId, string name, string category, decimal price, bool isAvailable)
        {
            Id = id;
            RestaurantId = restaurantId;
            IsAvailable = isAvailable;
            Rename(name, category);
            ChangePrice(price);
        }

        
        public abstract decimal GetFinalPrice();

        public virtual string DisplayDetails()
        {
            string availability = IsAvailable ? "Available" : "Unavailable";
            return $"[{Id}] {Name} ({Category}) - {GetFinalPrice():F2} ₾ - {availability}";
        }

        [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(Name), nameof(Category))]
        public void Rename(string name, string category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required.", nameof(category));

            Name = name;
            Category = category;
        }

        public void ChangePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");

            Price = price;
        }

        public void Enable() => IsAvailable = true;

        public void Disable() => IsAvailable = false;
    }
}
