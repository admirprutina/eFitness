using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class CartItemEntity
    {
        [Key]
        public int CartItemId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int ProductId { get; set; }
        public ShopProductEntity Product { get; set; } = null!;

        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
