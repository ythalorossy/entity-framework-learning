using Application.Exceptions;
using Application.Interfaces;
using Domain.Blogs;

namespace Application.Services;

public class BlogValidateService(
    IBlogRepository<BlogId, Blog> blogRepository) : IBlogValidateService
{
    public async Task ValidateBlog(Blog blog)
    {
        ArgumentNullException.ThrowIfNull(blog);

        var existingBlog = await blogRepository.GetBlogByNameAndUriAsync(blog.Name, blog.SiteUri);

        if (existingBlog != null)
            throw new ValidationException(["A blog with the same name and URI already exists."]);
    }
}
