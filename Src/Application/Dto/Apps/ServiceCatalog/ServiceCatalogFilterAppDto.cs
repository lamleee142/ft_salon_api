namespace Core.Application.Dto.Apps
{
    public class ServiceCatalogFilterAppDto : BaseFilterAppDto<Domain.Entities.ServiceCatalog>
    {
        [DisplayName("Id chi nhánh")]
        public Guid? BranchId { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.ServiceCatalog>> ToQueryable(IQueryable<Domain.Entities.ServiceCatalog> query, IServiceProvider serviceProvider)
        {
            var result = await base.ToQueryable(query, serviceProvider);

            if (BranchId.HasValue)
            {
                result = result.Where(x => x.BranchId == BranchId.Value || x.BranchId == null);
            }

            if (Keyword.IsNotNullOrEmpty())
            {
                result = result.Where(x => EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                          EF.Functions.Like(x.Description!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));
            }

            result = result.OrderBy(x => x.Name);

            return result;
        }
    }
}