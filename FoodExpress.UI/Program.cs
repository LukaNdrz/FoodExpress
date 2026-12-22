using FoodExpress.Application.Services.Implementations;
using FoodExpress.Application.Services.Interfaces;
using FoodExpress.Domain.Models.Entities;
using FoodExpress.Domain.Models.Enums;
using FoodExpress.Infrastructure.Email;

namespace FoodExpress.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
      var customer = new Customer(1001, "BublikiFrFr", "pass123", "lnadiradze1234@gmail.com");
      var drink = new Drink("D01", "R01", "Lemonade", "Drink", 5.50m, true, 500);

      var cart = new Cart(customer.Id);
      cart.AddItem(drink, 1);

      var order = Order.Create("O901", cart, "Tbilisi, Chavchavadze 12", 4.00m);

      IEmailService emailService = new EmailService(new EmailRepository());
      emailService.SendOrderReceipt(customer, order);
    }
    }
}
