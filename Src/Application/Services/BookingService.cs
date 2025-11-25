using Core.Application.Dto.Admins;
using Core.Application.Dto.Apps;

namespace Core.Application.Services
{
    public interface IBookingService : IStrongService<Booking>
    {
        Task<IPaging<TResult>> GetPage<TResult>(BookingFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Booking> Create(BookingCreateDataAdminDto input);

        Task<Booking> Update(Guid id, BookingUpdateDataAdminDto input);

        Task<Booking> CheckIn(BookingCheckInDataAdminDto input);

        Task<Booking> Cancel(BookingCancelDataAdminDto input);

        Task<Booking> Complete(BookingCompleteDataAdminDto input);

        Task<Booking> AddService(BookingAddServiceDataAdminDto input);

        Task<Booking> ApplyDiscount(BookingApplyDiscountDataAdminDto input);

        Task<Booking> ApplyLoyaltyDiscount(Guid bookingId, Guid customerId);

        //APP
        Task<BookingDataAppDto> Create(Guid customerId, BookingCreateDataAppDto input);

        Task<IPaging<BookingDataAppDto>> GetPage(Guid customerId, BookingFilterAppDto filter);

        Task<BookingDetailDataAppDto> GetDetail(Guid customerId, Guid bookingId);

        Task Cancel(Guid customerId, Guid bookingId);
    }

    public partial class BookingService : StrongService<Booking>, IBookingService
    {
        private const SettingCodes SettingCode = SettingCodes.BOOKING_CODE;

        private const string ShortenName = "DL";

        public BookingService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public IBranchService BranchService { get; set; }

        public ICustomerService CustomerService { get; set; }

        public IStaffService StaffService { get; set; }

        public IServiceCatalogService ServiceCatalogService { get; set; }

        public ILoyaltyTierService LoyaltyTierService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(BookingFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(Booking.BookingDateTime),
                };
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Booking> Create(BookingCreateDataAdminDto input)
        {
            //if (input.Code.IsNotNullOrEmpty())
            //{
            //    input.Code = input.Code!.ToUpper();
            //}

            var branch = await BranchService.GetFirstById(input.BranchId);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {input.BranchId} không tồn tại");

            if (input.CustomerId.HasValue)
            {
                var customer = await CustomerService.GetFirstById(input.CustomerId.Value);
                if (customer == null)
                    throw new InputDataException($"Khách hàng với Id {input.CustomerId.Value} không tồn tại");
            }

            if (input.AssignedStaffId.HasValue)
            {
                var staff = await StaffService.GetFirstById(input.AssignedStaffId.Value);
                if (staff == null)
                    throw new InputDataException($"Nhân viên với Id {input.AssignedStaffId.Value} không tồn tại");
            }

            if (input.BookingServiceItems == null || !input.BookingServiceItems.Any())
                throw new InputDataException("Danh sách dịch vụ là bắt buộc");

            var booking = await CreateWithMapper<Booking>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);
                e.State = BookingStates.Confirmed;
                e.TotalAmount = 0;
                e.DiscountAmount = 0;
                e.FinalAmount = 0;
            });

            decimal totalAmount = 0;
            foreach (var item in input.BookingServiceItems)
            {
                var service = await ServiceCatalogService.GetFirstById(item.ServiceCatalogId);
                if (service == null)
                    throw new InputDataException($"Dịch vụ với Id {item.ServiceCatalogId} không tồn tại");

                var unitPrice = item.UnitPrice > 0 ? item.UnitPrice : service.Price;
                var amount = unitPrice * item.Quantity;
                totalAmount += amount;

                var bookingServiceItem = new BookingServiceItem
                {
                    BookingId = booking.Id,
                    ServiceCatalogId = item.ServiceCatalogId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    Amount = amount,
                    Note = item.Note,
                };

                await Db.BookingServiceItem.AddAsync(bookingServiceItem);
            }

            booking.TotalAmount = totalAmount;
            booking.FinalAmount = totalAmount;

