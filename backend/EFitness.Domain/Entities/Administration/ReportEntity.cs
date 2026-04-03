using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class ReportEntity
    {
        [Key]
        public int ReportId { get; set; }

        public int AdminId { get; set; }
        public AdminEntity Admin { get; set; } = null!;

        public string ReportType { get; set; } = null!;    
        public DateTime GeneratedAt { get; set; }          
        public string Content { get; set; } = null!;       
    }
}
