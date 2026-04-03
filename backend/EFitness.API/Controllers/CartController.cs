using EFitness.Application.Modules.Shop.Cart.Commands.AddToCart;
using EFitness.Application.Modules.Shop.Cart.Commands.ClearCart;
using EFitness.Application.Modules.Shop.Cart.Commands.RemoveFromCart;
using EFitness.Application.Modules.Shop.Cart.Commands.UpdateCartItem;
using EFitness.Application.Modules.Shop.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public sealed class CartController(IMediator mediator) : ControllerBase
{
    [HttpGet("{memberId:int}")]
    public async Task<ActionResult<CartDto>> GetCart(int memberId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCartQuery(memberId), ct);
        return Ok(result);
    }

    [HttpPost("{memberId:int}/items")]
    public async Task<IActionResult> AddToCart(int memberId, [FromBody] AddToCartRequest request, CancellationToken ct)
    {
        await mediator.Send(new AddToCartCommand(memberId, request.ProductId, request.Quantity), ct);
        return NoContent();
    }

    [HttpPut("{memberId:int}/items/{productId:int}")]
    public async Task<IActionResult> UpdateItem(int memberId, int productId, [FromBody] UpdateCartItemRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateCartItemCommand(memberId, productId, request.Quantity), ct);
        return NoContent();
    }

    [HttpDelete("{memberId:int}/items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(int memberId, int productId, CancellationToken ct)
    {
        await mediator.Send(new RemoveFromCartCommand(memberId, productId), ct);
        return NoContent();
    }

    [HttpDelete("{memberId:int}")]
    public async Task<IActionResult> ClearCart(int memberId, CancellationToken ct)
    {
        await mediator.Send(new ClearCartCommand(memberId), ct);
        return NoContent();
    }
}

public record AddToCartRequest(int ProductId, int Quantity);
public record UpdateCartItemRequest(int Quantity);
