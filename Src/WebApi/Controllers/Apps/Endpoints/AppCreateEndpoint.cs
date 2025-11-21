namespace Core.WebApi.Controllers.Apps
{
    public class AppCreateEndpoint<TController, TEntity, TInput> : AppController,
        IControllerEndpoint<TController, AppCreateEndpointAttribute<TController, TEntity, TInput>>
        where TController : BaseController
        where TEntity : class, IStrongEntity
        where TInput : class, IDto
    {
        public IStrongService<TEntity> Service { get; set; }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] TInput input)
        {
            var result = await Service.CreateWithMapper(input);
            return DataResult(result.Id);
        }
    }

    public class AppCreateEndpointAttribute<TController, TEntity, TInput> : BaseControllerEndpointAttribute
        where TController : BaseController
        where TEntity : class, IStrongEntity
        where TInput : class, IDto
    {
        public override Type EndpointType => typeof(AppCreateEndpoint<TController, TEntity, TInput>);
    }
}