            await Db.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking> Update(Guid id, BookingUpdateDataAdminDto input)
        {
            var booking = await GetFirstById(id);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {id} không tồn tại");

            if (booking.State == BookingStates.Completed || booking.State == BookingStates.Cancelled)
                throw new InputDataException("Không thể cập nhật đặt lịch đã hoàn thành hoặc đã hủy");

            if (input.BranchId.HasValue)
            {
                var branch = await BranchService.GetFirstById(input.BranchId.Value);
                if (branch == null)
                    throw new InputDataException($"Chi nhánh với Id {input.BranchId.Value} không tồn tại");
            }

            if (input.CustomerId.HasValue)
            {
                var customer = await CustomerService.GetFirstById(input.CustomerId.Value);
                if (customer == null)
                    throw new InputDataException($"Khách hàng với Id {input.CustomerId.Value} không tồn tại");
            }

            if (input.AssignedStaffId.HasValue)
            {
                var staff = await StaffService.GetFirstById(input.AssignedStaffId.Value);
                if (staff == null)
                    throw new InputDataException($"Nhân viên với Id {input.AssignedStaffId.Value} không tồn tại");
            }

            await UpdateWithMapper(booking, input);
            return booking;
        }

        public async Task<Booking> CheckIn(BookingCheckInDataAdminDto input)
        {
            var booking = await GetFirstById(input.BookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {input.BookingId} không tồn tại");

            if (booking.State != BookingStates.Confirmed)
                throw new InputDataException("Chỉ có thể check-in đặt lịch ở trạng thái Đã xác nhận");

            booking.State = BookingStates.CheckedIn;
            booking.CheckInTime = DateTime.UtcNow;
            booking.StartTime = DateTime.UtcNow;

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

        public async Task<Booking> Cancel(BookingCancelDataAdminDto input)
        {
            var booking = await GetFirstById(input.BookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {input.BookingId} không tồn tại");

            if (booking.State == BookingStates.Completed || booking.State == BookingStates.Cancelled)
                throw new InputDataException("Không thể hủy đặt lịch đã hoàn thành hoặc đã hủy");

            booking.State = BookingStates.Cancelled;
            if (input.Reason.IsNotNullOrEmpty())
            {
                booking.Note = (booking.Note ?? string.Empty) + $"\nLý do hủy: {input.Reason}";
            }

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

        public async Task<Booking> Complete(BookingCompleteDataAdminDto input)
        {
            var booking = await GetFirstById(input.BookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {input.BookingId} không tồn tại");

            if (booking.State != BookingStates.CheckedIn && booking.State != BookingStates.InProgress)
                throw new InputDataException("Chỉ có thể hoàn thành đặt lịch đã check-in hoặc đang thực hiện");

            booking.State = BookingStates.WaitingForPayment;
            booking.EndTime = DateTime.UtcNow;

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

        public async Task<Booking> AddService(BookingAddServiceDataAdminDto input)
        {
            var booking = await GetFirstById(input.BookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {input.BookingId} không tồn tại");

            if (booking.State == BookingStates.Completed || booking.State == BookingStates.Cancelled)
                throw new InputDataException("Không thể thêm dịch vụ vào đặt lịch đã hoàn thành hoặc đã hủy");

            var service = await ServiceCatalogService.GetFirstById(input.ServiceCatalogId);
            if (service == null)
                throw new InputDataException($"Dịch vụ với Id {input.ServiceCatalogId} không tồn tại");

            var unitPrice = service.Price;
            var amount = unitPrice * input.Quantity;

            var bookingServiceItem = new BookingServiceItem
            {
                BookingId = booking.Id,
                ServiceCatalogId = input.ServiceCatalogId,
                Quantity = input.Quantity,
                UnitPrice = unitPrice,
                Amount = amount,
                Note = input.Note,
            };

            await Db.BookingServiceItem.AddAsync(bookingServiceItem);

            booking.TotalAmount += amount;
            booking.FinalAmount = booking.TotalAmount - booking.DiscountAmount;

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

        public async Task<Booking> ApplyDiscount(BookingApplyDiscountDataAdminDto input)
        {
            var booking = await GetFirstById(input.BookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {input.BookingId} không tồn tại");

            if (input.DiscountAmount > booking.TotalAmount)
                throw new InputDataException("Số tiền giảm giá không được lớn hơn tổng tiền");

            booking.DiscountAmount = input.DiscountAmount;
            booking.FinalAmount = booking.TotalAmount - booking.DiscountAmount;

            if (input.Reason.IsNotNullOrEmpty())
            {
                booking.Note = (booking.Note ?? string.Empty) + $"\nLý do giảm giá: {input.Reason}";
            }

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

        public async Task<Booking> ApplyLoyaltyDiscount(Guid bookingId, Guid customerId)
        {
            var booking = await GetFirstById(bookingId);
            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {bookingId} không tồn tại");

            var customer = await CustomerService.GetFirstById(customerId);
            if (customer == null)
                throw new InputDataException($"Khách hàng với Id {customerId} không tồn tại");

            if (customer.CurrentLoyaltyTierId == null)
                return booking;

            var loyaltyTier = await LoyaltyTierService.GetFirstById(customer.CurrentLoyaltyTierId.Value);
            if (loyaltyTier == null)
                return booking;

            var discountAmount = booking.TotalAmount * loyaltyTier.DiscountRate / 100;
            booking.DiscountAmount = discountAmount;
            booking.FinalAmount = booking.TotalAmount - discountAmount;

            await Db.SaveChangesAsync();
            return await Update(booking);
        }

    public async Task<BookingDataAppDto> Create(Guid customerId, BookingCreateDataAppDto input)
        {
            var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == customerId);
            if (customer == null)
                throw new InputDataException($"Khách hàng với Id {customerId} không tồn tại");

            var branch = await BranchService.GetFirstById(input.BranchId);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {input.BranchId} không tồn tại");

            if (input.StaffId.HasValue)
            {
                var staff = await StaffService.GetFirstById(input.StaffId.Value);
                if (staff == null)
                    throw new InputDataException($"Nhân viên với Id {input.StaffId.Value} không tồn tại");

                var staffBranch = await Db.StaffBranch
                    .Where(x => x.StaffId == input.StaffId.Value && x.BranchId == input.BranchId)
                    .FirstOrDefaultAsync();

                if (staffBranch == null)
                    throw new InputDataException($"Nhân viên không làm việc tại chi nhánh này");
            }

            var bookingDateTime = input.BookingDate.ToDateTime(input.BookingTime);

            if (bookingDateTime < DateTime.UtcNow)
                throw new InputDataException("Không thể đặt lịch trong quá khứ");

            if (input.ServiceCatalogIds == null || !input.ServiceCatalogIds.Any())
                throw new InputDataException("Danh sách dịch vụ là bắt buộc");

            var totalDuration = 0;
            decimal totalAmount = 0;
            var bookingServiceItems = new List<BookingServiceItem>();

            foreach (var serviceId in input.ServiceCatalogIds)
            {
                var service = await ServiceCatalogService.GetFirstById(serviceId);
                if (service == null)
                    throw new InputDataException($"Dịch vụ với Id {serviceId} không tồn tại");

                if (service.BranchId.HasValue && service.BranchId != input.BranchId)
                    throw new InputDataException($"Dịch vụ {service.Name} không có tại chi nhánh này");

                if (service.DurationMinutes.HasValue)
                    totalDuration += service.DurationMinutes.Value;

                totalAmount += service.Price;

                bookingServiceItems.Add(new BookingServiceItem
                {
                    ServiceCatalogId = serviceId,
                    Quantity = 1,
                    UnitPrice = service.Price,
                    Amount = service.Price,
                });
            }

            if (input.StaffId.HasValue)
            {
                var endTime = bookingDateTime.AddMinutes(totalDuration);

                var conflictingBookings = await Db.Booking
                    .Where(x => x.AssignedStaffId == input.StaffId.Value
                        && x.BranchId == input.BranchId
                        && x.State != BookingStates.Cancelled
                        && x.State != BookingStates.Completed
                        && x.State != BookingStates.NoShow
                        && ((x.BookingDateTime <= bookingDateTime && (x.EndTime.HasValue && x.EndTime > bookingDateTime))
                            || (x.BookingDateTime < endTime && x.BookingDateTime >= bookingDateTime)))
                    .ToListAsync();

                if (conflictingBookings.Any())
                {
                    throw new InputDataException("Nhân viên đã có lịch trong khoảng thời gian này");
                }
            }

            var booking = new Booking
            {
                CustomerId = customerId,
                BranchId = input.BranchId,
                AssignedStaffId = input.StaffId,
                BookingDateTime = bookingDateTime,
                State = BookingStates.Confirmed,
                IsWalkIn = false,
                TotalAmount = totalAmount,
                DiscountAmount = 0,
                FinalAmount = totalAmount,
                Note = input.Note,
            };

            booking.Code = await SettingService.GenerateCode(SettingCodes.BOOKING_CODE, "DL", null);

            await Db.Booking.AddAsync(booking);
            await Db.SaveChangesAsync();

            foreach (var item in bookingServiceItems)
            {
                item.BookingId = booking.Id;
                await Db.BookingServiceItem.AddAsync(item);
            }

            await Db.SaveChangesAsync();

            if (customer.CurrentLoyaltyTierId.HasValue)
            {
                await ApplyLoyaltyDiscount(booking.Id, customerId);
            }

            return await GetDetail(customerId, booking.Id);
        }

        public async Task<IPaging<BookingDataAppDto>> GetPage(Guid customerId, BookingFilterAppDto filter)
        {
            var query = Db.Booking
                .Include(x => x.Branch)
                .Include(x => x.AssignedStaff)
                .Where(x => x.CustomerId == customerId);

            var result = await filter.ToQueryable(query, null);
            var total = await result.CountAsync();

            var items = await result
                .Skip((filter.Page - 1) * filter.Size)
                .Take(filter.Size)
                .ToListAsync();

            var data = Mapper.MapData<List<BookingDataAppDto>>(items);

            return new Paging<BookingDataAppDto>(filter.Page, filter.Size)
            {
                Items = data,
                Total = total,
            };
        }

        public async Task<BookingDetailDataAppDto> GetDetail(Guid customerId, Guid bookingId)
        {
            var booking = await Db.Booking
                .Include(x => x.Branch)
                .Include(x => x.AssignedStaff)
                .Include(x => x.BookingServiceItems)
                    .ThenInclude(x => x.ServiceCatalog)
                .Include(x => x.Payment)
                .Where(x => x.Id == bookingId && x.CustomerId == customerId)
                .FirstOrDefaultAsync();

            if (booking == null)
                throw new NotFoundException($"Đặt lịch với Id {bookingId} không tồn tại");

            return Mapper.MapData<BookingDetailDataAppDto>(booking);
        }

        public async Task Cancel(Guid customerId, Guid bookingId)
        {
            var booking = await Db.Booking
                .Where(x => x.Id == bookingId && x.CustomerId == customerId)
                .FirstOrDefaultAsync();

            if (booking == null)
                throw new NotFoundException($"Đặt lịch với Id {bookingId} không tồn tại");

            if (booking.State == BookingStates.Completed || booking.State == BookingStates.Cancelled)
                throw new InputDataException("Không thể hủy đặt lịch đã hoàn thành hoặc đã hủy");

            var timeUntilBooking = booking.BookingDateTime - DateTime.UtcNow;
            if (timeUntilBooking.TotalHours < 4)
                throw new InputDataException("Chỉ có thể hủy đặt lịch trước 4 giờ");

            booking.State = BookingStates.Cancelled;
            booking.Note = (booking.Note ?? string.Empty) + $"\nHủy bởi khách hàng lúc {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";

            Db.Booking.Update(booking);
            await Db.SaveChangesAsync();

            // TODO: Send notification to admin
        }
    }
}