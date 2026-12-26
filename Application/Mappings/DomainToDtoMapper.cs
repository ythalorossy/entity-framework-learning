using Application.DTOs;
using Domain.Authors;
using Domain.Blogs;
using Domain.Posts;
using Riok.Mapperly.Abstractions;

namespace Application.Mappings;

// DTOs deliberately expose a subset of the entity, so unmapped source members are expected.
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DomainToDtoMapper
{
    [MapProperty($"{nameof(Blog.Id)}.{nameof(BlogId.Value)}", nameof(BlogDto.Id))]
    public partial BlogDto ToDto(Blog blog);

    [MapProperty($"{nameof(Post.Id)}.{nameof(PostId.Value)}", nameof(PostDto.Id))]
    [MapProperty($"{nameof(Post.AuthorId)}.{nameof(AuthorId.Value)}", nameof(PostDto.AuthorId))]
    [MapProperty($"{nameof(Post.BlogId)}.{nameof(BlogId.Value)}", nameof(PostDto.BlogId))]
    [MapProperty(nameof(Post.PublishedOn), nameof(PostDto.CreatedOn))]
    public partial PostDto ToDto(Post post);

    public partial IEnumerable<PostDto> ToDtos(IEnumerable<Post> posts);
}
