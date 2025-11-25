using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Branch>]
    public class BranchDetailDataAdminDto : BranchDataAdminDto
    {
    }
}