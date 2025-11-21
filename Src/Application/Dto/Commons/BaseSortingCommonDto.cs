namespace Core.Application.Dto.Commons
{
    public class BaseSortingCommonDto : BaseDto
    {
        [DisplayName("Hướng sắp xếp")]
        [Required]
        public SortingDirections Direction { get; set; } = SortingDirections.Descending;

        [DisplayName("Tên cột")]
        [Required]
        public string ColumnName { get; set; }
    }
}
