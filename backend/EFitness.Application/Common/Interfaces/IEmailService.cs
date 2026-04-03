namespace EFitness.Application.Common.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(
            string toEmail,
            string memberName,
            int orderId,
            decimal totalPrice,
            int itemCount,
            CancellationToken cancellationToken = default);
    }
}
