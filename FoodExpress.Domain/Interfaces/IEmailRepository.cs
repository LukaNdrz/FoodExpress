namespace FoodExpress.Domain.Interfaces
{
    public interface IEmailRepository
    {
        void SendEmail(string to, string subject, string body);
    }
}
