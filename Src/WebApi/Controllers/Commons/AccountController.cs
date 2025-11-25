using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.WebApi.Controllers.Commons
{
    [SwaggerTag("Tài khoản")]
    public class AccountController : CommonController
    {
        public IAccountService AccountService { get; set; }

        [HttpPost("Login")]
        [SwaggerOperation("Đăng nhập")]
        [AllowAnonymous]
        public async Task<DataResult<AccountLoginResponseDataAdminDto>> Login([FromBody] AccountLoginDataAdminDto input)
        {
            var result = await AccountService.Login(input);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] AccountCreateDataAdminDto input)
        {
            var result = await AccountService.Create(input);
            return DataResult(result.Id);
        }
    }
}
