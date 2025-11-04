using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }



        [HttpPost]
       // [Authorize(Roles = "Writter")]
        public async Task<IActionResult> CreateCategory([FromBody]CreateCategoryRequestDTO request)
        {
            // Map DTO to Domain Model
            var category = new Category()
            {
                Name = request.Name,
                UrlHandle = request.UrlHandle
            };

            await categoryRepository.CreateAsync(category);

            // Domain model to DTO
            var response = new CategoryDTO()
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };

            return Ok(response);
        }

        //Get: https://localhost:7025/api/Categories?query=.Net&sortBy=name&sortDirection=desc
        [HttpGet]
      
        public async Task<IActionResult> GetAllCategories([FromQuery] String? query,
            [FromQuery] string? sortBy,
            [FromQuery] string? sortDirection,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize)
        {
            var categories = await categoryRepository.GetAllAsync(query, sortBy, sortDirection, pageNumber, pageSize);
            // Map Domain Model to DTO
            var response = new List<CategoryDTO>();
            foreach(var category in categories)
            { 
            response.Add(new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            });
            
             }
            return Ok(response);
        }

        //Get: https://localhost:7025/api/Categories/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        
        public async Task<IActionResult> GetCategoryById([FromRoute]Guid id)
        {
          var existingCategory=  await categoryRepository.GetByIdAsync(id);

            if (existingCategory is null)
            {
                return NotFound();
            }

        var response = new CategoryDTO()
        {
            Id = existingCategory.Id,
            Name = existingCategory.Name,
            UrlHandle = existingCategory.UrlHandle
        };
            return Ok(response);
        }

        //Put: https://localhost:7025/api/Categories/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writter")]

        public async Task<IActionResult> EditCategory([FromRoute] Guid id, UpdateCategoryrequestDto request)
        {
            //Convert DTO to Domain Model
            var category = new Category()
            {
                Id = id,
                Name = request.Name,
                UrlHandle = request.UrlHandle
            };

            category= await categoryRepository.UpdateAsync(category);
            if (category is null) 
            {
                return NotFound();
            }

            //Convert Domain Model to DTO
            var response = new CategoryDTO()
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };

            return Ok(response);
        }

        //Delete: https://localhost:7025/api/Categories/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writter")]

        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
            var category=await categoryRepository.DeleteAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            //Convert Domain Model to DTO
            var response = new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };
            return Ok(response);
        }

        //GET:  https://localhost:7025/api/Categories/count
        [HttpGet]
        [Route("count")]

        public async Task<IActionResult> GetCategoriesTotal()
        {
            var count = await categoryRepository.GetTotalCount();
            return Ok(count);
        }


    }
}
