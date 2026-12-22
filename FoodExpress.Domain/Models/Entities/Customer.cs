using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
    public class Customer : User
    {
        public override UserRole Role => UserRole.Customer;

        public Customer(int id, string username, string password, string email)
            : base(id, username, password, email)
        {
        }
    }
}
