namespace FoodExpress.Domain.Models.Entities
{
    public class CartItem
    {
        public MenuItem MenuItem { get; }
        public int Quantity { get; private set; }
        public decimal LineTotal => MenuItem.GetFinalPrice() * Quantity;

       
        internal CartItem(MenuItem menuItem, int quantity)
        {
            MenuItem = menuItem;
            SetQuantity(quantity);
        }

        internal void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be a positive whole number.");

            Quantity = quantity;
        }
    }
}
