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
    public class BusinessHoursRepository : IBusinessHoursInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BusinessHoursRepository> _logger;

        public BusinessHoursRepository(ApplicationDBContext dbContext, ILogger<BusinessHoursRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BusinessHours?> GetBusinessHourByIdAsync(long id)
        {
            //return await _dbContext.BusinessHours
            //    .Include(b => b.Users)  // Including Users for User details if needed
            //    .FirstOrDefaultAsync(bh => bh.Id == id);

            return await _dbContext.BusinessHours
                .Include(u => u.Users)
                .FirstOrDefaultAsync(bh => bh.Id == id);
        }

        public async Task<IEnumerable<BusinessHours?>> GetAllBusinessHoursAsync(
     int page,
     int pageSize,
     string? searchTerm = null,
     string? filterCriteria = null,
     BusinessHoursSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.BusinessHours
                .Include(u => u.Users)  // Include Users for UserName if needed
                .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bh =>
                    bh.DayOfWeek != null && bh.DayOfWeek.Contains(searchTerm) || // Search in DayOfWeek
                    bh.StartTime != null && bh.StartTime.Contains(searchTerm) || // Search in StartTime
                    bh.EndTime != null && bh.EndTime.Contains(searchTerm) || // Search in EndTime
                    bh.Users.FullName != null && bh.Users.FullName.Contains(searchTerm) ||
                    bh.UserId.ToString() != null && bh.UserId.ToString().Contains(searchTerm)
                );

                // Handle the UserId search separately, ensuring we can compare numbers
                //if (int.TryParse(searchTerm, out int userId))
                //{
                //    query = query.Where(bh => bh.UserId == userId); // Search in UserId
                //}
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bh =>
                                    bh.DayOfWeek != null && bh.DayOfWeek.Contains(filterCriteria) ||
                                    bh.StartTime != null && bh.StartTime.Contains(filterCriteria) ||
                                    bh.EndTime != null && bh.EndTime.Contains(filterCriteria) ||
                                    bh.Users.FullName != null && bh.Users.FullName.Contains(filterCriteria) ||
                                    bh.UserId.ToString() != null && bh.UserId.ToString().Contains(filterCriteria));
            }

            // Apply sorting based on BusinessHoursSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    BusinessHoursSortOption.DayOfWeekAsc => query.OrderBy(bh => bh.DayOfWeek),
                    BusinessHoursSortOption.DayOfWeekDesc => query.OrderByDescending(bh => bh.DayOfWeek),
                    BusinessHoursSortOption.StartTimeAsc => query.OrderBy(bh => bh.StartTime),
                    BusinessHoursSortOption.StartTimeDesc => query.OrderByDescending(bh => bh.StartTime),
                    BusinessHoursSortOption.EndTimeAsc => query.OrderBy(bh => bh.EndTime),
                    BusinessHoursSortOption.EndTimeDesc => query.OrderByDescending(bh => bh.EndTime),
                    BusinessHoursSortOption.UserIdAsc => query.OrderBy(bh => bh.UserId),
                    BusinessHoursSortOption.UserIdDesc => query.OrderByDescending(bh => bh.UserId),
                    BusinessHoursSortOption.CreatedDateTimeAsc => query.OrderBy(bh => bh.CreatedDateTime),
                    BusinessHoursSortOption.CreatedDateTimeDesc => query.OrderByDescending(bh => bh.CreatedDateTime),
                    BusinessHoursSortOption.UpdatedDateTimeAsc => query.OrderBy(bh => bh.UpdatedDateTime),
                    BusinessHoursSortOption.UpdatedDateTimeDesc => query.OrderByDescending(bh => bh.UpdatedDateTime),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }



        public async Task<IEnumerable<BusinessHours?>> GetBusinessHoursAsync()
        {
            return await _dbContext.BusinessHours
                .Include(b => b.Users)  // Including Users for UserName
                .ToListAsync();
        }

        public async Task<int> GetTotalBusinessHoursCountAsync(string? searchTerm = null,string? filterCriteria = null)
        {
            var query = _dbContext.BusinessHours
                .Include(u => u.Users)  // Include Users for UserName if needed
                .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bh =>
                    bh.DayOfWeek != null && bh.DayOfWeek.Contains(searchTerm) || // Search in DayOfWeek
                    bh.StartTime != null && bh.StartTime.Contains(searchTerm) || // Search in StartTime
                    bh.EndTime != null && bh.EndTime.Contains(searchTerm) || // Search in EndTime
                    bh.Users.FullName != null && bh.Users.FullName.Contains(searchTerm) ||
                    bh.UserId.ToString() != null && bh.UserId.ToString().Contains(searchTerm)
                );

                // Handle the UserId search separately, ensuring we can compare numbers
                //if (int.TryParse(searchTerm, out int userId))
                //{
                //    query = query.Where(bh => bh.UserId == userId); // Search in UserId
                //}
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bh =>
                                    bh.DayOfWeek != null && bh.DayOfWeek.Contains(filterCriteria) ||
                                    bh.StartTime != null && bh.StartTime.Contains(filterCriteria) ||
                                    bh.EndTime != null && bh.EndTime.Contains(filterCriteria) ||
                                    bh.Users.FullName != null && bh.Users.FullName.Contains(filterCriteria) ||
                                    bh.UserId.ToString() != null && bh.UserId.ToString().Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        //public async Task<bool> CheckBusinessHourExistsAsync(int userId, string dayOfWeek)
        //{
        //    return await _dbContext.BusinessHours
        //        .AnyAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek);
        //}

        public async Task<bool> CheckBusinessHourExistsAsync(int? userId, string? dayOfWeek, long? excludeId = null)
        {
            // Check if a BusinessHour with the same UserId and DayOfWeek exists, excluding the provided Id
            return await _dbContext.BusinessHours
                .AnyAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek && bh.Id != excludeId);
        }
    

    public async Task<BusinessHours?> CreateBusinessHourAsync(BusinessHours businessHours)
        {
            // Validate if CreatedDateTime is not null and falls within the valid range
            if (businessHours.CreatedDateTime.HasValue)
            {
                if (businessHours.CreatedDateTime < new DateTime(1753, 1, 1) || businessHours.CreatedDateTime > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException(nameof(businessHours.CreatedDateTime), "The datetime value is out of range.");
                }
            }
            else
            {
                // Handle the case when CreatedDateTime is null (set current date if necessary)
                businessHours.CreatedDateTime = DateTime.Now;
            }

            // Add the BusinessHours to the database context
            _dbContext.BusinessHours.Add(businessHours);

            // Save changes asynchronously
            await _dbContext.SaveChangesAsync();

            // Return the created BusinessHours
            return businessHours;
        }

        public async Task UpdateBusinessHourAsync(BusinessHours businessHours)
        {
            var existingBusinessHours = await _dbContext.BusinessHours.FindAsync(businessHours.Id);
            if (existingBusinessHours == null)
            {
                throw new KeyNotFoundException("BusinessHours not found.");
            }

            // Update fields
            existingBusinessHours.UserId = businessHours.UserId;
            existingBusinessHours.DayOfWeek = businessHours.DayOfWeek;
            existingBusinessHours.StartTime = businessHours.StartTime;
            existingBusinessHours.EndTime = businessHours.EndTime;
            existingBusinessHours.IsWorkingDay = businessHours.IsWorkingDay;
            existingBusinessHours.CreatedDateTime = businessHours.CreatedDateTime;
            existingBusinessHours.UpdatedDateTime = businessHours.UpdatedDateTime;

            _dbContext.BusinessHours.Update(existingBusinessHours);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteBusinessHourAsync(long id)
        {
            var businessHours = await _dbContext.BusinessHours.FindAsync(id);
            if (businessHours == null)
            {
                throw new KeyNotFoundException("BusinessHours not found.");
            }

            _dbContext.BusinessHours.Remove(businessHours);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportBusinessHoursFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var businessHoursList = new List<BusinessHours>();
            var existingBusinessHours = new List<BusinessHours>();
            var newBusinessHours = new List<BusinessHours>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var userId = int.TryParse(worksheet.Cells[row, 1].Text, out var userIdVal) ? userIdVal : 0;
                var dayOfWeek = worksheet.Cells[row, 2].Text;
                var startTime = worksheet.Cells[row, 3].Text;
                var endTime = worksheet.Cells[row, 4].Text;
                var isWorkingDay = bool.TryParse(worksheet.Cells[row, 5].Text, out var isWorkingDayVal) ? isWorkingDayVal : true;

                var existingBusiness = await _dbContext.BusinessHours
                    .FirstOrDefaultAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek);

                if (existingBusiness != null)
                {
                    existingBusiness.StartTime = startTime;
                    existingBusiness.EndTime = endTime;
                    existingBusiness.IsWorkingDay = isWorkingDay;

                    existingBusinessHours.Add(existingBusiness);
                }
                else
                {
                    var newBusiness = new BusinessHours
                    {
                        UserId = userId,
                        DayOfWeek = dayOfWeek,
                        StartTime = startTime,
                        EndTime = endTime,
                        IsWorkingDay = isWorkingDay
                    };

                    businessHoursList.Add(newBusiness);
                    newBusinessHours.Add(newBusiness);
                }
            }

            if (businessHoursList.Any())
            {
                await _dbContext.BusinessHours.AddRangeAsync(businessHoursList);
                await _dbContext.SaveChangesAsync();
            }

            if (existingBusinessHours.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "BusinessHours imported successfully.",
                newRecords = newBusinessHours.Count,
                existingRecords = existingBusinessHours.Count,
                newBusinessDays = newBusinessHours.Select(bh => bh.DayOfWeek).ToList(),
                existingBusinessDays = existingBusinessHours.Select(bh => bh.DayOfWeek).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportBusinessHoursToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("BusinessHours");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "UserId";
            worksheet.Cells[1, 2].Value = "DayOfWeek";
            worksheet.Cells[1, 3].Value = "StartTime";
            worksheet.Cells[1, 4].Value = "EndTime";
            worksheet.Cells[1, 5].Value = "IsWorkingDay";

            var businessHoursList = await _dbContext.BusinessHours.ToListAsync();

            for (int i = 0; i < businessHoursList.Count; i++)
            {
                var bh = businessHoursList[i];

                worksheet.Cells[i + 2, 1].Value = bh.UserId;
                worksheet.Cells[i + 2, 2].Value = bh.DayOfWeek;
                worksheet.Cells[i + 2, 3].Value = bh.StartTime;
                worksheet.Cells[i + 2, 4].Value = bh.EndTime;
                worksheet.Cells[i + 2, 5].Value = bh.IsWorkingDay;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
