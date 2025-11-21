namespace Core.WebApi.Controllers.Apps
{
    public class AppSoftDeleteEndpoint<TController, TEntity> : AppController,
        IControllerEndpoint<TController, AppSoftDeleteEndpointAttribute<TController, TEntity>>
        where TController : BaseController
        where TEntity : class, IStrongEntity
    {
        public IStrongService<TEntity> Service { get; set; }

        [HttpDelete("{id}")]
        [SwaggerOperation("Khóa [controller]")]
        [Transactional]
        public async Task<SuccessResult> SoftDelete(RouteId route)
        {
            await Service.SoftDelete(route.Id);
            return SuccessResult();
        }

        //[HttpPut("{id}/Restore")]
        //[SwaggerOperation("Mở khóa [controller]")]
        //[Transactional]
        //public async Task<SuccessResult> Restore(RouteId route)
        //{
        //    await Service.Restore(route.Id);
        //    return SuccessResult();
        //}
    }

    public class AppSoftDeleteEndpointAttribute<TController, TEntity> : BaseControllerEndpointAttribute
        where TController : BaseController
        where TEntity : class, IStrongEntity
    {
        public override Type EndpointType => typeof(AppSoftDeleteEndpoint<TController, TEntity>);
    }
}