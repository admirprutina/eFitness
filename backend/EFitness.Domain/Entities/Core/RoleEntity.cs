using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class RoleEntity
    {
        [Key]
        public int RoleId { get; set; }           
        public string Name { get; set; } = null!;
        
        public ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();

    }
}
