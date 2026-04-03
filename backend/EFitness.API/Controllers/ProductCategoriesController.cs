using EFitness.Application.Modules.Shop.ProductCategories.Queries.List;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public sealed class ProductCategoriesController : ControllerBase
    {
        private readonly ISender _sender;

        public ProductCategoriesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IReadOnlyList<ListProductCategoriesQueryDto>> List([FromQuery] bool onlyActive = true, CancellationToken ct = default)
        {
            return await _sender.Send(new ListProductCategoriesQuery { OnlyActive = onlyActive }, ct);
        }
    }
}
