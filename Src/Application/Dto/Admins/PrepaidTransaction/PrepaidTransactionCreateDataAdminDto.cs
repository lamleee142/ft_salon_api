using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.PrepaidTransaction>(
        nameof(Domain.Entities.PrepaidTransaction.Code),
        nameof(Domain.Entities.PrepaidTransaction.BalanceBefore),
        nameof(Domain.Entities.PrepaidTransaction.BalanceAfter))]
    public class PrepaidTransactionCreateDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id khách hàng")]
        public Guid CustomerId { get; set; }

        [Required]
        [DisplayName("Loại giao dịch")]
        public PrepaidTransactionTypes Type { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}