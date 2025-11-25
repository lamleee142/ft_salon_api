namespace Core.Application.Dto.Admins
{
    public class ShiftFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Shift>
    {
        public BaseSelectCustomFilterAdminDto<Guid>? Branch { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Staff { get; set; }

        public BaseSelectCustomFilterAdminDto<ShiftStates>? State { get; set; }

        [DisplayName("Từ ngày")]
        public DateTime? FromDate { get; set; }

        [DisplayName("Đến ngày")]
        public DateTime? ToDate { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        public override async Task<IQueryable<Domain.Entities.Shift>> ToQueryable(IQueryable<Domain.Entities.Shift> query, IServiceProvider serviceProvider)
        {
            var result = await base.ToQueryable(query, serviceProvider);

            if (Branch != null && Branch.Values != null && Branch.Values.Any())
            {
                result = result.Where(x => Branch.Values.Contains(x.BranchId));
            }

            if (Staff != null && Staff.Values != null && Staff.Values.Any())
            {
                result = result.Where(x => Staff.Values.Contains(x.StaffId));
            }

            if (State != null && State.Values != null && State.Values.Any())
            {
                result = result.Where(x => State.Values.Contains(x.State));
            }

            if (FromDate.HasValue)
            {
                var fromDate = DateOnly.FromDateTime(FromDate.Value);
                result = result.Where(x => x.WorkDate >= fromDate);
            }

            if (ToDate.HasValue)
            {
                var toDate = DateOnly.FromDateTime(ToDate.Value);
                result = result.Where(x => x.WorkDate <= toDate);
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Shift>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Shift>(p, Sort.ColumnName));
                        break;
                }
            }
            else
            {
                result = result.OrderBy(x => x.WorkDate).ThenBy(x => x.StartTime);
            }

            return result;
        }
    }
}