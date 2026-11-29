using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForceUpdateVersionController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public ForceUpdateVersionController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        // Get all ForceUpdateVersion
        [HttpGet("SelectAllForceUpdateVersions")]
        public async Task<ActionResult> GetPaginatedForceUpdateVersions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 15,
            [FromQuery] string? searchTerm = null,  // Optional search term for global search
            [FromQuery] string? filterCriteria = null, // Optional filter criteria (e.g., filter by AndroidVersion, IsActive, etc.)
            [FromQuery] string? sortField = null, // Optional field to sort by
            [FromQuery] string? sortOrder = "asc" // Optional sorting order (asc or desc)
        )
        {
            try
            {
                // Build the base query for ForceUpdateVersion
                var query = _dbContext.ForceUpdateVersion.AsQueryable();

                // Apply global search if a searchTerm is provided
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(fuv =>
                        fuv.AndroidVersion.Contains(searchTerm) ||
                        fuv.IosVersion.Contains(searchTerm) ||
                        fuv.AndroidBuildNumber.Contains(searchTerm) ||
                        fuv.IosBuildNumber.Contains(searchTerm) ||
                        fuv.AppStoreURL.Contains(searchTerm) ||
                        fuv.PlaystoreURL.Contains(searchTerm) ||
                        fuv.AndroidBuildNumberOptional.Contains(searchTerm) ||
                        fuv.AndroidVersionOptional.Contains(searchTerm) ||
                        fuv.IosBuildNumberOptional.Contains(searchTerm) ||
                        fuv.IosVersionOptional.Contains(searchTerm)
                    );
                }

                // Apply specific filter criteria if provided (e.g., filter by VersionId, IsActive, etc.)
                if (!string.IsNullOrEmpty(filterCriteria))
                {
                    query = query.Where(fuv =>
                        fuv.AndroidVersion.Contains(filterCriteria) ||
                        fuv.IosVersion.Contains(filterCriteria) ||
                        fuv.AndroidBuildNumber.Contains(filterCriteria) ||
                        fuv.IosBuildNumber.Contains(filterCriteria) ||
                        fuv.AppStoreURL.Contains(filterCriteria) ||
                        fuv.PlaystoreURL.Contains(filterCriteria) ||
                        fuv.AndroidBuildNumberOptional.Contains(filterCriteria) ||
                        fuv.AndroidVersionOptional.Contains(filterCriteria) ||
                        fuv.IosBuildNumberOptional.Contains(filterCriteria) ||
                        fuv.IosVersionOptional.Contains(filterCriteria)
                    );
                    // Customize the filter logic as needed for other fields like `IsActive`, `VersionId`, etc.
                }

                // Apply sorting if sortField and sortOrder are provided
                if (!string.IsNullOrEmpty(sortField))
                {
                    query = ApplySorting(query, sortField, sortOrder);
                }

                // Total records count after applying filters
                var totalRecords = await query.CountAsync();

                // Fetch paginated records after applying filters and sorting
                var forceUpdateVersions = await query
                    .Skip((page - 1) * pageSize) // Skip records for pagination
                    .Take(pageSize) // Limit the number of records based on page size
                    .ToListAsync();

                // Return paginated response
                return Ok(new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Data = forceUpdateVersions
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private IQueryable<ForceUpdateVersion> ApplySorting(IQueryable<ForceUpdateVersion> query, string? sortField, string? sortOrder)
        {
            if (string.IsNullOrEmpty(sortField))
            {
                return query.OrderBy(fuv => fuv.VersionId); // Default sorting by VersionId if no sortField is provided
            }

            // Determine sorting order (ascending or descending)
            var isAscending = sortOrder?.ToLower() == "asc";

            // Apply dynamic sorting
            switch (sortField.ToLower())
            {
                case "androidversion":
                    query = isAscending ? query.OrderBy(fuv => fuv.AndroidVersion) : query.OrderByDescending(fuv => fuv.AndroidVersion);
                    break;
                case "iosversion":
                    query = isAscending ? query.OrderBy(fuv => fuv.IosVersion) : query.OrderByDescending(fuv => fuv.IosVersion);
                    break;
                case "isactive":
                    query = isAscending ? query.OrderBy(fuv => fuv.IsActive) : query.OrderByDescending(fuv => fuv.IsActive);
                    break;
                case "createddate":
                    query = isAscending ? query.OrderBy(fuv => fuv.CreatedDate) : query.OrderByDescending(fuv => fuv.CreatedDate);
                    break;
                case "releaseDate":
                    query = isAscending ? query.OrderBy(fuv => fuv.ReleaseDate) : query.OrderByDescending(fuv => fuv.ReleaseDate);
                    break;
                default:
                    query = isAscending ? query.OrderBy(fuv => fuv.VersionId) : query.OrderByDescending(fuv => fuv.VersionId); // Default sorting by VersionId
                    break;
            }

            return query;
        }


        // Create a new ForceUpdateVersion
        [HttpPost("CreateForceUpdateVersion")]
        public ActionResult<ForceUpdateVersion> Create([FromBody] ForceUpdateVersion forceupdate)
        {
            if (forceupdate == null)
            {
                return BadRequest("ForceUpdateVersion object is null.");
            }

            _dbContext.ForceUpdateVersion.Add(forceupdate);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = forceupdate.VersionId }, forceupdate);
        }

        // Get a ForceUpdateVersion by ID
        [HttpGet("SelectForceUpdateVersion{id}")]
        public ActionResult<ForceUpdateVersion> GetById(int id)
        {
            var forceupdate = _dbContext.ForceUpdateVersion.Find(id);

            if (forceupdate == null)
            {
                return NotFound();
            }

            return Ok(forceupdate);
        }

        // Update an existing ForceUpdateVersion
        [HttpPut("UpdateForceUpdateVersion{id}")]
        public ActionResult Update(int id, [FromBody] ForceUpdateVersion forceupdate)
        {
            if (id != forceupdate.VersionId)
            {
                return BadRequest("ForceUpdateVersion ID mismatch.");
            }

            var existingforceupdate = _dbContext.ForceUpdateVersion.Find(id);

            if (existingforceupdate == null)
            {
                return NotFound();
            }

            existingforceupdate.AndroidVersion = forceupdate.AndroidVersion;
            existingforceupdate.IosVersion = forceupdate.IosVersion;
            existingforceupdate.AndroidBuildNumber = forceupdate.AndroidBuildNumber;
            existingforceupdate.IosBuildNumber = forceupdate.IosBuildNumber;
            existingforceupdate.IsActive = forceupdate.IsActive;
            existingforceupdate.CreatedBy = forceupdate.CreatedBy;
            existingforceupdate.CreatedDate = forceupdate.CreatedDate;
            existingforceupdate.ModifiedBy = forceupdate.ModifiedBy;
            existingforceupdate.ModifiedDate = forceupdate.ModifiedDate;
            existingforceupdate.AppStoreURL = forceupdate.AppStoreURL;
            existingforceupdate.PlaystoreURL = forceupdate.PlaystoreURL;
            existingforceupdate.ReleaseDate = forceupdate.ReleaseDate;


            // Update other properties as needed

            _dbContext.ForceUpdateVersion.Update(existingforceupdate);
            _dbContext.SaveChanges();

            return NoContent();
        }

        // Delete a ForceUpdateVersion by ID
        [HttpDelete("DeleteForceUpdateVersion{id}")]
        public ActionResult Delete(int id)
        {
            var forceupdate = _dbContext.ForceUpdateVersion.Find(id);

            if (forceupdate == null)
            {
                return NotFound();
            }

            _dbContext.ForceUpdateVersion.Remove(forceupdate);
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}