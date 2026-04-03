using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using EFitness.Domain.Common;
using EFitness.Domain.Entities;

namespace EFitness.Domain.Entities.Core
{
    public class UserDeviceTokenEntity   
    {
        [Key]
        public int UserDeviceTokenId { get; set; } 
        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;
        public string Token { get; set; } = null!;
        public bool IsActive { get; set; } = true; 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 

        
    }
}

