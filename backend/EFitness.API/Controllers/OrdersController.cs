using EFitness.Application.Common;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Shop.Orders.Commands.Create;
using EFitness.Application.Modules.Shop.Orders.Commands.Delete;
using EFitness.Application.Modules.Shop.Orders.Commands.Update;
using EFitness.Application.Modules.Shop.Orders.Queries.GetById;
using EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;
using EFitness.Application.Modules.Shop.Orders.Queries.List;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EFitness.API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly ICurrentUserService _currentUser;

        public OrdersController(ISender sender, ICurrentUserService currentUser)
        {
            _sender = sender;
            _currentUser = currentUser;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateOrderCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task Update(int id, UpdateOrderCommand command, CancellationToken ct)
        {
            command.Id = id;

            await _sender.Send(command, ct);
        }

        [HttpDelete("{id:int}")]
        public async Task Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new DeleteOrderCommand { Id = id }, ct);
        }

        [HttpGet("{id:int}")]
        public async Task<GetOrderByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var dto = await _sender.Send(new GetOrderByIdQuery { Id = id }, ct);

            return dto;
        }

        [HttpGet]
        public async Task<PageResult<ListOrdersQueryDto>> List(
            [FromQuery] ListOrdersQuery query,
            CancellationToken ct)
        {
            var result = await _sender.Send(query, ct);
            return result;
        }

        [Authorize]
        [HttpGet("{id:int}/invoice")]
        public async Task<IActionResult> GetInvoice(int id, CancellationToken ct)
        {
            var bytes = await _sender.Send(
                new GenerateInvoiceQuery(id, _currentUser.GetUserId(), _currentUser.GetRole()), ct);

            return File(bytes, "application/pdf", $"invoice-{id:D6}.pdf");
        }
    }
}
