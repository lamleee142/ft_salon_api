using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.ServiceCatalog>]
    public class ServiceCatalogDetailDataAdminDto : ServiceCatalogDataAdminDto
    {
    }
}