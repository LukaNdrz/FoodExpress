using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
    public class Admin : User
    {
        public override UserRole Role => UserRole.Admin;

        public Admin(int id, string username, string password, string email)
            : base(id, username, password, email)
        {
        }
    }
}
