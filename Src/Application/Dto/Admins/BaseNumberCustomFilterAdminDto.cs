namespace Core.Application.Dto.Admins
{
    public class BaseNumberCustomFilterAdminDto<T> : BaseDto
    {
        [Required]
        [DisplayName("Toán tử")]
        public NumberOperators Operator { get; set; }

        [DisplayName("Giá trị")]
        public T? Value { get; set; }

        [DisplayName("Danh sách giá trị")]
        public BaseRangeFilterAdminDto<T>? Values { get; set; }
    }

    public class BaseNumberCustomFilterAdminValidator<T> : BaseValidator<BaseNumberCustomFilterAdminDto<T>>
    {
        public BaseNumberCustomFilterAdminValidator()
            : base()
        {
            var validTypes = new[] { typeof(int), typeof(long), typeof(double), typeof(decimal), typeof(float) };
            if (!validTypes.Contains(typeof(T)))
            {
                throw new InvalidOperationException($"Kiểu {typeof(T).Name} không hợp lệ. Chỉ hỗ trợ int, long, double, decimal, float.");
            }

            RuleFor(x => x.Operator)
                .IsInEnum()
                .WithMessage("Toán tử không hợp lệ");
            RuleFor(x => x.Value)
                .NotNull()
                .When(x => x.Operator != NumberOperators.IsNull && x.Operator != NumberOperators.IsNotNull)
                .WithMessage("Giá trị không được để trống");
            RuleFor(x => x.Values)
                .NotEmpty()
                .When(x => x.Operator == NumberOperators.InRange || x.Operator == NumberOperators.NotInRange)
                .WithMessage("Danh sách giá trị không được để trống");
        }
    }
}
