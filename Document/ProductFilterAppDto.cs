namespace PosFnB.Application.Dto.Apps
{
    public class ProductFilterAppDto : BaseFilterAppDto<Domain.Entities.Product>
    {
        public string? Code { get; set; }

        public List<ProductTypes>? Type { get; set; }

        public List<Guid>? ProductCategoryId { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAppDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.Product>> ToQueryable(IQueryable<Domain.Entities.Product> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Code.IsNotNullOrEmpty(), x => x.Code == Code)
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%")
                                                        || EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (Type != null)
            {
                result = result.Where(x => Type.Contains(x.Type));
            }

            if (ProductCategoryId != null)
            {
                result = result.Where(x => ProductCategoryId.Contains(x.ProductCategoryId!.Value));
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Product>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Product>(p, Sort.ColumnName));
                        break;
                }
            }

            return result;
        }
    }
}
