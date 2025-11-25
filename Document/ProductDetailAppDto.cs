namespace PosFnB.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.Product, ProductDetailDataAppMapAction>]
    public class ProductDetailAppDto : ProductDataAppDto
    {
        [DisplayName("Link ảnh sản phẩm chi tiết tách nền")]
        public string? VectorImageUrl { get; set; }

        [DisplayName("Các thuộc tính sản phẩm")]
        public List<ProductAttributeValueItemAppDto>? ProductAttributeValues { get; set; }

        [DisplayName("Danh sách Topping sản phẩm")]
        public List<ProductToppingItemAppDto>? ProductToppings { get; set; }

        [DisplayName("Thông tin các sản phẩm trong Combo")]
        public ProductComboItemDataAppDto? ProductCombo { get; set; }

        [DisplayName("Id thuộc tính sản phẩm")]
        public Guid? DefaultAttributeValueId { get; set; }

        [DisplayName("Điểm đánh giá trung bình")]
        public double? AverageRatingPoint { get; set; }
    }

    public class ProductDetailDataAppMapAction : IMappingAction<Domain.Entities.Product, ProductDetailAppDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public void Process(Domain.Entities.Product source, ProductDetailAppDto destination, ResolutionContext context)
        {
            var mustChooseAttribute = Db.ProductAttributeValue.WhereNotDeleted().Any(x => x.ProductId == source.Id && x.IsRequired);
            if (!mustChooseAttribute)
            {
                var defaultAttribute = Db.ProductAttributeValue.WhereNotDeleted()
                    .FirstOrDefault(x => x.ProductId == source.Id && x.IsTerminalProduct);
                if (defaultAttribute != null)
                {
                    destination.DefaultAttributeValueId = defaultAttribute.Id;
                }

                destination.ProductAttributeValues = null;
            }

            if (source.Type == ProductTypes.Combo)
            {
                var comboData = new ProductComboItemDataAppDto();
                var fixedItems = Db.ProductComboItem.WhereNotDeleted().Where(x => x.ProductId == source.Id).ToList();
                comboData.FixedItems = fixedItems.Select(x => new ProductComboFixedItemDto
                {
                    Id = x.Id,
                    ProductAttributeValueId = x.ProductAttributeValueId,
                    ProductName = x.ProductAttributeValue?.Name ?? "Unknown",
                    ImageUrl = x.ProductAttributeValue?.Product?.ImageUrl,
                    Quantity = x.Quantity,
                }).ToList();

                // Option Groups
                var groups = Db.ProductComboOptionGroup.WhereNotDeleted().Where(g => g.ProductId == source.Id).OrderBy(g => g.Priority).ToList();
                comboData.OptionGroups = groups.Select(g => new ProductComboOptionGroupDataAppDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    MinSelection = g.MinSelection,
                    MaxSelection = g.MaxSelection,
                    IsRequired = g.IsRequired,
                    ProductComboOptionItems = Db.ProductComboOptionItem.Where(i => i.ComboGroupId == g.Id).Select(i => new ProductComboOptionItemDataAppDto
                    {
                        Id = i.Id,
                        ProductName = i.ProductName ?? i.ProductAttributeValue.Name ?? "Unknown",
                        AdjustPrice = i.AdjustPrice,
                    }).ToList(),
                }).ToList();

                destination.ProductCombo = comboData;
            }
        }
    }
}
