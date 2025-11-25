using Core.Application.Dto.Admins;
using Core.Application.Dto.Apps;

namespace Core.Application.Services
{
    public interface IServiceCatalogService : IStrongService<ServiceCatalog>
    {
        Task<IPaging<TResult>> GetPage<TResult>(ServiceCatalogFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<ServiceCatalog> Create(ServiceCatalogCreateDataAdminDto input);

        Task<ServiceCatalog> Update(Guid id, ServiceCatalogUpdateDataAdminDto input);

        Task<ServiceCatalog> Delete(ServiceCatalogDeleteDataAdminDto input);

        //APP
        Task<IPaging<ServiceCatalogDataAppDto>> GetPage(ServiceCatalogFilterAppDto filter);
    }

    public partial class ServiceCatalogService : StrongService<ServiceCatalog>, IServiceCatalogService
    {
        private const SettingCodes SettingCode = SettingCodes.SERVICE_CATALOG_CODE;

        private const string ShortenName = "DV";

        public ServiceCatalogService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(ServiceCatalogFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(ServiceCatalog.CreateAt),
                };
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<ServiceCatalog> Create(ServiceCatalogCreateDataAdminDto input)
        {
            //if (input.Code.IsNotNullOrEmpty())
            //{
            //    input.Code = input.Code!.ToUpper();
            //}

            if (input.BranchId.HasValue)
            {
                var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == input.BranchId.Value);
                if (branch == null)
                    throw new InputDataException($"Chi nhánh với Id {input.BranchId.Value} không tồn tại");
            }

            var serviceCatalog = await CreateWithMapper<ServiceCatalog>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);
                if (!e.PriceEffectiveDate.HasValue)
                {
                    e.PriceEffectiveDate = DateTime.UtcNow;
                }
            });
            return serviceCatalog;
        }

        public async Task<ServiceCatalog> Update(Guid id, ServiceCatalogUpdateDataAdminDto input)
        {
            var serviceCatalog = await GetFirstById(id);
            if (serviceCatalog == null)
                throw new InputDataException($"Dịch vụ với Id {id} không tồn tại");

            if (input.BranchId.HasValue)
            {
                var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == input.BranchId.Value);
                if (branch == null)
                    throw new InputDataException($"Chi nhánh với Id {input.BranchId.Value} không tồn tại");
            }

            if (input.Price.HasValue && input.Price != serviceCatalog.Price)
            {
                if (!input.PriceEffectiveDate.HasValue)
                {
                    input.PriceEffectiveDate = DateTime.UtcNow;
                }
            }

            await UpdateWithMapper(serviceCatalog, input);
            return serviceCatalog;
        }

        public async Task<ServiceCatalog> Delete(ServiceCatalogDeleteDataAdminDto input)
        {
            return await SoftDelete<ServiceCatalog>(input.ServiceCatalogId);
        }

        public async Task<IPaging<ServiceCatalogDataAppDto>> GetPage(ServiceCatalogFilterAppDto filter)
        {
            var query = Db.ServiceCatalog
                .Include(x => x.Branch)
                .Where(x => x.State == ServiceCatalogStates.Active);

            var result = await filter.ToQueryable(query, null);
            var total = await result.CountAsync();

            var items = await result
                .Skip((filter.Page - 1) * filter.Size)
                .Take(filter.Size)
                .ToListAsync();

            var data = Mapper.MapData<List<ServiceCatalogDataAppDto>>(items);

            return new Paging<ServiceCatalogDataAppDto>(filter.Page, filter.Size)
            {
                Items = data,
                Total = total,
            };
        }
    }
}