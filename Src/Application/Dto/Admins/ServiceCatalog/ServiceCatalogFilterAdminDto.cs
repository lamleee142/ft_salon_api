namespace Core.Application.Dto.Admins
{
    public class ServiceCatalogFilterAdminDto : BaseFilterAdminDto<Domain.Entities.ServiceCatalog>
    {
        public BaseStringCustomFilterAdminDto? Code { get; set; }

        public BaseStringCustomFilterAdminDto? Name { get; set; }

        public BaseSelectCustomFilterAdminDto<ServiceCatalogStates>? State { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Branch { get; set; }

        public BaseNumberCustomFilterAdminDto<decimal>? Price { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.ServiceCatalog>> ToQueryable(IQueryable<Domain.Entities.ServiceCatalog> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Description!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (State != null)
            {
                switch (State.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => State.Values!.Contains(x.State));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !State.Values!.Contains(x.State));
                        break;
                }
            }

            if (Branch != null && Branch.Values != null && Branch.Values.Any())
            {
                switch (Branch.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => Branch.Values.Contains(x.BranchId!.Value));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !Branch.Values.Contains(x.BranchId!.Value));
                        break;
                }
            }

            if (Code != null)
            {
                switch (Code.Operator)
                {
                    case StringOperators.Contains:
                        result = result.Where(x => x.Code!.Contains(Code.Value!));
                        break;
                    case StringOperators.Is:
                        result = result.Where(x => x.Code == Code.Value);
                        break;
                }
            }

            if (Name != null)
            {
                switch (Name.Operator)
                {
                    case StringOperators.Contains:
                        result = result.Where(x => x.Name.Contains(Name.Value!));
                        break;
                }
            }

            if (Price != null)
            {
                switch (Price.Operator)
                {
                    case NumberOperators.Equal:
                        result = result.Where(x => x.Price == Price.Value);
                        break;
                    case NumberOperators.GreaterThanOrEqual:
                        result = result.Where(x => x.Price >= Price.Value);
                        break;
                    case NumberOperators.LessThanOrEqual:
                        result = result.Where(x => x.Price <= Price.Value);
                        break;
                }
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.ServiceCatalog>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.ServiceCatalog>(p, Sort.ColumnName));
                        break;
                }
            }

            return result;
        }
    }
}