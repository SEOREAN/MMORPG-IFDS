using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMORPG_IFDS.Models.Entities
{
    // DB의 'fraud_judgment_logs' 테이블과 1:1로 매핑되는 친구
    [Table("fraud_judgment_logs")]
    public class FraudJudgmentLog
    {
        [Key] // PK (고유 ID)
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string BuyerId { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string SellerId { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")] // 금액은 정밀하게
        public decimal TradePrice { get; set; }

        public bool IsFraud { get; set; } // 사기 여부

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}