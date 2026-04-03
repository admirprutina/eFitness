using Stripe;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Services
{
    public interface IStripeCustomerService
    {
        Task<string> CreateCustomerAsync(
            string email,
            string name,
            Dictionary<string, string> metadata,
            CancellationToken ct);

        Task<Customer> GetCustomerAsync(string customerId, CancellationToken ct);

        Task<Customer> UpdateCustomerAsync(
            string customerId,
            string? email = null,
            string? name = null,
            Dictionary<string, string>? metadata = null,
            CancellationToken ct = default);
    }

    public sealed class StripeCustomerService : IStripeCustomerService
    {
        public async Task<string> CreateCustomerAsync(
            string email,
            string name,
            Dictionary<string, string> metadata,
            CancellationToken ct)
        {
            var options = new CustomerCreateOptions
            {
                Email = email,
                Name = name,
                Metadata = metadata
            };

            var service = new CustomerService();
            var customer = await service.CreateAsync(options, cancellationToken: ct);
            return customer.Id;
        }

        public async Task<Customer> GetCustomerAsync(string customerId, CancellationToken ct)
        {
            var service = new CustomerService();
            return await service.GetAsync(customerId, cancellationToken: ct);
        }

        public async Task<Customer> UpdateCustomerAsync(
            string customerId,
            string? email = null,
            string? name = null,
            Dictionary<string, string>? metadata = null,
            CancellationToken ct = default)
        {
            var options = new CustomerUpdateOptions();

            if (!string.IsNullOrEmpty(email))
                options.Email = email;

            if (!string.IsNullOrEmpty(name))
                options.Name = name;

            if (metadata != null)
                options.Metadata = metadata;

            var service = new CustomerService();
            return await service.UpdateAsync(customerId, options, cancellationToken: ct);
        }
    }
}
