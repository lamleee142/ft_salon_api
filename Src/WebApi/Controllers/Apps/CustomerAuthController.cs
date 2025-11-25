using Core.Application.Dto.Apps;

namespace Core.WebApi.Controllers.Apps
{
    [SwaggerTag("Xác thực khách hàng")]
    [Route("App/Auth")]
    public class CustomerAuthController : BaseController
    {
        public ICustomerService CustomerAuthService { get; set; }

        [HttpPost("SendOtp")]
        [SwaggerOperation("Gửi mã OTP")]
        [AllowAnonymous]
        public async Task<SuccessResult> SendOtp([FromBody] CustomerSendOtpDataAppDto input)
        {
            await CustomerAuthService.SendOtp(input);
            return SuccessResult();
        }

        [HttpPost("Register")]
        [SwaggerOperation("Đăng ký tài khoản")]
        [AllowAnonymous]
        [Transactional]
        public async Task<DataResult<CustomerLoginResponseDataAppDto>> Register([FromBody] CustomerRegisterDataAppDto input)
        {
            var result = await CustomerAuthService.Register(input);
            return DataResult(result);
        }

        [HttpPost("VerifyOtpAndRegister")]
        [SwaggerOperation("Xác thực OTP và đăng ký")]
        [AllowAnonymous]
        [Transactional]
        public async Task<DataResult<CustomerLoginResponseDataAppDto>> VerifyOtpAndRegister([FromBody] CustomerVerifyOtpAndRegisterDataAppDto input)
        {
            var result = await CustomerAuthService.VerifyOtpAndRegister(
                new CustomerVerifyOtpDataAppDto { Phone = input.Phone, OtpCode = input.OtpCode },
                new CustomerRegisterDataAppDto
                {
                    Phone = input.Phone,
                    Name = input.Name,
                    Password = input.Password,
                    ConfirmPassword = input.ConfirmPassword,
                    Gender = input.Gender,
                    Email = input.Email,
                });
            return DataResult(result);
        }

        [HttpPost("Login")]
        [SwaggerOperation("Đăng nhập")]
        [AllowAnonymous]
        public async Task<DataResult<CustomerLoginResponseDataAppDto>> Login([FromBody] CustomerLoginDataAppDto input)
        {
            var result = await CustomerAuthService.Login(input);
            return DataResult(result);
        }

        [HttpPost("SendOtpForResetPassword")]
        [SwaggerOperation("Gửi OTP để reset mật khẩu")]
        [AllowAnonymous]
        public async Task<SuccessResult> SendOtpForResetPassword([FromBody] CustomerSendOtpDataAppDto input)
        {
            await CustomerAuthService.SendOtpForResetPassword(input);
            return SuccessResult();
        }

        [HttpPost("ResetPassword")]
        [SwaggerOperation("Đặt lại mật khẩu")]
        [AllowAnonymous]
        [Transactional]
        public async Task<SuccessResult> ResetPassword([FromBody] CustomerResetPasswordDataAppDto input)
        {
            await CustomerAuthService.ResetPassword(input);
            return SuccessResult();
        }
    }
}