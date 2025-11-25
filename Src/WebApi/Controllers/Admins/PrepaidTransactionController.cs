namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Giao dịch nạp tiền")]
    public class PrepaidTransactionController : AdminController
    {
        public IPrepaidTransactionService PrepaidTransactionService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<PrepaidTransactionDataAdminDto>> GetPage([FromBody] BaseFilterAdminDto<PrepaidTransaction> filter)
        {
            var result = await PrepaidTransactionService.GetPage<PrepaidTransactionDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] PrepaidTransactionCreateDataAdminDto input)
        {
            var result = await PrepaidTransactionService.Create(input);
            return DataResult(result.Id);
        }
    }
}



