using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class AdminActivityEntity
    {
        [Key]
        public int ActivityId { get; set; }

        public int AdminId { get; set; }
        public AdminEntity Admin { get; set; } = null!;

        public string ActivityDescription { get; set; } = null!; 
        public DateTime ActivityDate { get; set; }               
    }
}
