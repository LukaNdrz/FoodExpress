namespace FoodExpress.Domain.Models.Entities
{
    public class Cart
    {
        private readonly List<CartItem> _items = new();

        public int UserId { get; }
        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();
        public decimal TotalPrice { get; private set; }
        public bool IsEmpty => _items.Count == 0;

        public Cart(int userId)
        {
            UserId = userId;
        }

        public void AddItem(MenuItem menuItem, int quantity)
        {
            ArgumentNullException.ThrowIfNull(menuItem);
            if (!menuItem.IsAvailable)
                throw new InvalidOperationException($"{menuItem.Name} is not available.");
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be a positive whole number.");

            CartItem? existing = _items.FirstOrDefault(i => i.MenuItem.Id == menuItem.Id);
            if (existing is null)
                _items.Add(new CartItem(menuItem, quantity));
            else
                existing.SetQuantity(existing.Quantity + quantity);

            RecalculateTotal();
        }

        public void RemoveItem(string menuItemId)
        {
            _items.Remove(FindItem(menuItemId));
            RecalculateTotal();
        }

        public void ChangeQuantity(string menuItemId, int quantity)
        {
            FindItem(menuItemId).SetQuantity(quantity);
            RecalculateTotal();
        }

        public void Clear()
        {
            _items.Clear();
            RecalculateTotal();
        }

        private CartItem FindItem(string menuItemId) =>
            _items.FirstOrDefault(i => i.MenuItem.Id == menuItemId)
            ?? throw new InvalidOperationException($"Item {menuItemId} is not in the cart.");

        private void RecalculateTotal() => TotalPrice = _items.Sum(i => i.LineTotal);
    }
}
