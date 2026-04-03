using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class MealEntity
    {
        [Key]
        public int MealId { get; set; }

        public int MealPlanId { get; set; }
        public MealPlanEntity MealPlan { get; set; } = null!;

        public string Name { get; set; } = null!;         
        public int Calories { get; set; }                 
        public int Protein { get; set; }                
    }
}
