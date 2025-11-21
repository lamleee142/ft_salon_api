namespace Core.Application.Dto.Admins
{
    public class BaseRangeFilterAdminDto<T> : BaseDto
    {
        [DisplayName("Giá trị bắt đầu")]
        [Required]
        public T From { get; set; }

        [DisplayName("Giá trị kết thúc")]
        [Required]
        public T To { get; set; }
    }
}
