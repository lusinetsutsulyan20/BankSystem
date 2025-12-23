using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Domain.Entities
{
    [Table("history")]
    public class HistoryEntity : BaseEntity
    {

        [Column("sender_id")]
        public int SenderId { get; set; }

        [Column("receiver_id")]
        public int? ReceiverId { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("type")]
        public string Type { get; set; } = string.Empty;
    }
}
