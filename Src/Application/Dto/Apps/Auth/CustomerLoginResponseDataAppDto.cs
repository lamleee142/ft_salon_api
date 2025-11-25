namespace Core.Application.Dto.Apps
{
    public class CustomerLoginResponseDataAppDto : BaseDto
    {
        [DisplayName("Access Token")]
        public string AccessToken { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid CustomerId { get; set; }
    }
}