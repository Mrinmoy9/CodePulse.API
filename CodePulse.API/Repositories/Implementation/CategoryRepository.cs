using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace CodePulse.API.Repositories.Implementation
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext dbContext;
        public CategoryRepository(ApplicationDbContext dbContext)
        {
         this.dbContext = dbContext;
        }
        public async Task<Category> CreateAsync(Category category)
        {
            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();

            return category;
        }

       
        public async Task<IEnumerable<Category>> GetAllAsync(String? query = null, 
            String? sortBy = null, String? sortDirection = null,
            int? pageNumber = 1, int? pageSize = 100)
        {
            //query to DB making the categories as IQueryable
            var categories = dbContext.Categories.AsQueryable();

            //Filtering

            if (!string.IsNullOrWhiteSpace(query))
            {
                categories = categories.Where(x => x.Name.Contains(query));
            }

            //Sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (string.Equals(sortBy, "Name", StringComparison.OrdinalIgnoreCase)) 
                {
                    var isAsc = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? true : false;

                   categories = isAsc? categories.OrderBy(x=>x.Name) : categories.OrderByDescending(x=>x.Name);
                }
            }

            //Pagination
            //pagenumer 1 pagesize 5 - skip 0, take 5
            //pagenumer 2 pagesize 5 - skip 5, take 5
            //pagenumer 3 pagesize 5- skip 10, take 5

            var skipResult = (pageNumber - 1) * pageSize;
            categories = categories.Skip(skipResult ?? 0).Take(pageSize ?? 100);

            return await categories.ToListAsync();
            // return await dbContext.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            return await dbContext.Categories.FirstOrDefaultAsync(x=>x.Id  == id);
        }

        public async Task<Category?> UpdateAsync(Category category)
        {
           var existingCategory= await dbContext.Categories.FirstOrDefaultAsync(x=>x.Id == category.Id);
            if (existingCategory is not null)
            { 
                dbContext.Entry(existingCategory).CurrentValues.SetValues(category);
                await dbContext.SaveChangesAsync();
                return category;
            }

            return null;
        }

        public async Task<Category?> DeleteAsync(Guid id)
        {
            var existingCategory= await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);

            if (existingCategory is null)
            {
                return null;
            }

            dbContext.Categories.Remove(existingCategory);
            await dbContext.SaveChangesAsync();
            return existingCategory;
        }

        public async Task<int> GetTotalCount()

        {
            return await dbContext.Categories.CountAsync();
             
        }
    }
}
