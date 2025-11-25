using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Shift>]
    public class ShiftDetailDataAdminDto : ShiftDataAdminDto
    {
    }
}