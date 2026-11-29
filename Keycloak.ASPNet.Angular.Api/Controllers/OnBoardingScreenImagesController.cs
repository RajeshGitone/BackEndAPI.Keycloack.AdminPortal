using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OnBoardingScreenImagesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OnBoardingScreenImagesController> _logger;
        private readonly IMapper _mapper;

        public OnBoardingScreenImagesController(IUnitOfWork unitOfWork, ILogger<OnBoardingScreenImagesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region OnBoardingScreenImage Operations

        // GET: api/onboardingscreenimages/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<OnBoardingScreenImages>> GetOnBoardingScreenImageById(int id)
        {
            _logger.LogInformation($"Getting onboarding screen image by ID: {id}");
            var onBoardingScreenImage = await _unitOfWork.OnBoardingScreenImagesServices.GetOnBoardingScreenImageByIdAsync(id);
            if (onBoardingScreenImage == null)
            {
                _logger.LogWarning($"Onboarding screen image with ID: {id} not found.");
                return NotFound(new { message = "Onboarding screen image not found." });
            }

            var onBoardingScreenImagesDto = _mapper.Map<OnBoardingScreenImages>(onBoardingScreenImage);
            return Ok(onBoardingScreenImagesDto);
        }

        // GET: api/onboardingscreenimages
        [HttpGet("All")]
        public async Task<ActionResult<IEnumerable<OnBoardingScreenImages>>> GetOnBoardingScreenImages(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching onboarding screen images with pagination and search options.");
            var onBoardingScreenImages = await _unitOfWork.OnBoardingScreenImagesServices.GetAllOnBoardingScreenImagesAsync(page, pageSize, searchTerm, filterCriteria);
            var totalOnBoardingScreenImageCount = await _unitOfWork.OnBoardingScreenImagesServices.GetTotalOnBoardingScreenImageCountAsync(searchTerm,filterCriteria);

            var onBoardingScreenImagesDtos = _mapper.Map<IEnumerable<OnBoardingScreenImages>>(onBoardingScreenImages);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalOnBoardingScreenImageCount,
                data = onBoardingScreenImagesDtos
            });
        }

        // POST: api/onboardingscreenimages
        [HttpPost]
        public async Task<ActionResult<OnBoardingScreenImages>> CreateOnBoardingScreenImage([FromBody] CreateOnBoardingScreenImagesDto onBoardingScreenImageDto)
        {
            _logger.LogInformation("Creating a new onboarding screen image.");

            if (onBoardingScreenImageDto == null)
            {
                _logger.LogError("Onboarding screen image cannot be null.");
                return BadRequest(new { message = "Onboarding screen image cannot be null." });
            }

            // Check if an onboarding screen image already exists with the same title
            var exists = await _unitOfWork.OnBoardingScreenImagesServices.CheckOnBoardingScreenImageExistsAsync(onBoardingScreenImageDto.Title);
            if (exists)
            {
                _logger.LogWarning("An onboarding screen image with the same title already exists.");
                return Conflict(new { message = "An onboarding screen image with the same title already exists." });
            }

            // Map the DTO to the entity
            var onBoardingScreenImageEntity = _mapper.Map<OnBoardingScreenImages>(onBoardingScreenImageDto);

            // Save the new onboarding screen image to the database
            await _unitOfWork.OnBoardingScreenImagesServices.CreateOnBoardingScreenImageAsync(onBoardingScreenImageEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Onboarding screen image created successfully with ID: {onBoardingScreenImageEntity.Id}");

            // Map the created entity back to a DTO for the response
            var createdOnBoardingScreenImageDto = _mapper.Map<OnBoardingScreenImages>(onBoardingScreenImageEntity);
            return CreatedAtAction(nameof(GetOnBoardingScreenImageById), new { id = onBoardingScreenImageEntity.Id }, createdOnBoardingScreenImageDto);
        }

        // PUT: api/onboardingscreenimages/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOnBoardingScreenImage(int id, [FromBody] UpdateOnBoardingScreenImagesDto onBoardingScreenImageDto)
        {
            _logger.LogInformation($"Updating onboarding screen image with ID: {id}");

            // Fetch existing onboarding screen image from the database
            var existingOnBoardingScreenImage = await _unitOfWork.OnBoardingScreenImagesServices.GetOnBoardingScreenImageByIdAsync(id);
            if (existingOnBoardingScreenImage == null)
            {
                _logger.LogWarning($"Onboarding screen image with ID: {id} not found.");
                return NotFound(new { message = "Onboarding screen image not found." });
            }

            // Check for duplicates (same title)
            var duplicateExists = await _unitOfWork.OnBoardingScreenImagesServices.CheckOnBoardingScreenImageExistsAsync(onBoardingScreenImageDto.Title);
            if (duplicateExists && existingOnBoardingScreenImage.Id != id) // Ignore the current record being updated
            {
                _logger.LogWarning("An onboarding screen image with the same title already exists.");
                return Conflict(new { message = "An onboarding screen image with the same title already exists." });
            }

            // Map the updated data to the existing onboarding screen image
            _mapper.Map(onBoardingScreenImageDto, existingOnBoardingScreenImage);

            // Ensure the primary key (Id) is not modified
            existingOnBoardingScreenImage.Id = id;

            await _unitOfWork.OnBoardingScreenImagesServices.UpdateOnBoardingScreenImageAsync(existingOnBoardingScreenImage);
            await _unitOfWork.SaveChangesAsync();

            var onBoardingScreenImageDtoResult = _mapper.Map<OnBoardingScreenImages>(existingOnBoardingScreenImage);
            return Ok(new { message = "Onboarding screen image updated successfully.", onBoardingScreenImageDto = onBoardingScreenImageDtoResult });
        }

        // DELETE: api/onboardingscreenimages/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOnBoardingScreenImage(int id)
        {
            _logger.LogInformation($"Deleting onboarding screen image with ID: {id}");

            var onBoardingScreenImage = await _unitOfWork.OnBoardingScreenImagesServices.GetOnBoardingScreenImageByIdAsync(id);
            if (onBoardingScreenImage == null)
            {
                _logger.LogWarning($"Onboarding screen image with ID: {id} not found.");
                return NotFound(new { message = "Onboarding screen image not found." });
            }

            await _unitOfWork.OnBoardingScreenImagesServices.DeleteOnBoardingScreenImageAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Onboarding screen image with ID: {id} deleted successfully.");
            return Ok(new { message = "Onboarding screen image deleted successfully." });
        }

        #endregion
    }
}
