namespace PosFnB.Application.Dto.Admins.Product
{
    [MapToEntity<Domain.Entities.Product>(true)]
    public class ProductUpdateDataAdminDto : BaseDto
    {
        [DisplayName("Nhóm sản phẩm")]
        public Guid? ProductCategoryId { get; set; }

        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã sản phẩm")]
        public string? Code { get; set; }

        [DisplayName("Trạng thái")]
        public ProductStates State { get; set; }

        [DisplayName("Loại sản phẩm")]
        public ProductTypes? Type { get; set; }

        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên sản phẩm")]
        public string? Name { get; set; }

        [DisplayName("Link ảnh tách nền (Chi tiết)")]
        public string? VectorImageUrl { get; set; }

        [DisplayName("Mô tả")]
        public string? DescriptionHtml { get; set; }

        [MinValue(0)]
        [DisplayName("Giá bán")]
        public decimal? SalePrice { get; set; }

        [MaxLength(100)]
        [DisplayName("Tên đơn vị")]
        public string? UnitName { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }

        [MaxLength(100)]
        [DisplayName("Tag")]
        public string? Tag { get; set; } = " ";
    }

    // public class ProductUpdateAdminValidator : BaseValidator<ProductUpdateDataAdminDto>
    // {
    //     public ProductUpdateAdminValidator()
    //         : base()
    //     {
    //         RuleFor(x => x.StockLimitMax).GreaterThanOrEqualTo(x => x.StockLimitMin).When(x => x.StockLimitMin.HasValue & x.StockLimitMax.HasValue).WithMessage("Mức tồn tối đa phải lớn hơn mức tồn tối thiểu");
    //     }
    // }
}
