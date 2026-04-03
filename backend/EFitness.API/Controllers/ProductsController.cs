using EFitness.API.Contracts.Shop;
using EFitness.Application.Common.Storage; 
using EFitness.Application.Modules.Shop.ProductImages.Commands.Create;
using EFitness.Application.Modules.Shop.ProductImages.Commands.Delete;
using EFitness.Application.Modules.Shop.ProductImages.Commands.Update;
using EFitness.Application.Modules.Shop.ProductImages.Commands.SetPrimary;
using EFitness.Application.Modules.Shop.ProductImages.Queries.List;
using EFitness.Application.Modules.Shop.Products.Commands.Create;
using EFitness.Application.Modules.Shop.Products.Commands.Delete;
using EFitness.Application.Modules.Shop.Products.Commands.Update;
using EFitness.Application.Modules.Shop.Products.Queries.GetById;
using EFitness.Application.Modules.Shop.Products.Queries.List;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ISender _sender;

        public ProductsController(ISender sender)
        {
            _sender = sender;
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<int>> Create(CreateProductCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task Update(int id, UpdateProductCommand command, CancellationToken ct)
        {
            
            command.Id = id;

            await _sender.Send(command, ct);
        }

        
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new DeleteProductCommand { Id = id }, ct);
        }

        
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Member,Admin")]
        public async Task<GetProductByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var dto = await _sender.Send(new GetProductByIdQuery { Id = id }, ct);
            
            return dto;
        }

        
        [HttpGet]
        [Authorize(Roles = "Member,Admin")]
        public async Task<PageResult<ListProductsQueryDto>> List([FromQuery] ListProductsQuery query, CancellationToken ct)
        {
            var result = await _sender.Send(query, ct);
            return result;
        }

        [HttpPost("{productId:int}/images")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IReadOnlyList<string>>> UploadImages(int productId, [FromForm] UploadProductImagesRequest request, CancellationToken ct)
        {
            if (request.Files == null || request.Files.Count == 0)
                return BadRequest("No files provided.");

            var files = request.Files.Select(f => new FileUploadDto
            {
                FileName = f.FileName,
                ContentType = f.ContentType,
                Length = f.Length,
                Content = f.OpenReadStream()
            }).ToList();

            var command = new UploadProductImagesCommand
            {
                ProductId = productId,
                Files = files
            };

            var result = await _sender.Send(command, ct);

            return Ok(result);
        }

        [HttpPut("{productId:int}/images/{imageId:int}")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<string>> UpdateImage(int productId, int imageId, [FromForm] UpdateProductImageRequest request, CancellationToken ct)
        {
            if (request.File is null)
                return BadRequest("File is required.");

            var file = new FileUploadDto
            {
                FileName = request.File.FileName,
                ContentType = request.File.ContentType,
                Length = request.File.Length,
                Content = request.File.OpenReadStream()
            };

            var result = await _sender.Send(new UpdateProductImageCommand
            {
                ProductId = productId,
                ImageId = imageId,
                File = file
            }, ct);

            return Ok(result);
        }

        [HttpDelete("{productId:int}/images/{imageId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteImage(int productId, int imageId, CancellationToken ct)
        {
            await _sender.Send(new DeleteProductImageCommand
            {
                ProductId = productId,
                ImageId = imageId
            }, ct);

            return NoContent();
        }

        [HttpGet("{productId:int}/images")]
        [Authorize(Roles = "Member, Admin")]
        public async Task<IReadOnlyList<ProductImageListItemDto>> ListImages(int productId, CancellationToken ct)
        {
            return await _sender.Send(new ListProductImagesQuery { ProductId = productId }, ct);
        }

        [HttpPut("{productId:int}/images/{imageId:int}/primary")]
        [Authorize(Roles = "Member, Admin")]
        public async Task<IActionResult> SetPrimaryImage(int productId, int imageId, CancellationToken ct)
        {
            await _sender.Send(new SetPrimaryProductImageCommand
            {
                ProductId = productId,
                ImageId = imageId
            }, ct);

            return NoContent();
        }

    }
}
