using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Entities.Core;
using EFitness.Domain.Entities.Memberships;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<ShopProductEntity> ShopProducts { get; }
    DbSet<CartItemEntity> CartItems { get; }
    DbSet<MemberEntity> Members { get; }
    DbSet<UserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<OrderEntity> Orders { get; }
    public DbSet<RoleEntity> Roles { get; }
    DbSet<TrainerEntity> Trainers { get; }
    DbSet<ReactionEntity> Reactions { get; }
    DbSet<FeedbackEntity> Feedbacks { get; }
    DbSet<ReviewEntity> Reviews { get; }
    DbSet<MembershipEntity> Memberships { get; }
    DbSet<SubscriptionEntity> Subscriptions { get; }
    DbSet<SubscriptionActivityEntity> SubscriptionActivities { get; }
    DbSet<StripeSubscriptionEntity> StripeSubscriptions { get; }
    DbSet<ProductImageEntity> ProductImages { get; }
    DbSet<NotificationEntity> Notifications { get; }
    DbSet<ChatMessageEntity> ChatMessages { get; }
    DbSet<UserDeviceTokenEntity> UserDeviceTokens { get; }
    DbSet<TrainerAssignmentEntity> TrainerAssignments { get; }
    DbSet<MealPlanEntity> MealPlans { get; }
    DbSet<MealPlanAssignmentEntity> MealPlanAssignments { get; }
    DbSet<TrainingPlanEntity> TrainingPlans { get; }
    DbSet<TrainingSessionEntity> TrainingSessions { get; }
    DbSet<TrainingPlanSessionEntity> TrainingPlanSessions { get; }
    DbSet<ChatThreadStateEntity> ChatThreadStates { get; }
    DbSet<ShopProductCategoryEntity> ShopProductCategories { get; }
    DbSet<SupportRequestEntity> SupportRequests { get; }
    DbSet<SupportReplyEntity> SupportReplies { get; }
    DbSet<AuditTrailEntity> AuditTrails { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}