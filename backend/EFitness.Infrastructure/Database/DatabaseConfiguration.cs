using EFitness.Domain.Common;
using EFitness.Domain.Entities;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Entities.Core;
using EFitness.Infrastructure.Database.Seeders;
using System.Linq.Expressions;

namespace EFitness.Infrastructure.Database;

public partial class DatabaseContext
{
    private DateTime UtcNow => _clock.GetUtcNow().UtcDateTime;

    private void ApplyAuditAndSoftDelete()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = UtcNow;
                    entry.Entity.ModifiedAtUtc = null;
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModifiedAtUtc = UtcNow;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.ModifiedAtUtc = UtcNow;
                    break;
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<decimal?>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
        StaticDataSeeder.Seed(modelBuilder);

        ApplyGlobalFielters(modelBuilder);

        modelBuilder.Entity<UserEntity>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MemberEntity>()
            .HasOne(m => m.User)
            .WithOne(u => u.Member)
            .HasForeignKey<MemberEntity>(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrainerEntity>()
            .HasOne(t => t.User)
            .WithOne(u => u.Trainer)
            .HasForeignKey<TrainerEntity>(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AdminEntity>()
            .HasOne(a => a.User)
            .WithOne(u => u.Admin)
            .HasForeignKey<AdminEntity>(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NotificationEntity>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.Message)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.Status)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.Category)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.Priority)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.ActionUrl)
            .HasMaxLength(300);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.IsRead)
            .HasDefaultValue(false);

        modelBuilder.Entity<NotificationEntity>()
            .Property(n => n.SentAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<UserDeviceTokenEntity>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserDeviceTokenEntity>()
            .Property(t => t.Token)
            .IsRequired()
            .HasMaxLength(512);

        modelBuilder.Entity<FeedbackEntity>()
            .HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReportEntity>()
            .HasOne(r => r.Admin)
            .WithMany(a => a.Reports)
            .HasForeignKey(r => r.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AdminActivityEntity>()
            .HasOne(a => a.Admin)
            .WithMany(ad => ad.Activities)
            .HasForeignKey(a => a.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShopProductEntity>()
            .HasOne(p => p.Admin)
            .WithMany(a => a.Products)
            .HasForeignKey(p => p.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderEntity>()
            .HasOne(o => o.Member)
            .WithMany(m => m.Orders)
            .HasForeignKey(o => o.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PaymentEntity>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrainingPlanEntity>()
            .HasOne(tp => tp.Member)
            .WithMany(m => m.TrainingPlans)
            .HasForeignKey(tp => tp.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrainingPlanEntity>()
            .HasOne(tp => tp.Trainer)
            .WithMany(t => t.TrainingPlans)
            .HasForeignKey(tp => tp.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrainingPlanSessionEntity>()
            .HasOne(tps => tps.TrainingPlan)
            .WithMany(tp => tp.TrainingPlanSessions)
            .HasForeignKey(tps => tps.TrainingPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrainingPlanSessionEntity>()
            .HasOne(tps => tps.Session)
            .WithMany(ts => ts.TrainingPlanSessions)
            .HasForeignKey(tps => tps.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MealPlanEntity>()
            .HasOne(mp => mp.Member)
            .WithMany(m => m.MealPlans)
            .HasForeignKey(mp => mp.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MealEntity>()
            .HasOne(m => m.MealPlan)
            .WithMany(mp => mp.Meals)
            .HasForeignKey(m => m.MealPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MealPlanAssignmentEntity>()
            .HasOne(a => a.Member)
            .WithMany()
            .HasForeignKey(a => a.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MealPlanAssignmentEntity>()
            .HasOne(a => a.MealPlan)
            .WithMany()
            .HasForeignKey(a => a.MealPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatMessageEntity>()
            .HasOne(cm => cm.Member)
            .WithMany(m => m.ChatMessages)
            .HasForeignKey(cm => cm.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChatMessageEntity>()
            .HasOne(cm => cm.Trainer)
            .WithMany(t => t.ChatMessages)
            .HasForeignKey(cm => cm.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatMessageEntity>()
            .Property(cm => cm.Content)
            .IsRequired()
            .HasMaxLength(1000);

        modelBuilder.Entity<SupportRequestEntity>()
            .HasOne(sr => sr.CreatedByUser)
            .WithMany(u => u.CreatedSupportRequests)
            .HasForeignKey(sr => sr.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportRequestEntity>()
            .Property(sr => sr.Subject)
            .IsRequired()
            .HasMaxLength(150);

        modelBuilder.Entity<SupportRequestEntity>()
            .Property(sr => sr.Description)
            .IsRequired()
            .HasMaxLength(2000);

        modelBuilder.Entity<SupportRequestEntity>()
            .Property(sr => sr.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<SupportReplyEntity>()
            .HasOne(sr => sr.SupportRequest)
            .WithMany(r => r.Replies)
            .HasForeignKey(sr => sr.SupportRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SupportReplyEntity>()
            .HasOne(sr => sr.SentByUser)
            .WithMany(u => u.SentSupportReplies)
            .HasForeignKey(sr => sr.SentByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportReplyEntity>()
            .Property(sr => sr.Message)
            .IsRequired()
            .HasMaxLength(2000);

        modelBuilder.Entity<AuditTrailEntity>()
            .HasOne(a => a.ChangedByUser)
            .WithMany()
            .HasForeignKey(a => a.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AuditTrailEntity>()
            .Property(a => a.EntityName)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<AuditTrailEntity>()
            .Property(a => a.ActionType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<AuditTrailEntity>()
            .Property(a => a.FieldName)
            .HasMaxLength(50);

        modelBuilder.Entity<AuditTrailEntity>()
            .Property(a => a.OldValue)
            .HasMaxLength(200);

        modelBuilder.Entity<AuditTrailEntity>()
            .Property(a => a.NewValue)
            .HasMaxLength(200);

        modelBuilder.Entity<TrainerAssignmentEntity>()
            .HasOne(ta => ta.Member)
            .WithMany(m => m.TrainerAssignments)
            .HasForeignKey(ta => ta.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrainerAssignmentEntity>()
            .HasOne(ta => ta.Trainer)
            .WithMany(t => t.TrainerAssignments)
            .HasForeignKey(ta => ta.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SubscriptionEntity>()
            .HasOne(s => s.Member)
            .WithMany(m => m.Subscriptions)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SubscriptionEntity>()
            .HasOne(s => s.Membership)
            .WithMany(mb => mb.Subscriptions)
            .HasForeignKey(s => s.MembershipId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReactionEntity>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReactionEntity>()
            .HasOne(r => r.Feedback)
            .WithMany(f => f.Reactions)
            .HasForeignKey(r => r.FeedbackId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReviewEntity>()
            .HasOne(rv => rv.User)
            .WithMany()
            .HasForeignKey(rv => rv.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReviewEntity>()
            .HasOne(rv => rv.Trainer)
            .WithMany(t => t.Reviews)
            .HasForeignKey(rv => rv.TrainerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StripeSubscriptionEntity>()
            .HasOne(ss => ss.Subscription)
            .WithMany()
            .HasForeignKey(ss => ss.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChatThreadStateEntity>()
            .HasIndex(x => new { x.MemberId, x.TrainerId })
            .IsUnique();
    }

    private void ApplyGlobalFielters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var prop = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var compare = Expression.Equal(prop, Expression.Constant(false));
                var lambda = Expression.Lambda(compare, parameter);

                modelBuilder.Entity(entityType.ClrType)
                            .HasQueryFilter(lambda);
            }
        }
    }

    public override int SaveChanges()
    {
        ApplyAuditAndSoftDelete();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        ApplyAuditAndSoftDelete();
        return base.SaveChangesAsync(cancellationToken);
    }
}