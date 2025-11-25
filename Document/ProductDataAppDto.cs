namespace PosFnB.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.Product, ProductDataAppMapAction>]
    public class ProductDataAppDto : ProductItemAppDto
    {
        public ProductCategoryDataAppDto? ProductCategory { get; set; }

        public double QuantityInCart { get; set; }
    }

    public class ProductDataAppMapAction : IMappingAction<Domain.Entities.Product, ProductDataAppDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public void Process(Domain.Entities.Product source, ProductDataAppDto destination, ResolutionContext context)
        {
        }
    }

    [MapFromEntity<Domain.Entities.Product>]
    public class ProductItemAppDto : BaseDataAppDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Loại")]
        public ProductTypes Type { get; set; }

        [DisplayName("Trạng thái")]
        public ProductStates State { get; set; }

        [DisplayName("Tên gọi")]
        public string Name { get; set; }

        [DisplayName("Mô tả")]
        public string DescriptionHtml { get; set; }

        [DisplayName("Link hình ảnh")]
        public string? ImageUrl { get; set; }

        [DisplayName("Đơn vị tính")]
        public string? UnitName { get; set; }

        [DisplayName("Giá bán")]
        public decimal? SalePrice { get; set; }
    }
}
