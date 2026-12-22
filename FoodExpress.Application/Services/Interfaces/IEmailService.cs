using FoodExpress.Domain.Models.Entities;

namespace FoodExpress.Application.Services.Interfaces
{
  public interface IEmailService
  {
    void SendOrderReceipt(User user, Order order);
  }
}
