namespace Core.Application.Dto.Admins
{
    public class StaffFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Staff>
    {
        public BaseStringCustomFilterAdminDto? Code { get; set; }

        public BaseStringCustomFilterAdminDto? Name { get; set; }

        public BaseSelectCustomFilterAdminDto<StaffRoles>? Role { get; set; }

        public BaseSelectCustomFilterAdminDto<StaffStates>? State { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Branch { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.Staff>> ToQueryable(IQueryable<Domain.Entities.Staff> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Phone!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (Role != null && Role.Values != null && Role.Values.Any())
            {
                result = result.Where(x => Role.Values.Contains(x.Role));
            }

            if (State != null && State.Values != null && State.Values.Any())
            {
                result = result.Where(x => State.Values.Contains(x.State));
            }

            //if (Branch != null && Branch.Values != null && Branch.Values.Any())
            //{
            //    result = result.Where(x => Branch.Values.Contains(x.BranchId!.Value));
            //}

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Staff>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Staff>(p, Sort.ColumnName));
                        break;
                }
            }

            return result;
        }
    }
}