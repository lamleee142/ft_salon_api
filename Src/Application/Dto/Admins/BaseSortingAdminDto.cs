namespace Core.Application.Dto.Admins
{
    public class BaseSortingAdminDto : BaseDto
    {
        [DisplayName("Hướng sắp xếp")]
        [Required]
        public SortingDirections Direction { get; set; } = SortingDirections.Descending;

        [DisplayName("Tên cột")]
        [Required]
        public string ColumnName { get; set; }
    }
}
