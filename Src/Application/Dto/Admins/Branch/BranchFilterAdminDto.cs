namespace Core.Application.Dto.Admins
{
    public class BranchFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Branch>
    {
        public BaseStringCustomFilterAdminDto? Code { get; set; }

        public BaseStringCustomFilterAdminDto? Name { get; set; }

        public BaseSelectCustomFilterAdminDto<BranchStates>? State { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.Branch>> ToQueryable(IQueryable<Domain.Entities.Branch> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Address!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Phone!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (State != null)
            {
                State.Keyword = State.Keyword?.Trim().ToLower();
                switch (State.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => State.Values!.Contains(x.State));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !State.Values!.Contains(x.State));
                        break;
                    case SelectOperators.IsNull:
                        result = Enumerable.Empty<Domain.Entities.Branch>().AsQueryable();
                        break;
                    case SelectOperators.IsNotNull:
                        break;
                    case SelectOperators.Contains:
                        result = result.WhereIf(State.Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.State.GetCodeValue().ToLower(), $"%{State.Keyword}%"));
                        break;
                    case SelectOperators.NotContains:
                        result = result.WhereIf(State.Keyword.IsNotNullOrEmpty(), x => !EF.Functions.Like(x.State.GetCodeValue().ToLower(), $"%{State.Keyword}%"));
                        break;
                }
            }

            if (Code != null)
            {
                switch (Code.Operator)
                {
                    case StringOperators.Is:
                        result = result.Where(x => x.Code == Code.Value);
                        break;
                    case StringOperators.IsNot:
                        result = result.Where(x => x.Code != Code.Value);
                        break;
                    case StringOperators.IsNull:
                        result = result.Where(x => x.Code == null);
                        break;
                    case StringOperators.IsNotNull:
                        result = result.Where(x => x.Code != null);
                        break;
                    case StringOperators.Contains:
                        result = result.Where(x => x.Code!.Contains(Code.Value!));
                        break;
                    case StringOperators.NotContains:
                        result = result.Where(x => !x.Code!.Contains(Code.Value!));
                        break;
                }
            }

            if (Name != null)
            {
                switch (Name.Operator)
                {
                    case StringOperators.Is:
                        result = result.Where(x => x.Name == Name.Value);
                        break;
                    case StringOperators.IsNot:
                        result = result.Where(x => x.Name != Name.Value);
                        break;
                    case StringOperators.IsNull:
                        result = result.Where(x => x.Name == null);
                        break;
                    case StringOperators.IsNotNull:
                        result = result.Where(x => x.Name != null);
                        break;
                    case StringOperators.Contains:
                        result = result.Where(x => x.Name!.Contains(Name.Value!));
                        break;
                    case StringOperators.NotContains:
                        result = result.Where(x => !x.Name!.Contains(Name.Value!));
                        break;
                }
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Branch>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Branch>(p, Sort.ColumnName));
                        break;
                }
            }

            return result;
        }
    }
}