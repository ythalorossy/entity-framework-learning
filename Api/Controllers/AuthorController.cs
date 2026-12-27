using Application.UseCases.Authors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(IMediator mediator) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAuthor command)
    {
        // Exceptions are handled centrally by GlobalExceptionHandlingMiddleware:
        //   InvalidOperationException -> 409 Conflict
        //   ValidationException       -> 400 Bad Request
        //   anything else             -> 500 Internal Server Error
        var authorId = await mediator.Send(command);
        return Ok(authorId);
    }
}
