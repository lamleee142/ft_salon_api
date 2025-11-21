namespace Core.Application.Dto.Apps
{
    public class BaseSortingAppDto : BaseDto
    {
        [DisplayName("Hướng sắp xếp")]
        [Required]
        public SortingDirections Direction { get; set; } = SortingDirections.Descending;

        [DisplayName("Tên cột")]
        [Required]
        public string ColumnName { get; set; }
    }
}
