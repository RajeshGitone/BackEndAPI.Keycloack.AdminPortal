using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BusinessHoursListRepository : IBusinessHoursListInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BusinessHoursListRepository> _logger;

        public BusinessHoursListRepository(ApplicationDBContext dbContext, ILogger<BusinessHoursListRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a BusinessHour by its UserId and DayOfWeek
        public async Task<BusinessHoursList?> GetBusinessHourByUserIdAndDayAsync(int? userId, string dayOfWeek)
        {
            return await _dbContext.Set<BusinessHoursList>()
                .FirstOrDefaultAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek);
        }

        // Get a paginated list of BusinessHours with optional filtering and sorting
        public async Task<IEnumerable<BusinessHoursList?>> GetAllBusinessHoursAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessHoursSortOption? sortOption = null)
        {
            var query = _dbContext.Set<BusinessHoursList>().AsQueryable();

            // Apply search filter (example: by FullName or CityName)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bh =>
                    bh.UserId.ToString().Contains(searchTerm) ||
                    bh.FullName.Contains(searchTerm) ||
                    bh.CityName.Contains(searchTerm) ||
                    bh.DayOfWeek.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bh =>
                    bh.UserId.ToString().Contains(filterCriteria) ||
                    bh.FullName.Contains(filterCriteria) ||
                    bh.CityName.Contains(filterCriteria) ||
                    bh.DayOfWeek.Contains(filterCriteria));
            }

            // Apply sorting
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
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all BusinessHours (no pagination)
        public async Task<IEnumerable<BusinessHoursList>> GetBusinessHoursAsync()
        {
            return await _dbContext.Set<BusinessHoursList>().ToListAsync();
        }

        // Get the total number of BusinessHours for pagination
        public async Task<int> GetTotalBusinessHoursCountAsync(string? searchTerm = null,string? filterCriteria = null)
        {

            var query = _dbContext.Set<BusinessHoursList>().AsQueryable();

            // Apply search filter (example: by FullName or CityName)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bh =>
                    bh.UserId.ToString().Contains(searchTerm) ||
                    bh.FullName.Contains(searchTerm) ||
                    bh.CityName.Contains(searchTerm) ||
                    bh.DayOfWeek.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bh =>
                    bh.UserId.ToString().Contains(filterCriteria) ||
                    bh.FullName.Contains(filterCriteria) ||
                    bh.CityName.Contains(filterCriteria) ||
                    bh.DayOfWeek.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        // Check if a BusinessHour exists for a specific user and day of the week
        public async Task<bool> CheckBusinessHourExistsAsync(int? userId, string dayOfWeek)
        {
            return await _dbContext.Set<BusinessHoursList>()
                .AnyAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek);
        }

        // Import BusinessHours from an Excel file
        public async Task<object> ImportBusinessHoursFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var businessHoursList = new List<BusinessHoursList>();
            var existingBusinessHours = new List<BusinessHoursList>();
            var newBusinessHours = new List<BusinessHoursList>();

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

                var existingBusiness = await _dbContext.Set<BusinessHoursList>()
                    .FirstOrDefaultAsync(bh => bh.UserId == userId && bh.DayOfWeek == dayOfWeek);

                if (existingBusiness != null)
                {
                    // Update existing record
                    existingBusiness.StartTime = startTime;
                    existingBusiness.EndTime = endTime;
                    existingBusiness.IsWorkingDay = isWorkingDay;

                    existingBusinessHours.Add(existingBusiness);
                }
                else
                {
                    var newBusiness = new BusinessHoursList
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
                await _dbContext.Set<BusinessHoursList>().AddRangeAsync(businessHoursList);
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

        // Export BusinessHours to an Excel file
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

            var businessHoursList = await _dbContext.Set<BusinessHoursList>().ToListAsync();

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
