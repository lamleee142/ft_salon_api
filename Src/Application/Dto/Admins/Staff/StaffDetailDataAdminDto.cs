using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Staff>]
    public class StaffDetailDataAdminDto : StaffDataAdminDto
    {
    }
}