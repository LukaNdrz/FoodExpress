namespace FoodExpress.Domain.Models.Entities
{
  // Keeps its own copy of the name and price, so later menu changes do not affect old orders.
  public class OrderItem
  {
    public string OrderId { get; }
    public string ItemId { get; }
    public string Name { get; }
    public string Type { get; } // "Pizza", "Drink" or "Dessert". Not saved to file, so it is empty for loaded orders.
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal LineTotal => UnitPrice * Quantity;

    public OrderItem(string orderId, string itemId, string name, int quantity, decimal unitPrice, string type = "")
    {
      if (quantity <= 0)
        throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be a positive whole number.");
      if (unitPrice <= 0)
        throw new ArgumentOutOfRangeException(nameof(unitPrice), "Price must be positive.");

      OrderId = orderId;
      ItemId = itemId;
      Name = name;
      Quantity = quantity;
      UnitPrice = unitPrice;
      Type = type;
    }
  }
}
