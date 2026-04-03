using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class AdminEntity
    {
        [Key]
        public int AdminId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public string Position { get; set; } = null!;
        public string Department { get; set; } = null!;

        public ICollection<ReportEntity> Reports { get; set; } = new List<ReportEntity>();
        public ICollection<AdminActivityEntity> Activities { get; set; } = new List<AdminActivityEntity>();
        public ICollection<ShopProductEntity> Products { get; set; } = new List<ShopProductEntity>();
    }
}