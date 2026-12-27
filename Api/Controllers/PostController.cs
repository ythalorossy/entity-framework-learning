using Api.Middleware;
using Application.UseCases.Posts;
using Domain.Posts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PostController(IMediator mediator) : Controller
{
    /// <summary>
    ///     Creates a post.
    /// </summary>
    /// <remarks>
    ///     The blog, author and category referenced by the command must all exist.
    /// </remarks>
    /// <response code="200">The id of the created post.</response>
    /// <response code="404">The referenced blog, author or category does not exist.</response>
    /// <response code="409">A post with the same blog, author, category, title and content already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PostId), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreatePost command)
    {
        var postId = await mediator.Send(command);
        return Ok(postId);
    }

    /// <summary>
    ///     Clones an existing post, keeping its author, blog and category.
    /// </summary>
    /// <response code="200">The id of the cloned post.</response>
    /// <response code="404">No post exists with that id.</response>
    [HttpPost]
    [Route("clone")]
    [ProducesResponseType(typeof(PostId), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Clone([FromBody] ClonePost command)
    {
        var postId = await mediator.Send(command);
        return Ok(postId);
    }

    /// <summary>
    ///     Reassigns a post to a different category.
    /// </summary>
    /// <param name="postId">The guid of the post.</param>
    /// <response code="200">The category was assigned.</response>
    /// <response code="404">The post or the category does not exist.</response>
    [HttpPost]
    [Route("{postId}/categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddCategory(string postId, [FromBody] AddCategoryToPost command)
    {
        await mediator.Send(command);
        return Ok();
    }
}
