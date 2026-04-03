using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities.Core
{
    public class RefreshTokenEntity
    {
        [Key]
        public int RefreshTokenId { get; set; }
        public string TokenHash { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
        public bool IsDeleted { get; set; }
        public string? Fingerprint { get; set; }

        
        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;
    }
}
