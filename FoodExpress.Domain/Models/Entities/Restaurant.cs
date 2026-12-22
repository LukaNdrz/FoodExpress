namespace FoodExpress.Domain.Models.Entities
{
    public class Restaurant
    {
        public string Id { get; }
        public string Name { get; }
        public bool IsOpen { get; private set; }

        public Restaurant(string id, string name, bool isOpen)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Restaurant name is required.", nameof(name));

            Id = id;
            Name = name;
            IsOpen = isOpen;
        }

        public void Open() => IsOpen = true;

        public void Close() => IsOpen = false;
    }
}
