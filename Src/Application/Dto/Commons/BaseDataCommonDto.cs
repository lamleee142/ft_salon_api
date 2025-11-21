namespace Core.Application.Dto.Commons
{
    public abstract class BaseDataCommonDto : BaseDto
    {
        [DisplayName("Id định danh")]
        public Guid Id { get; set; }
    }
}
