using Api.Middleware;
using Application.UseCases.Authors;
using Domain.Authors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthorController(IMediator mediator) : Controller
{
    /// <summary>
    ///     Creates an author.
    /// </summary>
    /// <remarks>
    ///     Errors are handled centrally by <see cref="GlobalExceptionHandlingMiddleware" />:
    ///     a duplicate name and email returns 409 Conflict, a blank field returns 400 Bad Request.
    /// </remarks>
    /// <response code="200">The id of the created author.</response>
    /// <response code="400">The name or email was blank.</response>
    /// <response code="409">An author with the same name and email already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(AuthorId), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateAuthor command)
    {
        var authorId = await mediator.Send(command);
        return Ok(authorId);
    }
}
