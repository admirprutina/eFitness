using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.Update
{
    public sealed class UpdateSupportRequestStatusCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<UpdateSupportRequestStatusCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateSupportRequestStatusCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "SUPPORT_STATUS_UPDATE_FORBIDDEN",
                    "Only admins can update support request status.");
            }

            var entity = await ctx.SupportRequests
                .FirstOrDefaultAsync(x => x.SupportRequestId == request.SupportRequestId, ct);

            if (entity is null)
                throw new NotFoundException($"Support request (ID={request.SupportRequestId}) not found.");

            if (entity.Status == SupportRequestStatus.Closed)
                throw new BusinessRuleException(
                    "SUPPORT_REQUEST_ALREADY_CLOSED",
                    "Cannot change status of a closed support request.");

            var oldStatus = entity.Status.ToString();
            var newStatus = request.Status.ToString();

            entity.Status = request.Status;
            entity.UpdatedAt = DateTime.UtcNow;

            await ctx.SaveChangesAsync(ct);

            ctx.AuditTrails.Add(new AuditTrailEntity
            {
                EntityName = "SupportRequest",
                EntityId = entity.SupportRequestId,
                ActionType = "StatusChanged",
                FieldName = "Status",
                OldValue = oldStatus,
                NewValue = newStatus,
                ChangedByUserId = currentUserId,
                ChangedAt = DateTime.UtcNow
            });

            await ctx.SaveChangesAsync(ct);

            var ownerRole = await ctx.Users
                .Where(x => x.UserId == entity.CreatedByUserId)
                .Select(x => x.Role != null ? x.Role.Name : null)
                .FirstOrDefaultAsync(ct);

            var ownerSupportUrl = string.Equals(ownerRole, "Trainer", StringComparison.OrdinalIgnoreCase)
                ? "/trainer/support"
                : "/member/support";

            await notificationService.CreateAsync(
                userId: entity.CreatedByUserId,
                title: "Support Request Updated",
                message: $"Your support request '{entity.Subject}' status was changed to {newStatus}.",
                category: NotificationCategory.System,
                priority: NotificationPriority.High,
                actionUrl: ownerSupportUrl,
                ct: ct);

            return Unit.Value;
        }
    }
}