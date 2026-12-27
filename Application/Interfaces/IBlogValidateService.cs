using Domain.Blogs;

namespace Application.Interfaces;

public interface IBlogValidateService
{
    Task ValidateBlog(Blog blog);
}