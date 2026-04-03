using System.Net;
using System.Net.Mail;
using EFitness.Application.Common.Interfaces;
using EFitness.Infrastructure.Common.Options;
using Microsoft.Extensions.Options;

namespace EFitness.Infrastructure.Services.Email
{
    public sealed class SmtpEmailService(IOptions<EmailOptions> options) : IEmailService
    {
        private readonly EmailOptions _options = options.Value;

        public async Task SendOrderConfirmationAsync(
            string toEmail,
            string memberName,
            int orderId,
            decimal totalPrice,
            int itemCount,
            CancellationToken cancellationToken = default)
        {
            var subject = $"Order Confirmation – Order #{orderId}";
            var body = BuildOrderConfirmationBody(memberName, orderId, totalPrice, itemCount);

            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = _options.EnableSsl,
                Credentials = new NetworkCredential(_options.Username, _options.Password)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_options.FromAddress, _options.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            await client.SendMailAsync(message, cancellationToken);
        }

        private static string BuildOrderConfirmationBody(string memberName, int orderId, decimal totalPrice, int itemCount) =>
            $"""
            <html>
            <body style="font-family: Arial, sans-serif; color: #111827; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #2563eb;">Order Confirmed!</h2>
              <p>Hi {memberName},</p>
              <p>Thank you for your purchase. Your order has been placed successfully.</p>
              <table style="width:100%; border-collapse:collapse; margin: 1rem 0;">
                <tr>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb; font-weight:600;">Order ID</td>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb;">#{orderId}</td>
                </tr>
                <tr>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb; font-weight:600;">Items</td>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb;">{itemCount}</td>
                </tr>
                <tr>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb; font-weight:600;">Total</td>
                  <td style="padding:0.5rem; border:1px solid #e5e7eb;">${totalPrice:F2}</td>
                </tr>
              </table>
              <p>You can view your order history in the <strong>My Orders</strong> section of the app.</p>
              <p style="color:#6b7280; font-size:0.875rem;">EFitness Team</p>
            </body>
            </html>
            """;
    }
}
