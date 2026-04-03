using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Entities.Core;
using EFitness.Domain.Entities.Memberships;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Infrastructure.Database;


public partial class DatabaseContext : DbContext, IAppDbContext
{
    

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<RoleEntity> Roles { get; set; }
    public DbSet<MemberEntity> Members { get; set; }
    public DbSet<TrainerEntity> Trainers { get; set; }
    public DbSet<AdminEntity> Admins { get; set; }
    public DbSet<NotificationEntity> Notifications { get; set; }
    public DbSet<FeedbackEntity> Feedbacks { get; set; }
    public DbSet<ChatMessageEntity> ChatMessages { get; set; }
    public DbSet<ReportEntity> Reports { get; set; }
    public DbSet<AdminActivityEntity> AdminActivities { get; set; }
    public DbSet<ShopProductEntity> ShopProducts { get; set; }
    public DbSet<CartItemEntity> CartItems { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderItemEntity> OrderItems { get; set; }
    public DbSet<PaymentEntity> Payments { get; set; }
    public DbSet<TrainingPlanEntity> TrainingPlans { get; set; }
    public DbSet<TrainingSessionEntity> TrainingSessions { get; set; }
    public DbSet<TrainingPlanSessionEntity> TrainingPlanSessions { get; set; }
    public DbSet<MealPlanEntity> MealPlans { get; set; }
    public DbSet<MealEntity> Meals { get; set; }
    public DbSet<TrainerAssignmentEntity> TrainerAssignments { get; set; }
    public DbSet<MealPlanAssignmentEntity> MealPlanAssignments { get; set; }
    public DbSet<MembershipEntity> Memberships { get; set; }
    public DbSet<SubscriptionEntity> Subscriptions { get; set; }
    public DbSet<SubscriptionActivityEntity> SubscriptionActivities { get; set; }
    public DbSet<StripeSubscriptionEntity> StripeSubscriptions { get; set; }
    public DbSet<RefreshTokenEntity> RefreshTokens { get; set; }
    public DbSet<ReactionEntity> Reactions { get; set; }
    public DbSet<ReviewEntity> Reviews { get; set; }
    public DbSet<ProductImageEntity> ProductImages { get; set; } = null!;
    public DbSet<UserDeviceTokenEntity> UserDeviceTokens { get; set; } = null!;
    public DbSet<ChatThreadStateEntity> ChatThreadStates { get; set; } = null !;
    public DbSet<ShopProductCategoryEntity> ShopProductCategories { get; set; }
    public DbSet<SupportRequestEntity> SupportRequests { get; set; }
    public DbSet<SupportReplyEntity> SupportReplies { get; set; }
    public DbSet<AuditTrailEntity> AuditTrails { get; set; }

}