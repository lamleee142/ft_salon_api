namespace Core.Application.Services
{
    public interface IPaymentService : IStrongService<Payment>
    {
        Task<Payment> CompletePayment(PaymentCompleteDataAdminDto input);

        Task<Payment> CreatePaymentForBooking(Guid bookingId);
    }

    public partial class PaymentService : StrongService<Payment>, IPaymentService
    {
        private const SettingCodes SettingCode = SettingCodes.PAYMENT_CODE;

        private const string ShortenName = "TT";

        public PaymentService(IDbDataContext db)
            : base(db)
        {
        }

        public IdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public IBookingService BookingService { get; set; }

        public ICustomerService CustomerService { get; set; }

        public async Task<Payment> CreatePaymentForBooking(Guid bookingId)
        {
            var booking = await Db.Booking
                .Include(x => x.BookingServiceItems)
                .FirstOrDefaultAsync(x => x.Id == bookingId);

            if (booking == null)
                throw new InputDataException($"Đặt lịch với Id {bookingId} không tồn tại");

            var existingPayment = await Db.Payment
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);

            if (existingPayment != null)
                return existingPayment;

            var payment = new Payment
            {
                BookingId = bookingId,
                TotalAmount = booking.FinalAmount,
                PaidAmount = 0,
                RemainingAmount = booking.FinalAmount,
                PaymentMethod = PaymentMethodTypes.COD,
                State = PaymentStates.Unpaid,
            };

            payment.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);

            await Db.Payment.AddAsync(payment);
            await Db.SaveChangesAsync();

            return payment;
        }

        public async Task<Payment> CompletePayment(PaymentCompleteDataAdminDto input)
        {
            var payment = await GetFirstById(input.PaymentId);
            if (payment == null)
                throw new InputDataException($"Thanh toán với Id {input.PaymentId} không tồn tại");

            if (input.PaidAmount > payment.RemainingAmount)
                throw new InputDataException("Số tiền thanh toán không được lớn hơn số tiền còn lại");

            payment.PaidAmount += input.PaidAmount;
            payment.RemainingAmount = payment.TotalAmount - payment.PaidAmount;
            payment.PaymentMethod = input.PaymentMethod;
            payment.PaidAt = DateTime.UtcNow;

            if (payment.RemainingAmount <= 0)
            {
                payment.State = PaymentStates.Paid;

                var booking = await Db.Booking.FirstOrDefaultAsync(x => x.Id == payment.BookingId);
                if (booking != null)
                {
                    booking.State = BookingStates.Completed;

                    if (booking.CustomerId.HasValue)
                    {
                        var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == booking.CustomerId.Value);
                        if (customer != null)
                        {
                            customer.TotalSpent += payment.TotalAmount;
                            await CustomerService.UpdateLoyaltyTier(customer.Id);
                        }
                    }
                }
            }
            else
            {
                payment.State = PaymentStates.PartiallyPaid;
            }

            if (input.Note.IsNotNullOrEmpty())
            {
                payment.Note = (payment.Note ?? string.Empty) + $"\n{input.Note}";
            }

            await Db.SaveChangesAsync();
            return await Update(payment);
        }
    }
}



