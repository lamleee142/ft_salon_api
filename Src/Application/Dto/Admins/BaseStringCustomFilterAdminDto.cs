namespace Core.Application.Dto.Admins
{
    public class BaseStringCustomFilterAdminDto : BaseDto
    {
        [DisplayName("Toán tử")]
        [Required]
        public StringOperators Operator { get; set; }

        [DisplayName("Giá trị")]
        public string? Value { get; set; }
    }

    public class BaseStringCustomFilterAdminValidator : BaseValidator<BaseStringCustomFilterAdminDto>
    {
        public BaseStringCustomFilterAdminValidator()
            : base()
        {
            RuleFor(x => x.Operator)
                .IsInEnum()
                .WithMessage("Toán tử không hợp lệ");
            RuleFor(x => x.Value)
                .NotEmpty()
                .When(x => x.Operator != StringOperators.IsNull && x.Operator != StringOperators.IsNotNull)
                .WithMessage("Giá trị không được để trống");
        }
    }
}
