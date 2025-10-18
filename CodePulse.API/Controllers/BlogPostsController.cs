using Azure;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Implementation;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostsController : ControllerBase
    {
        private readonly IBlogPostRepository blogPostRepository;
        private readonly ICategoryRepository categoryRepository;

        public BlogPostsController(IBlogPostRepository blogPostRepository, ICategoryRepository categoryRepository)
        {
            this.blogPostRepository = blogPostRepository;
            this.categoryRepository = categoryRepository;
        }
        //POST: https://localhost:7025/api/blogposts
        [HttpPost]
        [Authorize(Roles = "Writter")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequestDto request)
        {
            // Convert DTO to Domain
            var blogPost = new BlogPost
            {
                Title = request.Title,
                ShortDescription = request.ShortDescription,
                Content = request.Content,
                FeaturedImageUrl = request.FeaturedImageUrl,
                UrlHandle = request.UrlHandle,
                PublishedDate = request.PublishedDate,
                Author = request.Author,
                IsVisible = request.IsVisible,
                categories = new List<Category>()
            };

            foreach (var categoryGuid in request.Categories) 
            {
                var exisitngCategory = await categoryRepository.GetByIdAsync(categoryGuid);
                if (exisitngCategory is not null)
                {
                    blogPost.categories.Add(exisitngCategory);
                }
                
            }

            blogPost = await blogPostRepository.CreateAsync(blogPost);

            //convert domain Model back to DTO

            var response = new BlogPostDto
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                ShortDescription = blogPost.ShortDescription,
                Content = blogPost.Content,
                FeaturedImageUrl = blogPost.FeaturedImageUrl,
                UrlHandle = blogPost.UrlHandle,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.categories.Select(x => new CategoryDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    UrlHandle = x.UrlHandle
                }).ToList()
            };
            return Ok(response);
           
        }

        //GET : https://localhost:7025/api/blogposts

        [HttpGet]
        public async Task<IActionResult> GetAllBlogPosts()
        {
         var blogposts=await blogPostRepository.GetAllAsync();
            // Map Domain Model to DTO
            var response = new List<BlogPostDto>();
            foreach (var blogPost in blogposts)
            {
                response.Add(new BlogPostDto
                {
                    Id = blogPost.Id,
                    Title = blogPost.Title, 
                    ShortDescription = blogPost.ShortDescription,
                    Content = blogPost.Content,
                    FeaturedImageUrl = blogPost.FeaturedImageUrl,
                    UrlHandle = blogPost.UrlHandle,
                    PublishedDate = blogPost.PublishedDate,
                    Author = blogPost.Author,
                    IsVisible = blogPost.IsVisible,
                    Categories = blogPost.categories.Select(x => new CategoryDTO
                    {
                        Id = x.Id,
                        Name = x.Name,
                        UrlHandle = x.UrlHandle
                    }).ToList()

                });
            }
            return Ok(response);
        }

        //Get: https://localhost:7025/api/blogposts/{id}
        [HttpGet]
        [Route("{Id:guid}")]
        public async Task<IActionResult> GetBlogpostById(Guid id)
        {
           var blog= await blogPostRepository.GetByIdAsync(id);
            if (blog is not null)
            {
                //convert domain model to DTO
                var response = new BlogPostDto()
                {
                    Id = blog.Id,
                    Title = blog.Title,
                    ShortDescription = blog.ShortDescription,
                    Content = blog.Content,
                    FeaturedImageUrl = blog.FeaturedImageUrl,
                    UrlHandle = blog.UrlHandle,
                    PublishedDate = blog.PublishedDate,
                    Author = blog.Author,
                    IsVisible = blog.IsVisible,
                    Categories = blog.categories.Select(x => new CategoryDTO
                    {
                        Id = x.Id,
                        Name = x.Name,
                        UrlHandle = x.UrlHandle
                    }).ToList()
                };
                return Ok(response);


            }

            return NotFound();
        }

        //GET : https://localhost:7025/api/BlogPosts/{urlHandle}
        [HttpGet]
        [Route("{urlHandle}")]
        public async Task<IActionResult> GetBlogPostByUrlHandle([FromRoute] string urlHandle)
        { 
            //Get blogpost details from repository
            var blogPost= await blogPostRepository.GetByUrlHandleAsync(urlHandle);
            if (blogPost is not null)
            {
                //convert domain model to DTO
                var response = new BlogPostDto()
                {
                    Id = blogPost.Id,
                    Title = blogPost.Title,
                    ShortDescription = blogPost.ShortDescription,
                    Content = blogPost.Content,
                    FeaturedImageUrl = blogPost.FeaturedImageUrl,
                    UrlHandle = blogPost.UrlHandle,
                    PublishedDate = blogPost.PublishedDate,
                    Author = blogPost.Author,
                    IsVisible = blogPost.IsVisible,
                    Categories = blogPost.categories.Select(x => new CategoryDTO
                    {
                        Id = x.Id,
                        Name = x.Name,
                        UrlHandle = x.UrlHandle
                    }).ToList()
                };
                return Ok(response);
            }
            return NotFound();




        }

        //Put: https://localhost:7025/api/blogposts/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writter")]
        public async Task<IActionResult> UpdateBlogPost([FromRoute] Guid id, UpdateBlogPostRequestDTO request)
        {
            //Convert DTO to Domain Model
            var blogPost = new BlogPost
            {
                Id = id,
                Title = request.Title,
                ShortDescription = request.ShortDescription,
                Content = request.Content,
                FeaturedImageUrl = request.FeaturedImageURL,
                UrlHandle = request.UrlHandle,
                PublishedDate = request.PublishedDate,
                Author = request.Author,
                IsVisible = request.IsVisible,
                categories = new List<Category>()
            };

            foreach (var categoryGuid in request.Categories)
            {
                var existingCategory = await categoryRepository.GetByIdAsync(categoryGuid);
                if (existingCategory is not null)
                {
                    blogPost.categories.Add(existingCategory);
                }
            }

                //Call Repository to update the blog post domain model
                var updatedBlogPost = await blogPostRepository.UpdateAsync(blogPost);
                if(updatedBlogPost is null)
                {
                    return NotFound();
                }
                //Convert Domain Model to DTO
                var response = new BlogPostDto
                {
                    Id = updatedBlogPost.Id,
                    Title = updatedBlogPost.Title,
                    ShortDescription = updatedBlogPost.ShortDescription,
                    Content = updatedBlogPost.Content,
                    FeaturedImageUrl = updatedBlogPost.FeaturedImageUrl,
                    UrlHandle = updatedBlogPost.UrlHandle,
                    PublishedDate = updatedBlogPost.PublishedDate,
                    Author = updatedBlogPost.Author,
                    IsVisible = updatedBlogPost.IsVisible,
                    Categories = updatedBlogPost.categories.Select(x => new CategoryDTO
                    {
                        Id = x.Id,
                        Name = x.Name,
                        UrlHandle = x.UrlHandle
                    }).ToList()
                };

            return Ok(response);


        }

        //Delete: https://localhost:7025/api/blogposts/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writter")]
        public async Task<IActionResult> DeleteBlogPost([FromRoute] Guid id)
        {
            
            var deletedBlogPost = await blogPostRepository.DeleteAsync(id);

            if (deletedBlogPost is null)
            {
                return NotFound();
            }
            //Convert Domain model to DTO
            var response = new BlogPostDto
            {
                Id = deletedBlogPost.Id,
                Title = deletedBlogPost.Title,
                ShortDescription = deletedBlogPost.ShortDescription,
                Content = deletedBlogPost.Content,
                FeaturedImageUrl = deletedBlogPost.FeaturedImageUrl,
                UrlHandle = deletedBlogPost.UrlHandle,
                PublishedDate = deletedBlogPost.PublishedDate,
                Author = deletedBlogPost.Author,
                IsVisible = deletedBlogPost.IsVisible
               
            };
            return Ok(response);

        }

    }
}
