namespace Core.Domain.Types.Identity.Admin
{
    public class BaseDataAdmin : BaseDto
    {
        [DisplayName("Id định danh")]
        public Guid Id { get; set; }

        //[DisplayName("Thời gian tạo")]
        //public DateTime? CreateAt { get; set; }

        //[DisplayName("Thời gian cập nhật cuối")]
        //public DateTime? UpdateAt { get; set; }

        //[DisplayName("Thời gian xóa")]
        //public DateTime? DeleteAt { get; set; }
    }
}
