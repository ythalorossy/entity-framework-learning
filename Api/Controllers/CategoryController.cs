using Api.Middleware;
using Application.UseCases.Categories;
using Domain.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoryController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    /// <summary>
    ///     Creates a category.
    /// </summary>
    /// <response code="200">The id of the created category.</response>
    /// <response code="400">The name was blank, or a category with the same name already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryId), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command)
    {
        var categoryId = await _mediator.Send(command);
        return Ok(categoryId);
    }
}
