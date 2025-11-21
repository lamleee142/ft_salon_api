namespace Core.Application.Abstracts
{
    public interface IHierarchyDto<TParentDto, TChildrenDto>
        where TParentDto : IDto
        where TChildrenDto : IDto
    {
        public TParentDto? Parent { get; set; }

        public List<TChildrenDto>? Children { get; set; }
    }
}
