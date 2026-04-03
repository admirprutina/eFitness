using EFitness.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class TestErrorsController : ControllerBase
{
    [HttpGet("not-found")]
    public IActionResult ThrowNotFound()
    {
        throw new NotFoundException("User with id 999 was not found.");
    }

    [HttpGet("validation")]
    public IActionResult ThrowValidation()
    {
        throw new ValidationException("Test validation error from controller.");
    }
}
