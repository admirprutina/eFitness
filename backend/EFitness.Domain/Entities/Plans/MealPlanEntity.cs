using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class MealPlanEntity
    {
        [Key]
        public int MealPlanId { get; set; }

        public int MemberId { get; set; }                 
        public MemberEntity Member { get; set; } = null!;

        public string Name { get; set; } = null!;         
        public string Description { get; set; } = null!;  
        public int DurationDays { get; set; }             

        public ICollection<MealEntity> Meals { get; set; } = new List<MealEntity>();
    }
}
