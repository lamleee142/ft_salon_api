namespace Core.Application.Dto.Admins
{
    public class BaseSelectCustomFilterAdminDto<T> : BaseDto
    {
        [Required]
        [DisplayName("Toán tử")]
        public SelectOperators Operator { get; set; }

        [DisplayName("Danh sách giá trị")]
        public List<T>? Values { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }
    }

    public class BaseSelectCustomFilterAdminValidator<T> : BaseValidator<BaseSelectCustomFilterAdminDto<T>>
    {
        public BaseSelectCustomFilterAdminValidator()
            : base()
        {
            var validTypes = new[] { typeof(Enum), typeof(Guid), typeof(int) };
            if (!validTypes.Contains(typeof(T)))
            {
                throw new InvalidOperationException($"Kiểu {typeof(T).Name} không hợp lệ. Chỉ hỗ trợ Enum, Guid, int");
            }

            RuleFor(x => x.Operator)
                .IsInEnum()
                .WithMessage("Toán tử không hợp lệ");
            RuleFor(x => x.Values)
                .NotNull()
                .When(x => x.Operator == SelectOperators.Is || x.Operator != SelectOperators.IsNot)
                .WithMessage("Danh sách giá trị không được để trống");
            RuleFor(x => x.Keyword)
                .NotNull()
                .When(x => x.Operator != SelectOperators.Is && x.Operator != SelectOperators.IsNot)
                .WithMessage("Phải nhập từ khóa tìm kiếm");
        }
    }
}
