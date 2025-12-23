using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Domain.Entities
{
    [Table("customer")]
    public class CustomerEntity : BaseEntity
    {
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("balance")]
        public decimal Balance { get; set; }
    }
}
