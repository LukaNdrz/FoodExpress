using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
  public class Order
  {
    private readonly List<OrderItem> _items;

    public string Id { get; }
    public int UserId { get; }
    public DateTime CreatedAt { get; }
    public string Address { get; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public decimal Subtotal => _items.Sum(i => i.LineTotal);
    public decimal DeliveryFee { get; }
    public decimal Discount { get; }
    public decimal Total => Subtotal + DeliveryFee - Discount;
    public OrderStatus Status { get; private set; }

    // Used to restore a saved order from file. New orders are made with Create().
    public Order(string id, int userId, DateTime createdAt, string address, IEnumerable<OrderItem> items,
        decimal deliveryFee, decimal discount, OrderStatus status)
    {
      if (string.IsNullOrWhiteSpace(address))
        throw new ArgumentException("Delivery address is required.", nameof(address));

      _items = items.ToList();
      if (_items.Count == 0)
        throw new InvalidOperationException("An order must have at least one item.");
      if (deliveryFee < 0)
        throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee cannot be negative.");
      if (discount < 0 || discount > Subtotal)
        throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between 0 and the subtotal.");

      Id = id;
      UserId = userId;
      CreatedAt = createdAt;
      Address = address;
      DeliveryFee = deliveryFee;
      Discount = discount;
      Status = status;
    }

    public static Order Create(string id, Cart cart, string address, decimal deliveryFee, decimal discount = 0)
    {
      if (cart.IsEmpty)
        throw new InvalidOperationException("Cannot create an order from an empty cart.");

      CartItem? unavailable = cart.Items.FirstOrDefault(i => !i.MenuItem.IsAvailable);
      if (unavailable is not null)
        throw new InvalidOperationException($"{unavailable.MenuItem.Name} is no longer available.");

      IEnumerable<OrderItem> items = cart.Items.Select(i =>
          new OrderItem(id, i.MenuItem.Id, i.MenuItem.Name, i.Quantity, i.MenuItem.GetFinalPrice(),
              i.MenuItem.GetType().Name));

      return new Order(id, cart.UserId, DateTime.Now, address, items, deliveryFee, discount, OrderStatus.Created);
    }

    public void Confirm() => MoveTo(OrderStatus.Confirmed, OrderStatus.Created);

    public void StartPreparing() => MoveTo(OrderStatus.Preparing, OrderStatus.Confirmed);

    public void SendForDelivery() => MoveTo(OrderStatus.OnTheWay, OrderStatus.Preparing);

    public void CompleteDelivery() => MoveTo(OrderStatus.Delivered, OrderStatus.OnTheWay);

    public void Cancel() => MoveTo(OrderStatus.Cancelled, OrderStatus.Created, OrderStatus.Confirmed);

    private void MoveTo(OrderStatus next, params OrderStatus[] allowedFrom)
    {
      if (!allowedFrom.Contains(Status))
        throw new InvalidOperationException($"Order {Id} cannot change from {Status} to {next}.");

      Status = next;
    }
  }
}
