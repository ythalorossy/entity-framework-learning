using Application.Exceptions;
using Application.Interfaces;
using Domain.Blogs;
using MediatR;

namespace Application.UseCases.Blogs;

public record CreateBlog(Guid? Id, string Name, string SiteUri) : IRequest<BlogId>;

public class CreateBlogHandler(
    IBlogRepository<BlogId, Blog> blogRepository,
    IBlogValidateService blogValidateService
) : IRequestHandler<CreateBlog, BlogId>
{
    public async Task<BlogId> Handle(CreateBlog request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException(["Name is required."]);

        if (!Uri.TryCreate(request.SiteUri, UriKind.Absolute, out var siteUri))
            throw new ValidationException(["SiteUri must be a valid absolute URI."]);

        var blogId = BlogId.New();
        var blog = new Blog(blogId, request.Name, siteUri);
        await blogValidateService.ValidateBlog(blog);
        await blogRepository.AddBlogAsync(blog);
        return blogId;
    }
}