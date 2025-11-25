namespace Core.Application.Dto.Admins
{
    public class CustomerFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Customer>
    {
        public BaseStringCustomFilterAdminDto? Code { get; set; }

        public BaseStringCustomFilterAdminDto? Name { get; set; }

        public BaseStringCustomFilterAdminDto? Phone { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.Customer>> ToQueryable(IQueryable<Domain.Entities.Customer> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Phone!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Email!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (Code != null && Code.Operator == StringOperators.Contains)
            {
                result = result.Where(x => x.Code!.Contains(Code.Value!));
            }

            if (Name != null && Name.Operator == StringOperators.Contains)
            {
                result = result.Where(x => x.Name.Contains(Name.Value!));
            }

            if (Phone != null && Phone.Operator == StringOperators.Contains)
            {
                result = result.Where(x => x.Phone!.Contains(Phone.Value!));
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Customer>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Customer>(p, Sort.ColumnName));
                        break;
                }
            }
            else
            {
                result = result.OrderByDescending(x => x.CreateAt);
            }

            return result;
        }
    }
}