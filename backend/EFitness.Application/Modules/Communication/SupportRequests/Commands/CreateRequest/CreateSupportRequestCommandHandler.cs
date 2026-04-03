using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateRequest
{
    public sealed class CreateSupportRequestCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<CreateSupportRequestCommand, int>
    {
        public async Task<int> Handle(CreateSupportRequestCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currentUserRole, "Trainer", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "SUPPORT_REQUEST_CREATE_FORBIDDEN",
                    "Only members and trainers can create support requests.");
            }

            var userExists = await ctx.Users
                .AnyAsync(x => x.UserId == currentUserId, ct);

            if (!userExists)
                throw new ValidationException("Current user is invalid.");

            var entity = new SupportRequestEntity
            {
                Subject = request.Subject.Trim(),
                Description = request.Description.Trim(),
                Status = SupportRequestStatus.Open,
                CreatedByUserId = currentUserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            ctx.SupportRequests.Add(entity);
            await ctx.SaveChangesAsync(ct);

            ctx.AuditTrails.Add(new AuditTrailEntity
            {
                EntityName = "SupportRequest",
                EntityId = entity.SupportRequestId,
                ActionType = "Created",
                FieldName = "Status",
                OldValue = null,
                NewValue = entity.Status.ToString(),
                ChangedByUserId = currentUserId,
                ChangedAt = DateTime.UtcNow
            });

            await ctx.SaveChangesAsync(ct);

            var adminUserIds = await ctx.Users
                .Where(x => x.Role != null && x.Role.Name == "Admin" && x.IsActive)
                .Select(x => x.UserId)
                .ToListAsync(ct);

            foreach (var adminUserId in adminUserIds)
            {
                await notificationService.CreateAsync(
                    userId: adminUserId,
                    title: "New Support Request",
                    message: $"A new support request has been submitted: {entity.Subject}.",
                    category: NotificationCategory.System,
                    priority: NotificationPriority.High,
                    actionUrl: "/admin/management",
                    ct: ct);
            }

            return entity.SupportRequestId;
        }
    }
}