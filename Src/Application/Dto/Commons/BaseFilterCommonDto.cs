namespace Core.Application.Dto.Commons
{
    public abstract class BaseFilterCommonDto<TEntity> : BaseEntityQueryDto<TEntity>,
        IPagingInput
        where TEntity : IStrongEntity
    {
        [DisplayName("số trang")]
        public virtual int Page { get; set; } = 1;

        [DisplayName("kích thước trang")]
        public virtual int Size { get; set; } = 10;

        public override Task<IQueryable<TEntity>> ToQueryable(IQueryable<TEntity> query, IServiceProvider serviceProvider)
        {
            var result = query.Where(x => x.DeleteAt == null);

            return Task.FromResult(result);
        }
    }
}
