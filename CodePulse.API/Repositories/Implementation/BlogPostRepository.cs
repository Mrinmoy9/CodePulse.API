using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Repositories.Implementation
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly ApplicationDbContext dbContext;
        public BlogPostRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<BlogPost> CreateAsync(BlogPost blogPost)
        {
            await dbContext.Blogposts.AddAsync(blogPost);
            await dbContext.SaveChangesAsync();
            return blogPost;
        }

        

        public async Task<IEnumerable<BlogPost>> GetAllAsync()
        {
            return await dbContext.Blogposts.Include(x => x.categories).ToListAsync(); // .include To get category (relationship)
        }

        public async Task<BlogPost?> GetByIdAsync(Guid id) 
        {
            return await dbContext.Blogposts.Include(x=>x.categories).FirstOrDefaultAsync(x => x.Id == id);
            
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
        {
           var existingBlogPost= await dbContext.Blogposts.Include(x=>x.categories).
                FirstOrDefaultAsync(x => x.Id == blogPost.Id);

            if (existingBlogPost is not null)
            {
                //update BlogPost
                dbContext.Entry(existingBlogPost).CurrentValues.SetValues(blogPost);

                //update categories
                existingBlogPost.categories =blogPost.categories;

                await dbContext.SaveChangesAsync();

                return blogPost;


            }

            return null; // If the blog post does not exist, return null
        }

        public async Task<BlogPost?> DeleteAsync(Guid id)
        {
            var existingBlogPost = await dbContext.Blogposts.FirstOrDefaultAsync(x=>x.Id == id);

            if (existingBlogPost is not null)
            {
               dbContext.Blogposts.Remove(existingBlogPost);
               await dbContext.SaveChangesAsync();
                return existingBlogPost; // Return the deleted blog post
            }
            return null; // If the blog post does not exist, return null

        }

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlhandle)
        {
            return await dbContext.Blogposts.Include(x => x.categories).FirstOrDefaultAsync(x => x.UrlHandle == urlhandle);
        }
    }
}
