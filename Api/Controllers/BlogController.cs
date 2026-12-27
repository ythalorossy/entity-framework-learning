using Api.Middleware;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.UseCases.Blogs;
using Application.UseCases.Posts;
using Domain.Blogs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ValidationException = Application.Exceptions.ValidationException;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BlogController(IMediator mediator, DomainToDtoMapper mapper)
    : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    private readonly DomainToDtoMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    /// <summary>
    ///     Creates a blog.
    /// </summary>
    /// <response code="200">The id of the created blog.</response>
    /// <response code="400">The name was blank, the siteUri was not a valid absolute URI, or a blog with the same name and URI already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(BlogId), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateBlog([FromBody] CreateBlog command)
    {
        var blogId = await _mediator.Send(command);
        return Ok(blogId);
    }

    /// <summary>
    ///     Gets a single blog.
    /// </summary>
    /// <param name="blogId">The guid of the blog.</param>
    /// <response code="200">The requested blog.</response>
    /// <response code="400">The blogId was not a valid guid.</response>
    /// <response code="404">No blog exists with that id.</response>
    [HttpGet]
    [Route("{blogId}")]
    [ProducesResponseType(typeof(BlogDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBlog(string blogId)
    {
        var blog = await _mediator.Send(new GetBlog(blogId));
        return Ok(_mapper.ToDto(blog));
    }

    /// <summary>
    ///     Lists the posts belonging to a blog.
    /// </summary>
    /// <param name="blogId">The guid of the blog.</param>
    /// <response code="200">The posts for the blog. An empty array when the blog has no posts.</response>
    /// <response code="400">The blogId was not a valid guid.</response>
    /// <response code="404">No blog exists with that id.</response>
    [HttpGet]
    [Route("{blogId}/posts")]
    [ProducesResponseType(typeof(IEnumerable<PostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPosts(string blogId)
    {
        if (!Guid.TryParse(blogId, out var parsedBlogId))
            throw new ValidationException(["Invalid blog ID format"]);

        var posts = await _mediator.Send(new GetPostsForBlog(new BlogId(parsedBlogId)));

        // A missing blog is reported by the handler as BlogNotFoundLayerException.
        // A blog that exists but has no posts is a valid, empty result.
        return Ok(_mapper.ToDtos(posts));
    }
}
