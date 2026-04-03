using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Checkout
{
    public sealed class CheckoutCommandHandler(IAppDbContext ctx, INotificationService notifications, IEmailService emailService)
        : IRequestHandler<CheckoutCommand, CheckoutResultDto>
    {
        public async Task<CheckoutResultDto> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            var cartItems = await ctx.CartItems
                .Include(c => c.Product)
                .Where(c => c.MemberId == request.MemberId)
                .ToListAsync(cancellationToken);

            if (cartItems.Count == 0)
                throw new BusinessRuleException("EMPTY_CART", "Cart is empty. Add items before checking out.");

            var member = await ctx.Members
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.MemberId == request.MemberId, cancellationToken)
                ?? throw new NotFoundException("Member not found.");

            foreach (var item in cartItems)
            {
                if (item.Product.Quantity < item.Quantity)
                    throw new BusinessRuleException("INSUFFICIENT_STOCK",
                        $"Insufficient stock for '{item.Product.Name}'. Available: {item.Product.Quantity}.");
            }

            var orderItems = cartItems.Select(c => new OrderItemEntity
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                Price = c.Product.Price
            }).ToList();

            decimal totalPrice = orderItems.Sum(i => i.Price * i.Quantity);

            var order = new OrderEntity
            {
                MemberId = request.MemberId,
                OrderedAt = DateTime.UtcNow,
                Status = "Pending",
                TotalPrice = totalPrice,
                Items = orderItems
            };

            ctx.Orders.Add(order);

            foreach (var item in cartItems)
                item.Product.Quantity -= item.Quantity;

            ctx.CartItems.RemoveRange(cartItems);

            await ctx.SaveChangesAsync(cancellationToken);

            await notifications.CreateAsync(
                member.UserId,
                "Order Placed",
                $"Your order #{order.OrderId} has been placed successfully. Total: ${totalPrice:F2}.",
                NotificationCategory.Shop,
                NotificationPriority.Normal,
                ct: cancellationToken);

            await emailService.SendOrderConfirmationAsync(
                member.User.Email,
                $"{member.User.FirstName} {member.User.LastName}",
                order.OrderId,
                totalPrice,
                orderItems.Count,
                cancellationToken);

            return new CheckoutResultDto(order.OrderId, totalPrice, orderItems.Count);
        }
    }
}
