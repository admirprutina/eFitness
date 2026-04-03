using EFitness.Domain.Entities.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class UserEntity
    {
        [Key]
        public int UserId { get; set; }     
        
        public string FirstName { get; set; } = null!;   
        public string LastName { get; set; } = null!;    
        public string Email { get; set; } = null!;       
        public string PasswordHash { get; set; } = null!;    
        public DateTime RegisteredAt { get; set; }       
        public bool IsActive { get; set; }
        public int TokenVersion { get; set; } = 0;
        public int FailedLoginAttempts { get; set; }

        public int RoleId { get; set; }                  
        public RoleEntity Role { get; set; } = null!;

        public MemberEntity? Member { get; set; }
        public TrainerEntity? Trainer { get; set; }
        public AdminEntity? Admin { get; set; }

        
        public ICollection<NotificationEntity> Notifications { get; set; } = new List<NotificationEntity>();
        public ICollection<FeedbackEntity> Feedbacks { get; set; } = new List<FeedbackEntity>();
        public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();
        public ICollection<SupportRequestEntity> CreatedSupportRequests { get; set; } = new List<SupportRequestEntity>();
        public ICollection<SupportReplyEntity> SentSupportReplies { get; set; } = new List<SupportReplyEntity>();
    }
}
