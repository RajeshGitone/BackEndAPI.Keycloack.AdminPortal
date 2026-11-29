using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RequestInstructionsRepository : IRequestInstructionsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RequestInstructionsRepository> _logger;

        public RequestInstructionsRepository(ApplicationDBContext dbContext, ILogger<RequestInstructionsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<RequestInstructions?> GetRequestInstructionByIdAsync(int id)
        {
            return await _dbContext.RequestInstructions
                .Include(c => c.City) // Include City if needed for CityName
                .FirstOrDefaultAsync(ri => ri.Id == id);
        }

        public async Task<IEnumerable<RequestInstructions>> GetAllRequestInstructionsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestInstructionsSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.RequestInstructions
                .Include(c => c.City) // Include City if needed for CityName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ri =>
                                    ri.Description.Contains(searchTerm) || 
                                    ri.Ar_Description.Contains(searchTerm) ||
                                    ri.IsActive.ToString().Contains(searchTerm) ||
                                    ri.City.CityName.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ri =>
                                    ri.Description.Contains(filterCriteria) ||
                                    ri.Ar_Description.Contains(filterCriteria) ||
                                    ri.IsActive.ToString().Contains(filterCriteria) ||
                                    ri.City.CityName.Contains(filterCriteria));
            }

            // Apply sorting based on RequestInstructionsSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RequestInstructionsSortOption.DescriptionAsc => query.OrderBy(ri => ri.Description),
                    RequestInstructionsSortOption.DescriptionDesc => query.OrderByDescending(ri => ri.Description),
                    RequestInstructionsSortOption.CreatedDateTimeAsc => query.OrderBy(ri => ri.CreatedDateTime),
                    RequestInstructionsSortOption.CreatedDateTimeDesc => query.OrderByDescending(ri => ri.CreatedDateTime),
                    RequestInstructionsSortOption.IsActiveAsc => query.OrderBy(ri => ri.IsActive),
                    RequestInstructionsSortOption.IsActiveDesc => query.OrderByDescending(ri => ri.IsActive),
                    RequestInstructionsSortOption.CityIdAsc => query.OrderBy(ri => ri.CityId),
                    RequestInstructionsSortOption.CityIdDesc => query.OrderByDescending(ri => ri.CityId),

                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<RequestInstructions>> GetRequestInstructionsAsync()
        {
            return await _dbContext.RequestInstructions
                .Include(c => c.City)  // Including City for CityName
                .ToListAsync();
        }

        public async Task<int> GetTotalRequestInstructionCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.RequestInstructions
                .Include(c => c.City) // Include City if needed for CityName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ri =>
                                    ri.Description.Contains(searchTerm) ||
                                    ri.Ar_Description.Contains(searchTerm) ||
                                    ri.IsActive.ToString().Contains(searchTerm) ||
                                    ri.City.CityName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ri =>
                                    ri.Description.Contains(filterCriteria) ||
                                    ri.Ar_Description.Contains(filterCriteria) ||
                                    ri.IsActive.ToString().Contains(filterCriteria) ||
                                    ri.City.CityName.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<bool> CheckRequestInstructionExistsAsync(string? description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.RequestInstructions
                .AnyAsync(ri => ri.Description == description);
        }

        public async Task<RequestInstructions> CreateRequestInstructionAsync(RequestInstructions requestInstruction)
        {
            // Validate CreatedDateTime
            if (requestInstruction.CreatedDateTime.HasValue)
            {
                if (requestInstruction.CreatedDateTime < new DateTime(1753, 1, 1) || requestInstruction.CreatedDateTime > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException(nameof(requestInstruction.CreatedDateTime), "The datetime value is out of range.");
                }
            }
            else
            {
                // Set default CreatedDateTime if null
                requestInstruction.CreatedDateTime = DateTime.Now;
            }

            _dbContext.RequestInstructions.Add(requestInstruction);
            await _dbContext.SaveChangesAsync();
            return requestInstruction;
        }

        public async Task UpdateRequestInstructionAsync(RequestInstructions requestInstruction)
        {
            var existingRequestInstruction = await _dbContext.RequestInstructions.FindAsync(requestInstruction.Id);
            if (existingRequestInstruction == null)
            {
                throw new KeyNotFoundException("RequestInstruction not found.");
            }

            // Update fields
            existingRequestInstruction.Description = requestInstruction.Description;
            existingRequestInstruction.Ar_Description = requestInstruction.Ar_Description;
            existingRequestInstruction.IsActive = requestInstruction.IsActive;
            existingRequestInstruction.CityId = requestInstruction.CityId;
            existingRequestInstruction.Img_Path = requestInstruction.Img_Path;
            existingRequestInstruction.CreatedDateTime = requestInstruction.CreatedDateTime;
            existingRequestInstruction.CreatedBy = requestInstruction.CreatedBy;
            existingRequestInstruction.UpdatedDateTime = DateTime.Now;
            existingRequestInstruction.UpdatedBy = requestInstruction.UpdatedBy;

            _dbContext.RequestInstructions.Update(existingRequestInstruction);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteRequestInstructionAsync(int id)
        {
            var requestInstruction = await _dbContext.RequestInstructions.FindAsync(id);
            if (requestInstruction == null)
            {
                throw new KeyNotFoundException("RequestInstruction not found.");
            }

            _dbContext.RequestInstructions.Remove(requestInstruction);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportRequestInstructionsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var requestInstructions = new List<RequestInstructions>();
            var existingRequestInstructions = new List<RequestInstructions>();
            var newRequestInstructions = new List<RequestInstructions>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var description = worksheet.Cells[row, 1].Text;
                var arDescription = worksheet.Cells[row, 2].Text;
                var isActive = bool.TryParse(worksheet.Cells[row, 3].Text, out var isActiveVal) ? isActiveVal : true;
                var cityId = int.TryParse(worksheet.Cells[row, 4].Text, out var cityIdVal) ? cityIdVal : 0;

                var existingRequestInstruction = await _dbContext.RequestInstructions
                    .FirstOrDefaultAsync(ri => ri.Description == description);

                if (existingRequestInstruction != null)
                {
                    existingRequestInstruction.Description = description;
                    existingRequestInstruction.Ar_Description = arDescription;
                    existingRequestInstruction.IsActive = isActive;
                    existingRequestInstruction.CityId = cityId;

                    existingRequestInstructions.Add(existingRequestInstruction);
                }
                else
                {
                    var newRequestInstruction = new RequestInstructions
                    {
                        Description = description,
                        Ar_Description = arDescription,
                        IsActive = isActive,
                        CityId = cityId
                    };

                    requestInstructions.Add(newRequestInstruction);
                    newRequestInstructions.Add(newRequestInstruction);
                }
            }

            if (requestInstructions.Any())
            {
                await _dbContext.RequestInstructions.AddRangeAsync(requestInstructions);
                await _dbContext.SaveChangesAsync();
            }

            if (existingRequestInstructions.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "RequestInstructions imported successfully.",
                newRecords = newRequestInstructions.Count,
                existingRecords = existingRequestInstructions.Count,
                newDescriptions = newRequestInstructions.Select(ri => ri.Description).ToList(),
                existingDescriptions = existingRequestInstructions.Select(ri => ri.Description).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportRequestInstructionsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RequestInstructions");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "Arabic Description";
            worksheet.Cells[1, 3].Value = "IsActive";
            worksheet.Cells[1, 4].Value = "CityId";

            var requestInstructions = await _dbContext.RequestInstructions.ToListAsync();

            for (int i = 0; i < requestInstructions.Count; i++)
            {
                var ri = requestInstructions[i];

                worksheet.Cells[i + 2, 1].Value = ri.Description;
                worksheet.Cells[i + 2, 2].Value = ri.Ar_Description;
                worksheet.Cells[i + 2, 3].Value = ri.IsActive;
                worksheet.Cells[i + 2, 4].Value = ri.CityId;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
