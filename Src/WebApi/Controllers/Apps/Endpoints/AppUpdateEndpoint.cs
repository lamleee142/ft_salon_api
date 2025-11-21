namespace Core.WebApi.Controllers.Apps
{
    public class AppUpdateEndpoint<TController, TEntity, TInput> : AppController,
        IControllerEndpoint<TController, AppUpdateEndpointAttribute<TController, TEntity, TInput>>
        where TController : BaseController
        where TEntity : class, IStrongEntity
        where TInput : class, IDto
    {
        public IStrongService<TEntity> Service { get; set; }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<SuccessResult> Update(RouteId route, [FromBody] TInput input)
        {
            await Service.UpdateWithMapper(route.Id, input);
            return SuccessResult();
        }
    }

    public class AppUpdateEndpointAttribute<TController, TEntity, TInput> : BaseControllerEndpointAttribute
        where TController : BaseController
        where TEntity : class, IStrongEntity
        where TInput : class, IDto
    {
        public override Type EndpointType => typeof(AppUpdateEndpoint<TController, TEntity, TInput>);
    }
}