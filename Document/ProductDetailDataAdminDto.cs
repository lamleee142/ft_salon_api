using PosFnB.Application.Dto.Admins.ProductCombo;
using PosFnB.Application.Dto.Admins.ProductComboOptionGroup;
using PosFnB.Application.Dto.Admins.ProductTopping;
using PosFnB.Application.Dto.Admins.Recipe;

namespace PosFnB.Application.Dto.Admins.Product
{
    [MapFromEntity<Domain.Entities.Product, ProductDetailDataAdminMapAction>]
    public class ProductDetailDataAdminDto : ProductDataAdminDto
    {
        [DisplayName("Danh sách hình ảnh, video")]
        public List<ProductMediaDataAdminDto>? ProductMedias { get; set; }

        [DisplayName("Danh sách giá trị thuộc tính")]
        public List<ProductAttributeValueDataAdminDto>? ProductAttributeValues { get; set; }

        [DisplayName("Danh sách công thức sản phẩm chính")]
        public List<RecipeItemAdminDto>? MainRecipes { get; set; }

        [DisplayName("Danh sách công thức sản phẩm con")]
        public List<RecipeItemAdminDto>? SubRecipes { get; set; }

        [DisplayName("Danh sách sản phẩm gốc trong sản phẩm kết hợp")]
        public List<ProductComboItemDataAdminDto>? ProductCombos { get; set; }

        [DisplayName("Danh sách sản phẩm con trong sản phẩm kết hợp")]
        public List<ProductComboItemDataAdminDto>? ProductComboItems { get; set; }

        [DisplayName("Danh sách nhóm tùy chọn sản phẩm kết hợp")]
        public List<ProductComboOptionGroupDataAdminDto>? ProductComboOptionGroups { get; set; }

        [DisplayName("Danh sách topping đi kèm")]
        public List<ProductToppingDataAdminDto>? ProductToppings { get; set; }
    }

    public class ProductDetailDataAdminMapAction : IMappingAction<Domain.Entities.Product, ProductDetailDataAdminDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public void Process(Domain.Entities.Product source, ProductDetailDataAdminDto destination, ResolutionContext context)
        {
            var productMedias = Db.ProductMedia
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id)
                .OrderBy(x => x.Priority)
                .ToList();
            destination.ProductMedias = productMedias.Any() ? Mapper.MapData<List<ProductMediaDataAdminDto>>(productMedias) : null;

            var productAttributeValues = Db.ProductAttributeValue
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id)
                .OrderBy(x => x.AttributeId)
                .ToList();
            destination.ProductAttributeValues = productAttributeValues.Any() ? Mapper.MapData<List<ProductAttributeValueDataAdminDto>>(productAttributeValues) : null;

            var mainRecipes = Db.Recipe
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id && x.SubProductId == null)
                .ToList();
            destination.MainRecipes = mainRecipes.Any() ? Mapper.MapData<List<RecipeItemAdminDto>>(mainRecipes) : null;

            var subRecipes = Db.Recipe
                .WhereNotDeleted()
                .Where(x => x.SubProductId == source.Id)
                .ToList();
            destination.SubRecipes = subRecipes.Any() ? Mapper.MapData<List<RecipeItemAdminDto>>(subRecipes) : null;

            var productCombos = Db.ProductComboItem
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id)
                .ToList();
            destination.ProductCombos = productCombos.Any() ? Mapper.MapData<List<ProductComboItemDataAdminDto>>(productCombos) : null;

            var productComboItems = Db.ProductComboItem
                .WhereNotDeleted()
                .Where(x => x.ComboId == source.Id)
                .ToList();
            destination.ProductComboItems = productComboItems.Any() ? Mapper.MapData<List<ProductComboItemDataAdminDto>>(productComboItems) : null;

            var productComboOptionGroups = Db.ProductComboOptionGroup
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id)
                .OrderBy(x => x.Priority)
                .ToList();
            destination.ProductComboOptionGroups = productComboOptionGroups.Any() ? Mapper.MapData<List<ProductComboOptionGroupDataAdminDto>>(productComboOptionGroups) : null;

            var productToppings = Db.ProductTopping
                .WhereNotDeleted()
                .Where(x => x.ProductId == source.Id)
                .ToList();
            destination.ProductToppings = productToppings.Any() ? Mapper.MapData<List<ProductToppingDataAdminDto>>(productToppings) : null;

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
}
