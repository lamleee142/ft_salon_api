namespace PosFnB.Application.Dto.Admins.Product
{
    [MapFromEntity<Domain.Entities.Product, ProductDataAdminMapAction>]
    public class ProductDataAdminDto : ProductItemAdminDto
    {
        [DisplayName("Nhóm sản phẩm")]
        public ProductCategoryItemAdminDto ProductCategory { get; set; }
    }

    public class ProductDataAdminMapAction : IMappingAction<Domain.Entities.Product, ProductDataAdminDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public void Process(Domain.Entities.Product source, ProductDataAdminDto destination, ResolutionContext context)
        {
            if (source.SalePrice.HasValue)
            {
                destination.SalePrice = Math.Round(source.SalePrice.Value, 0, MidpointRounding.AwayFromZero);
            }

            if (source.SalePriceIgnoreTax.HasValue)
            {
                destination.SalePriceIgnoreTax = Math.Round(source.SalePriceIgnoreTax.Value, 0, MidpointRounding.AwayFromZero);
            }

            if (source.SalePriceIncludeTax.HasValue)
            {
                destination.SalePriceIncludeTax = Math.Round(source.SalePriceIncludeTax.Value, 0, MidpointRounding.AwayFromZero);
            }
        }
    }

    [MapFromEntity<Domain.Entities.Product, ProductItemAdminMapAction>]
    public class ProductItemAdminDto : BaseDataAdminDto
    {
        public string? Code { get; set; }

        public ProductTypes Type { get; set; }

        public ProductStates State { get; set; }

        //public string? Barcode { get; set; }

        public string Name { get; set; }

        public string Fullname { get; set; }

        public string? ImageUrl { get; set; }

        public string? DescriptionHtml { get; set; }

        //public decimal? CostPrice { get; set; }

        //public decimal? LastPurchasePrice { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? SalePriceIgnoreTax { get; set; }

        public decimal? SalePriceIncludeTax { get; set; }

        //public bool CanSaleOnPos { get; set; }

        //public double? StockQuantity { get; set; }

        //public double? StockLimitMin { get; set; }

        //public double? StockLimitMax { get; set; }

        //public double? Weight { get; set; }

        public string? UnitName { get; set; }

        public string? Note { get; set; }

        //public string? VatInvoiceName { get; set; }

        //public VatTypeDataAdminDto? VatType { get; set; }
    }

    public class ProductItemAdminMapAction : IMappingAction<Domain.Entities.Product, ProductItemAdminDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public void Process(Domain.Entities.Product source, ProductItemAdminDto destination, ResolutionContext context)
        {
            if (source.SalePrice.HasValue)
            {
                destination.SalePrice = Math.Round(source.SalePrice.Value, 0, MidpointRounding.AwayFromZero);
            }

            if (source.SalePriceIgnoreTax.HasValue)
            {
                destination.SalePriceIgnoreTax = Math.Round(source.SalePriceIgnoreTax.Value, 0, MidpointRounding.AwayFromZero);
            }

            if (source.SalePriceIncludeTax.HasValue)
            {
                destination.SalePriceIncludeTax = Math.Round(source.SalePriceIncludeTax.Value, 0, MidpointRounding.AwayFromZero);
            }
        }
    }

    public class UnitDataAdminDto : BaseDto
    {
        [DisplayName("Tên đơn vị")]
        public string? UnitName { get; set; }

        [DisplayName("Id sản phẩm gắn với đơn vị")]
        public Guid ProductId { get; set; }
    }
}
