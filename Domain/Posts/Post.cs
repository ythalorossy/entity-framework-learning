using Domain.Authors;
using Domain.Blogs;
using Domain.Categories;
using Domain.Common;
using Domain.Tags;

namespace Domain.Posts;

public class Post(PostId id, string title, string content) : Entity<PostId>(id)
{
    public string Title { get; set; } = title;
    public string Content { get; set; } = content;
    public DateTime PublishedOn { get; set; } = DateTime.UtcNow;
    public bool Archived { get; set; }

    // Category relationship
    public CategoryId CategoryId { get; private set; } = null!;
    public Category Category { get; private set; } = null!;

    // Blog relationship
    public BlogId BlogId { get; private set; } = null!;
    public Blog Blog { get; private set; } = null!;

    // Author relationship (composite foreign key)

    public AuthorId AuthorId { get; set; } = null!;
    public string AuthorEmail { get; set; } = null!;
    public Author Author { get; private set; } = null!;

    // Cloning relationship
    public PostId? ClonedFromId { get; set; } // Nullable to allow for posts that are not clones
    public Post? ClonedFrom { get; set; } // Nullable to allow for posts that are not clones

    public List<Tag> Tags { get; set; } = [];

    public Post SetAuthor(Author author)
    {
        Author = author;
        AuthorId = author.Id;
        AuthorEmail = author.Email;
        return this;
    }

    public Post SetBlog(Blog blog)
    {
        Blog = blog;
        BlogId = blog.Id;
        return this;
    }

    public void AddCategory(Category category)
    {
    }

    public Post SetCategory(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        Category = category;
        CategoryId = category.Id;
        return this;
    }
}