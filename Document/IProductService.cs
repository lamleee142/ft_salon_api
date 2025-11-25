namespace PosFnB.Application.Interfaces
{
    public interface IProductService : IStrongService<Product>
    {
        Task<IPaging<TResult>> GetPage<TResult>(ProductFilterAdminDto filter)
            where TResult : class;

        Task<IPaging<ProductDataAppDto>> GetPageApp(ProductFilterAppDto filter);

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Product> Create(ProductCreateDataAdminDto input);

        Task<Product> BundleCreate(ProductBundleCreateDataAdminDto input);

        Task<Product> Update(Guid id, ProductUpdateDataAdminDto input);

        Task<Product> BundleUpdate(Guid id, ProductBundleUpdateDataAdminDto input);

        Task<Product> Delete(ProductDeleteDataAdminDto input);

        Task<Product> Active(ProductActiveDataAdminDto input);

        Task<Product> Inactive(ProductInActiveDataAdminDto input);

        Task<bool> IsExistedCode(Guid? id, string code);

        Task<Product?> GetFirstOrDefaultByCode(string code);
    }
}
