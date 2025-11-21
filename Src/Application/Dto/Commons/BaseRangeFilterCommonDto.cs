namespace Core.Application.Dto.Commons
{
    public class BaseRangeFilterCommonDto<T> : BaseDto
    {
        [DisplayName("Giá trị bắt đầu")]
        [Required]
        public T From { get; set; }

        [DisplayName("Giá trị kết thúc")]
        [Required]
        public T To { get; set; }
    }
}
