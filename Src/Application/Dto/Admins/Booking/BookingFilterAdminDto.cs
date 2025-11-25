namespace Core.Application.Dto.Admins
{
    public class BookingFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Booking>
    {
        public BaseSelectCustomFilterAdminDto<BookingStates>? State { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Branch { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Customer { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? Staff { get; set; }

        [DisplayName("Từ ngày")]
        public DateTime? FromDate { get; set; }

        [DisplayName("Đến ngày")]
        public DateTime? ToDate { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        public override async Task<IQueryable<Domain.Entities.Booking>> ToQueryable(IQueryable<Domain.Entities.Booking> query, IServiceProvider serviceProvider)
        {
            var result = await base.ToQueryable(query, serviceProvider);

            if (State != null && State.Values != null && State.Values.Any())
            {
                result = result.Where(x => State.Values.Contains(x.State));
            }

            if (Branch != null && Branch.Values != null && Branch.Values.Any())
            {
                result = result.Where(x => Branch.Values.Contains(x.BranchId));
            }

            if (Customer != null && Customer.Values != null && Customer.Values.Any())
            {
                result = result.Where(x => Customer.Values.Contains(x.CustomerId!.Value));
            }

            if (Staff != null && Staff.Values != null && Staff.Values.Any())
            {
                result = result.Where(x => Staff.Values.Contains(x.AssignedStaffId!.Value));
            }

            if (FromDate.HasValue)
            {
                result = result.Where(x => x.BookingDateTime >= FromDate.Value);
            }

            if (ToDate.HasValue)
            {
                result = result.Where(x => x.BookingDateTime <= ToDate.Value);
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Booking>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Booking>(p, Sort.ColumnName));
                        break;
                }
            }
            else
            {
                result = result.OrderByDescending(x => x.BookingDateTime);
            }

            return result;
        }
    }
}