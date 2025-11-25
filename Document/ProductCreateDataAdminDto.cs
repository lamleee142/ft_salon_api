namespace PosFnB.Application.Dto.Admins.Product
{
    [MapToEntity<Domain.Entities.Product>(
        nameof(Domain.Entities.Product.SearchVector),
        nameof(Domain.Entities.Product.CostPrice),
        nameof(Domain.Entities.Product.Fullname),
        nameof(Domain.Entities.Product.ImageUrl),
        nameof(Domain.Entities.Product.Barcode),
        nameof(Domain.Entities.Product.CanSaleOnPos),
        nameof(Domain.Entities.Product.StockQuantity),
        nameof(Domain.Entities.Product.StockLimitMax),
        nameof(Domain.Entities.Product.StockLimitMin),
        nameof(Domain.Entities.Product.Weight),
        nameof(Domain.Entities.Product.SalePriceIgnoreTax),
        nameof(Domain.Entities.Product.SalePriceIncludeTax),
        nameof(Domain.Entities.Product.VatTypeId),
        nameof(Domain.Entities.Product.UnitConversionValue),
        nameof(Domain.Entities.Product.MasterUnitId),
        nameof(Domain.Entities.Product.BrandId),
        nameof(Domain.Entities.Product.VatInvoiceName),
        nameof(Domain.Entities.Product.LastPurchasePrice),
        nameof(Domain.Entities.Product.ProductSaleApplyId),
        nameof(Domain.Entities.Product.VatTypeId),
        nameof(Domain.Entities.Product.NameNoAccent),
        nameof(Domain.Entities.Product.AverageRatingPoint),
        nameof(Domain.Entities.Product.RatingCount))]
    public class ProductCreateDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Nhóm sản phẩm")]
        public Guid ProductCategoryId { get; set; }

        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã sản phẩm")]
        public string? Code { get; set; }

        [DisplayName("Trạng thái")]
        public ProductStates State { get; set; } = ProductStates.Active;

        [Required]
        [DisplayName("Loại sản phẩm")]
        public ProductTypes Type { get; set; }

        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên sản phẩm")]
        public string Name { get; set; }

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
        public string Tag { get; set; } = " ";
    }
}
