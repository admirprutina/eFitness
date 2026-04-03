using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateReply
{
    public sealed class CreateSupportReplyCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<CreateSupportReplyCommand, int>
    {
        public async Task<int> Handle(CreateSupportReplyCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            var supportRequest = await ctx.SupportRequests
                .FirstOrDefaultAsync(x => x.SupportRequestId == request.SupportRequestId, ct);

            if (supportRequest is null)
                throw new NotFoundException($"Support request (ID={request.SupportRequestId}) not found.");

            var isOwner = supportRequest.CreatedByUserId == currentUserId;
            var isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);

            if (!isOwner && !isAdmin)
                throw new BusinessRuleException(
                    "SUPPORT_REPLY_FORBIDDEN",
                    "You are not allowed to reply to this support request.");

            if (supportRequest.Status == SupportRequestStatus.Closed)
                throw new BusinessRuleException(
                    "SUPPORT_REQUEST_CLOSED",
                    "Cannot reply to a closed support request.");

            var entity = new SupportReplyEntity
            {
                SupportRequestId = request.SupportRequestId,
                Message = request.Message.Trim(),
                SentByUserId = currentUserId,
                SentAt = DateTime.UtcNow
            };

            ctx.SupportReplies.Add(entity);
            supportRequest.UpdatedAt = DateTime.UtcNow;

            await ctx.SaveChangesAsync(ct);

            ctx.AuditTrails.Add(new AuditTrailEntity
            {
                EntityName = "SupportRequest",
                EntityId = request.SupportRequestId,
                ActionType = "ReplyAdded",
                FieldName = null,
                OldValue = null,
                NewValue = entity.Message,
                ChangedByUserId = currentUserId,
                ChangedAt = DateTime.UtcNow
            });

            await ctx.SaveChangesAsync(ct);

            if (isAdmin)
            {
                var ownerRole = await ctx.Users
                    .Where(x => x.UserId == supportRequest.CreatedByUserId)
                    .Select(x => x.Role != null ? x.Role.Name : null)
                    .FirstOrDefaultAsync(ct);

                var ownerSupportUrl = string.Equals(ownerRole, "Trainer", StringComparison.OrdinalIgnoreCase)
                    ? "/trainer/support"
                    : "/member/support";

                await notificationService.CreateAsync(
                    userId: supportRequest.CreatedByUserId,
                    title: "New Support Reply",
                    message: $"Admin replied to your support request: {supportRequest.Subject}.",
                    category: NotificationCategory.System,
                    priority: NotificationPriority.High,
                    actionUrl: ownerSupportUrl,
                    ct: ct);
            }
            else
            {
                var adminUserIds = await ctx.Users
                    .Where(x => x.Role != null && x.Role.Name == "Admin" && x.IsActive)
                    .Select(x => x.UserId)
                    .ToListAsync(ct);

                foreach (var adminUserId in adminUserIds)
                {
                    await notificationService.CreateAsync(
                        userId: adminUserId,
                        title: "New Support Reply",
                        message: $"A new reply was added to support request: {supportRequest.Subject}.",
                        category: NotificationCategory.System,
                        priority: NotificationPriority.High,
                        actionUrl: "/admin/management",
                        ct: ct);
                }
            }

            return entity.SupportReplyId;
        }
    }
}