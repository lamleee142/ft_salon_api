namespace Core.Application.Dto.Commons
{
    public class BaseCompareCommonDto<T> : BaseDto
    {
        [DisplayName("Toán tử")]
        [Required]
        public Operations Operation { get; set; }

        [DisplayName("Giá trị so sánh")]
        [Required]
        public T Value { get; set; }
    }
}
