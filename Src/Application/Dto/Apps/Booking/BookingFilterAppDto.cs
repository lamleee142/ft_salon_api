namespace Core.Application.Dto.Apps
{
    public class BookingFilterAppDto : BaseFilterAppDto<Domain.Entities.Booking>
    {
        [DisplayName("Trạng thái")]
        public BookingStates? State { get; set; }

        [DisplayName("Từ ngày")]
        public DateTime? FromDate { get; set; }

        [DisplayName("Đến ngày")]
        public DateTime? ToDate { get; set; }

        public override async Task<IQueryable<Domain.Entities.Booking>> ToQueryable(IQueryable<Domain.Entities.Booking> query, IServiceProvider serviceProvider)
        {
            var result = await base.ToQueryable(query, serviceProvider);

            if (State.HasValue)
            {
                result = result.Where(x => x.State == State.Value);
            }

            if (FromDate.HasValue)
            {
                result = result.Where(x => x.BookingDateTime >= FromDate.Value);
            }

            if (ToDate.HasValue)
            {
                result = result.Where(x => x.BookingDateTime <= ToDate.Value);
            }

            result = result.OrderByDescending(x => x.BookingDateTime);

            return result;
        }
    }
}