using System.Text.Json.Serialization;
using Api.Middleware;
using Application.Interfaces;
using Application.Mappings;
using Application.Services;
using Application.UseCases.Blogs;
using Data;
using Data.Repositories;
using Domain.Authors;
using Domain.Blogs;
using Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Domain.Posts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddTransient<GlobalExceptionHandlingMiddleware>(); // Register the global exception handling middleware
builder.Services.AddOpenApi(); // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<DataDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? throw new InvalidOperationException(
                               "Connection string 'DefaultConnection' is not configured.");

    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.EnableRetryOnFailure(
            10,
            TimeSpan.FromSeconds(30),
            null));
});
builder.Services.AddMemoryCache();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateBlog).Assembly));
builder.Services.AddSingleton<DomainToDtoMapper>();

// Repositories
builder.Services.AddScoped<IBlogRepository<BlogId, Blog>, BlogRepository>();
builder.Services.AddScoped<IAuthorRepository<AuthorId, Author>, AuthorRepository>();
builder.Services.AddScoped<IPostRepository<PostId, Post>, PostRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
// Domain Services
builder.Services.AddScoped<IBlogValidateService, BlogValidateService>();
builder.Services.AddScoped<IAuthorValidateService, AuthorValidateService>();
builder.Services.AddScoped<ICategoryValidateService, CategoryValidateService>();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // The raw OpenAPI document.
    app.MapOpenApi();
    // An interactive reference UI rendered from the same document.
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();