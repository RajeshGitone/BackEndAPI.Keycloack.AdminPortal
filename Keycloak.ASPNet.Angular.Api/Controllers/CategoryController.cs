using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.DTOs.CategoryPointsDTO;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoryController> _logger;
        private readonly IMapper _mapper;

        public CategoryController(IUnitOfWork unitOfWork, ILogger<CategoryController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region Category Operations

        // GET: api/common/category/{id}
        [HttpGet("category/{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            _logger.LogInformation($"Getting category by ID: {id}");
            var category = await _unitOfWork.CategoryServices.GetCategoryByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning($"Category with ID: {id} not found.");
                return NotFound(new { message = "Category not found." });
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // GET: api/common/category/cityId and zoneId
        [HttpGet("categoryByCityAndZone")]
        public async Task<ActionResult<CategoryDto>> GetCategoryByCityAndZoneIdAsync(int cityId,int zoneId)
        {
            _logger.LogInformation($"Getting category by ID: {cityId}",$" {zoneId}");
            var category = await _unitOfWork.CategoryServices.GetCategoryByCityAndZoneIdAsync(cityId, zoneId);
            if (category == null)
            {
                _logger.LogWarning($"Category not found.");
                return NotFound(new { message = "Category not found." });
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // GET: api/common/categories
        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            CategorySortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching categories with pagination, search, and sort options.");
            var categories = await _unitOfWork.CategoryServices.GetAllCategoriesAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCategoryCount = await _unitOfWork.CategoryServices.GetTotalCategoryCountAsync(searchTerm,filterCriteria);

            var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCategoryCount,
                data = categoryDtos
            });
        }

        // GET: api/common/categories (no pagination)
        [HttpGet("Categories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            _logger.LogInformation("Fetching categories.");
            var categories = await _unitOfWork.CategoryServices.GetCategoriesAsync();
            var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

            return Ok(new
            {
                data = categoryDtos
            });
        }

        // POST: api/common/category
        [HttpPost("category")]
        public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryDto category)
        {
            _logger.LogInformation("Creating a new category.");

            if (category == null)
            {
                _logger.LogError("Category cannot be null.");
                return BadRequest(new { message = "Category cannot be null." });
            }

            // Check if a category already exists with the same name, city, and zone
            var exists = await _unitOfWork.CategoryServices.CheckCategoryExistsAsync( category.CityId, category.ZoneId);
            if (exists)
            {
                _logger.LogWarning("A category with the same name already exists.");
                return Conflict(new { message = "A category with the same name already exists." });
            }

            var categoryEntity = _mapper.Map<Categories>(category);

            await _unitOfWork.CategoryServices.CreateCategoryAsync(categoryEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Category created successfully with ID: {categoryEntity.CatId}");

            var categoryDto = _mapper.Map<CategoryDto>(categoryEntity);
            return CreatedAtAction(nameof(GetCategoryById), new { id = categoryEntity.CatId }, categoryDto);
        }

        // PUT: api/common/category/{id}
        [HttpPut("category/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto category)
        {
            _logger.LogInformation($"Updating category with ID: {id}");

            // Fetch existing category from the database
            var existingCategory = await _unitOfWork.CategoryServices.GetCategoryByIdAsync(id);
            if (existingCategory == null)
            {
                _logger.LogWarning($"Category with ID: {id} not found.");
                return NotFound(new { message = "Category not found." });
            }

            // Map the updated data to the existing category
            _mapper.Map(category, existingCategory);

            await _unitOfWork.CategoryServices.UpdateCategoryAsync(existingCategory);
            await _unitOfWork.SaveChangesAsync();

            var categoryDto = _mapper.Map<CategoryDto>(existingCategory);
            return Ok(new { message = "Category updated successfully.", categoryDto });
        }

        // DELETE: api/common/category/{id}
        [HttpDelete("category/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            _logger.LogInformation($"Deleting category with ID: {id}");
            var category = await _unitOfWork.CategoryServices.GetCategoryByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning($"Category with ID: {id} not found.");
                return NotFound(new { message = "Category not found." });
            }

            await _unitOfWork.CategoryServices.DeleteCategoryAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Category with ID: {id} deleted successfully.");
            return Ok(new { message = "Category deleted successfully." });
        }

        // POST: api/common/category/import
        [HttpPost("category/import")]
        public async Task<IActionResult> ImportCategories(IFormFile file)
        {
            _logger.LogInformation("Importing categories from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.CategoryServices.ImportCategoriesFromExcelAsync(file);

                // Save any changes after importing categories
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("Categories imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing categories: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing categories.", details = ex.Message });
            }
        }

        // GET: api/common/category/export
        [HttpGet("category/export")]
        public async Task<IActionResult> ExportCategories()
        {
            _logger.LogInformation("Exporting categories to Excel file.");
            var fileContent = await _unitOfWork.CategoryServices.ExportCategoriesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Categories.xlsx");
        }

        #endregion


        #region CategoryPoints Operations

        // GET: api/common/categorypoint/{id}
        [HttpGet("categorypoint/{id}")]
        public async Task<ActionResult<CategoryPointsDto>> GetCategoryPointById(int id)
        {
            _logger.LogInformation($"Getting CategoryPoint by ID: {id}");
            var categoryPoint = await _unitOfWork.CategoryPointsServices.GetCategoryPointByIdAsync(id);
            if (categoryPoint == null)
            {
                _logger.LogWarning($"CategoryPoint with ID: {id} not found.");
                return NotFound(new { message = "CategoryPoint not found." });
            }

            var categoryPointDto = _mapper.Map<CategoryPointsDto>(categoryPoint);
            return Ok(categoryPointDto);
        }


        // GET: api/common/categorypoints
        [HttpGet("GetAllCategoryPoints")]
        public async Task<ActionResult<IEnumerable<CategoryPointsDto>>> GetAllCategoryPoints(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            CategoryPointsSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching CategoryPoints with pagination, search, and sort options.");
            var categoryPoints = await _unitOfWork.CategoryPointsServices.GetAllCategoryPointsAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCategoryPointCount = await _unitOfWork.CategoryPointsServices.GetTotalCategoryPointCountAsync(searchTerm,filterCriteria);

            var categoryPointDtos = _mapper.Map<IEnumerable<CategoryPointsDto>>(categoryPoints);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCategoryPointCount,
                data = categoryPointDtos
            });
        }

        // GET: api/common/categorypoints/all
        [HttpGet("GetCategoryPoints")]
        public async Task<ActionResult<IEnumerable<CategoryPointsDto>>> GetCategoryPointsAsync()
        {
            _logger.LogInformation("Fetching all CategoryPoints.");
            var categoryPoints = await _unitOfWork.CategoryPointsServices.GetCategoryPointsAsync();
            var categoryPointDtos = _mapper.Map<IEnumerable<CategoryPointsDto>>(categoryPoints);

            return Ok(new
            {
                data = categoryPointDtos
            });
        }
        // POST: api/common/categorypoint
        [HttpPost("CreateCategoryPoint")]
        public async Task<ActionResult<CategoryPointsDto>> CreateCategoryPoint([FromBody] CreateCategoryPointsDto categoryPoint)
        {
            _logger.LogInformation("Creating a new CategoryPoint.");

            // Check if the incoming DTO is null
            if (categoryPoint == null)
            {
                _logger.LogError("CategoryPoint cannot be null.");
                return BadRequest(new { message = "CategoryPoint cannot be null." });
            }

            try
            {
                // Log that we're starting the check for an existing CategoryPoint
                _logger.LogInformation($"Checking if a CategoryPoint with the same category '{categoryPoint.Category}' exists.");

                // Check if a CategoryPoint already exists with the same category name
                var exists = await _unitOfWork.CategoryPointsServices.CheckCategoryPointExistsAsync(
                     categoryPoint.Category,
             categoryPoint.ZoneId,
             categoryPoint.CityId,
             categoryPoint.CatId,
             categoryPoint.MaterialType,
             categoryPoint.RequestType,
             categoryPoint.UserType
                    );
                if (exists)
                {
                    _logger.LogWarning("A CategoryPoint with the same category name already exists.");
                    return Conflict(new { message = "A CategoryPoint with the same category name already exists." });
                }

                // Map the DTO to the entity
                _logger.LogInformation("Mapping CreateCategoryPointsDto to CategoryPoints entity.");
                var categoryPointEntity = _mapper.Map<CategoryPoints>(categoryPoint);

                // Log before calling the service to create the category point
                _logger.LogInformation("Calling CreateCategoryPointAsync to save the new CategoryPoint.");

                // Create the CategoryPoint in the database
                await _unitOfWork.CategoryPointsServices.CreateCategoryPointAsync(categoryPointEntity);

                // Save changes to the database
                _logger.LogInformation("Saving changes to the database.");
                await _unitOfWork.SaveChangesAsync();

                // Log successful creation
                _logger.LogInformation($"CategoryPoint created successfully with ID: {categoryPointEntity.PointId}");

                // Map the created entity to a DTO to return in the response
                var categoryPointDto = _mapper.Map<CategoryPointsDto>(categoryPointEntity);

                // Return the newly created CategoryPoint with a 201 status
                return CreatedAtAction(nameof(GetCategoryPointById), new { id = categoryPointEntity.PointId }, categoryPointDto);
            }
            catch (Exception ex)
            {
                // Log any exception that occurs
                _logger.LogError($"An error occurred while creating CategoryPoint: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }

                // Return a 500 status code indicating a server error
                return StatusCode(500, new { message = "An error occurred while creating the CategoryPoint.", details = ex.Message });
            }
        }

        // PUT: api/common/categorypoint/{id}
        [HttpPut("UpdateCategoryPoint/{id}")]
        public async Task<IActionResult> UpdateCategoryPoint(int id, [FromBody] UpdateCategoryPointsDto categoryPoint)
        {
            _logger.LogInformation($"Updating CategoryPoint with ID: {id}");

            // Fetch existing CategoryPoint from the database
            var existingCategoryPoint = await _unitOfWork.CategoryPointsServices.GetCategoryPointByIdAsync(id);
            if (existingCategoryPoint == null)
            {
                _logger.LogWarning($"CategoryPoint with ID: {id} not found.");
                return NotFound(new { message = "CategoryPoint not found." });
            }

            // Map the updated data to the existing CategoryPoint
            _mapper.Map(categoryPoint, existingCategoryPoint);

            // Handle nullable file parameter explicitly
            //if (categoryPointImage != null)
            //{
            //    _logger.LogInformation("Updating CategoryPoint with new image.");
            //}
            //else
            //{
            //    _logger.LogWarning("CategoryPoint image is null. No image to update.");
            //}

            // Pass the updated CategoryPoint to the service
            await _unitOfWork.CategoryPointsServices.UpdateCategoryPointAsync(existingCategoryPoint);
            await _unitOfWork.SaveChangesAsync();

            var categoryPointDto = _mapper.Map<CategoryPointsDto>(existingCategoryPoint);
            return Ok(new { message = "CategoryPoint updated successfully.", categoryPointDto });
        }

        // DELETE: api/common/categorypoint/{id}
        [HttpDelete("DeleteCategoryPoint/{id}")]
        public async Task<IActionResult> DeleteCategoryPoint(int id)
        {
            _logger.LogInformation($"Deleting CategoryPoint with ID: {id}");
            var categoryPoint = await _unitOfWork.CategoryPointsServices.GetCategoryPointByIdAsync(id);
            if (categoryPoint == null)
            {
                _logger.LogWarning($"CategoryPoint with ID: {id} not found.");
                return NotFound(new { message = "CategoryPoint not found." });
            }

            await _unitOfWork.CategoryPointsServices.DeleteCategoryPointAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"CategoryPoint with ID: {id} deleted successfully.");
            return Ok(new { message = "CategoryPoint deleted successfully." });
        }

        // POST: api/common/categorypoint/import
        [HttpPost("ImportCategoryPoints/import")]
        public async Task<IActionResult> ImportCategoryPoints(IFormFile file)
        {
            _logger.LogInformation("Importing CategoryPoints from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.CategoryPointsServices.ImportCategoryPointsFromExcelAsync(file);

                // Save any changes after importing CategoryPoints
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("CategoryPoints imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing CategoryPoints: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing CategoryPoints.", details = ex.Message });
            }
        }

        // GET: api/common/categorypoint/export
        [HttpGet("ExportCategoryPoints/export")]
        public async Task<IActionResult> ExportCategoryPoints()
        {
            _logger.LogInformation("Exporting CategoryPoints to Excel file.");
            var fileContent = await _unitOfWork.CategoryPointsServices.ExportCategoryPointsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CategoryPoints.xlsx");
        }

        #endregion

    }
}
