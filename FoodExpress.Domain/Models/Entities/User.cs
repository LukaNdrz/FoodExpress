using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Domain.Models.Entities
{
    public abstract class User
    {
        public int Id { get; }
        public string Username { get; }
        public string Password { get; }
        public string Email { get; }
        public abstract UserRole Role { get; }

        protected User(int id, string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", nameof(username));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.", nameof(password));
            if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
                throw new ArgumentException("Email is not valid.", nameof(email));

            Id = id;
            Username = username;
            Password = password;
            Email = email;
        }

        public bool CheckPassword(string password) => Password == password;
    }
}
