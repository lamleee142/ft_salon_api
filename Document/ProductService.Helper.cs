using PosFnB.Application.Interfaces;

namespace PosFnB.Application.Services
{
    public partial class ProductService : StrongService<Product>, IProductService
    {
        private const SettingCodes SettingCode = SettingCodes.PRODUCT_CODE;

        private const string ShortenName = "SP";

        public ProductService(IDbDataContext db)
            : base(db)
        {
        }

        public IdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public IAccountService AccountService { get; set; }

        public IBackgroundJobClient BackgroundJobClient { get; set; }

        public IStorageRequestClient StorageRequestClient { get; set; }

        public IFileService FileService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IWorkflowStateService WorkflowStateService { get; set; }

        public IProductCategoryService ProductCategoryService { get; set; }

        public IProductMediaService ProductMediaService { get; set; }

        public IProductAttributeValueService ProductAttributeValueService { get; set; }

        public IProductComboOptionGroupService ProductComboOptionGroupService { get; set; }

        public IProductComboOptionItemService ProductComboOptionItemService { get; set; }

        public IProductComboItemService ProductComboItemService { get; set; }

        public IProductToppingService ProductToppingService { get; set; }

        public IRecipeService RecipeService { get; set; }

        public ISiteService SiteService { get; set; }

        public IProductSiteService ProductSiteService { get; set; }
    }
}
