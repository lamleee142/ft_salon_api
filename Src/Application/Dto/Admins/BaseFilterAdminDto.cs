namespace Core.Application.Dto.Admins
{
    public abstract class BaseFilterAdminDto<TEntity> : BaseEntityQueryDto<TEntity>,
        IPagingInput
        where TEntity : IStrongEntity
    {
        [DisplayName("Lọc theo tình trạng hoạt động")]
        public StatusFilters Status { get; set; } = StatusFilters.All;

        [DisplayName("số trang")]
        public virtual int Page { get; set; } = 1;

        [DisplayName("kích thước trang")]
        public virtual int Size { get; set; } = 10;

        public override Task<IQueryable<TEntity>> ToQueryable(IQueryable<TEntity> query, IServiceProvider serviceProvider)
        {
            var result = query
                .WhereIf(Status == StatusFilters.ActiveOnly, x => x.DeleteAt == null)
                .WhereIf(Status == StatusFilters.InactiveOnly, x => x.DeleteAt != null);

            return Task.FromResult(result);
        }
    }
}
