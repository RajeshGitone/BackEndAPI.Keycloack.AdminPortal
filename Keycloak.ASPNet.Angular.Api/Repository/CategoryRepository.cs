using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Microsoft.IdentityModel.Tokens;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class CategoryRepository : ICategoriesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<CategoryRepository> _logger; // Logger for debugging

        // Injecting dependencies via constructor
        public CategoryRepository(ApplicationDBContext dbContext, ILogger<CategoryRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a Category by its ID
        public async Task<Categories?> GetCategoryByIdAsync(int categoryId)
        {
            return await _dbContext.Categories
                .Include(c => c.City) // Include related City if necessary
                .Include(c => c.Zones) // Include related Zones if necessary
                .FirstOrDefaultAsync(c => c.CatId == categoryId);
        }

        public async Task<Categories?> GetCategoryByCityAndZoneIdAsync(int cityId, int zoneId)
        {
            return await _dbContext.Categories
               .Include(c => c.City) // Include related City if necessary
               .Include(c => c.Zones) // Include related Zones if necessary
               .FirstOrDefaultAsync(c => c.TxnType == 2 && c.CityId == cityId && c.ZoneId == zoneId && c.Catseq == 1);
        }

        // Get a paginated list of categories with optional filtering and sorting
        public async Task<IEnumerable<Categories>> GetAllCategoriesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for city
            CategorySortOption? sortOption = null) // Enum for sorting categories
        {
                var query = _dbContext.Categories
                    .Include(c => c.City)  // Include City details
                    .Include(c => c.Zones) // Include Zone details
                    .AsQueryable();

                // Apply search filter if searchTerm is provided
                if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c =>
                    c.CatDesc != null && c.CatDesc.Contains(searchTerm) ||
                    c.City != null && c.City.CityName != null && c.City.CityName.Contains(searchTerm) ||
                    c.Zones != null && c.Zones.ZoneName != null && c.Zones.ZoneName.Contains(searchTerm)); // Search by CatDesc
            }

            // Apply city filter if filterByCity is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(c =>
                    c.City != null && c.City.CityName != null && c.City.CityName.Contains(filterCriteria) ||
                    c.CatDesc != null && c.CatDesc.Contains(searchTerm) ||
                    c.Zones != null && c.Zones.ZoneName != null && c.Zones.ZoneName.Contains(searchTerm)); // Filter by CityName
            }

            // Apply sorting based on CategorySortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    CategorySortOption.CatIDAscending => query.OrderBy(c => c.CatId),
                    CategorySortOption.CatIDescending => query.OrderByDescending(c => c.CatId),
                    CategorySortOption.DescriptionAscending => query.OrderBy(c => c.CatDesc),
                    CategorySortOption.DescriptionDescending => query.OrderByDescending(c => c.CatDesc),
                    CategorySortOption.IsActiveAscending => query.OrderBy(c => c.IsActive),
                    CategorySortOption.IsActiveDescending => query.OrderByDescending(c => c.IsActive),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Categories>> GetCategoriesAsync()
        {
            var query = _dbContext.Categories
                .Include(c => c.City)
                .Include(c => c.Zones)
                .AsQueryable();

            // Return all categories without pagination
            return await query.ToListAsync();
        }

        // Get the total number of categories for pagination
        public async Task<int> GetTotalCategoryCountAsync(string? searchTerm,string? filterCriteria)
        {
            var query = _dbContext.Categories
                   .Include(c => c.City)  // Include City details
                   .Include(c => c.Zones) // Include Zone details
                   .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c =>
                    c.CatDesc != null && c.CatDesc.Contains(searchTerm) ||
                    c.City != null && c.City.CityName != null && c.City.CityName.Contains(searchTerm) ||
                    c.Zones != null && c.Zones.ZoneName != null && c.Zones.ZoneName.Contains(searchTerm)); // Search by CatDesc
            }

            // Apply city filter if filterByCity is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(c =>
                    c.City != null && c.City.CityName != null && c.City.CityName.Contains(filterCriteria) ||
                    c.CatDesc != null && c.CatDesc.Contains(searchTerm) ||
                    c.Zones != null && c.Zones.ZoneName != null && c.Zones.ZoneName.Contains(searchTerm)); // Filter by CityName
            }
            return await query.CountAsync();
        }

        // Check if a category with the given name exists
        public async Task<bool> CheckCategoryExistsAsync( int cityId, int zoneId)
        {
            

            return await _dbContext.Categories
                .AnyAsync(c =>  c.CityId == cityId && c.ZoneId == zoneId);
        }

        // Create a new Category
        public async Task<Categories> CreateCategoryAsync(Categories category)
        {
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }

        // Update an existing Category
        public async Task UpdateCategoryAsync(Categories category)
        {
            var existingCategory = await _dbContext.Categories.FindAsync(category.CatId);
            if (existingCategory == null)
            {
                throw new KeyNotFoundException("Category not found.");
            }

            existingCategory.CatDesc = category.CatDesc;
            existingCategory.ArCatDesc = category.ArCatDesc;
            existingCategory.Commission = category.Commission;
            existingCategory.QouteTime = category.QouteTime;
            existingCategory.CustomerComm = category.CustomerComm;
            existingCategory.CollComm = category.CollComm;
            existingCategory.BuyerComm = category.BuyerComm;
            existingCategory.Distance = category.Distance;
            existingCategory.CityId = category.CityId;
            existingCategory.IsActive = category.IsActive;
            existingCategory.ZoneId = category.ZoneId;
            existingCategory.TxnType = category.TxnType;
            existingCategory.LockInPeriod = category.LockInPeriod;
            existingCategory.ReqLeadTime = category.ReqLeadTime;
            existingCategory.CollectorPenaltyAmt = category.CollectorPenaltyAmt;
            existingCategory.BusinessExtraHrs = category.BusinessExtraHrs;
            existingCategory.CollPenaltyTimeoutInDays = category.CollPenaltyTimeoutInDays;

            _dbContext.Categories.Update(existingCategory);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a Category by its ID
        public async Task DeleteCategoryAsync(int categoryId)
        {
            var category = await _dbContext.Categories.FindAsync(categoryId);
            if (category == null)
            {
                throw new KeyNotFoundException("Category not found.");
            }

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
        }

        // In CategoryRepository
        public async Task<Categories?> GetCategoryByCityAndZone(int cityId, int zoneId)
        {
            return await _dbContext.Categories
                .Where(c => c.CityId == cityId && c.ZoneId == zoneId)
                .FirstOrDefaultAsync();
        }

        // Import categories from an Excel file
        public async Task<object> ImportCategoriesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var categories = new List<Categories>();
            var existingCategories = new List<Categories>();
            var newCategories = new List<Categories>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var catDesc = worksheet.Cells[row, 1].Text;
                var arCatDesc = worksheet.Cells[row, 2].Text;
                var commission = worksheet.Cells[row, 3].Text;
                var quoteTime = worksheet.Cells[row, 4].Text;
                var customerComm = worksheet.Cells[row, 5].Text;
                var collComm = worksheet.Cells[row, 6].Text;
                var buyerComm = worksheet.Cells[row, 7].Text;
                var distance = worksheet.Cells[row, 8].Text;
                var cityId = worksheet.Cells[row, 9].Text;
                var isActive = worksheet.Cells[row, 10].Text;
                var zoneId = worksheet.Cells[row, 11].Text;
                var txnType = worksheet.Cells[row, 12].Text;
                var lockInPeriod = worksheet.Cells[row, 13].Text;
                var reqLeadTime = worksheet.Cells[row, 14].Text;
                var collectorPenaltyAmt = worksheet.Cells[row, 15].Text;
                var businessExtraHrs = worksheet.Cells[row, 16].Text;
                var collPenaltyTimeoutInDays = worksheet.Cells[row, 17].Text;

                var existingCategory = await _dbContext.Categories
                    .FirstOrDefaultAsync(c => c.CatDesc == catDesc);

                if (existingCategory != null)
                {
                    existingCategory.CatDesc = catDesc;
                    existingCategory.ArCatDesc = arCatDesc;
                    existingCategory.Commission = Convert.ToDecimal(commission);
                    existingCategory.QouteTime = Convert.ToDecimal(quoteTime);
                    existingCategory.CustomerComm = Convert.ToDecimal(customerComm);
                    existingCategory.CollComm = Convert.ToDecimal(collComm);
                    existingCategory.BuyerComm = Convert.ToDecimal(buyerComm);
                    existingCategory.Distance = Convert.ToDecimal(distance);
                    existingCategory.CityId = Convert.ToInt32(cityId);
                    existingCategory.IsActive = Convert.ToInt32(isActive);
                    existingCategory.ZoneId = Convert.ToInt32(zoneId);
                    existingCategory.TxnType = Convert.ToInt32(txnType);
                    existingCategory.LockInPeriod = Convert.ToInt32(lockInPeriod);
                    existingCategory.ReqLeadTime = Convert.ToInt32(reqLeadTime);
                    existingCategory.CollectorPenaltyAmt = Convert.ToDecimal(collectorPenaltyAmt);
                    existingCategory.BusinessExtraHrs = Convert.ToDecimal(businessExtraHrs);
                    existingCategory.CollPenaltyTimeoutInDays = Convert.ToInt32(collPenaltyTimeoutInDays);

                    existingCategories.Add(existingCategory); // Track updated categories
                }
                else
                {
                    var newCategory = new Categories
                    {
                        CatDesc = catDesc,
                        ArCatDesc = arCatDesc,
                        Commission = Convert.ToDecimal(commission),
                        QouteTime = Convert.ToDecimal(quoteTime),
                        CustomerComm = Convert.ToDecimal(customerComm),
                        CollComm = Convert.ToDecimal(collComm),
                        BuyerComm = Convert.ToDecimal(buyerComm),
                        Distance = Convert.ToDecimal(distance),
                        CityId = Convert.ToInt32(cityId),
                        IsActive = Convert.ToInt32(isActive),
                        ZoneId = Convert.ToInt32(zoneId),
                        TxnType = Convert.ToInt32(txnType),
                        LockInPeriod = Convert.ToInt32(lockInPeriod),
                        ReqLeadTime = Convert.ToInt32(reqLeadTime),
                        CollectorPenaltyAmt = Convert.ToDecimal(collectorPenaltyAmt),
                        BusinessExtraHrs = Convert.ToDecimal(businessExtraHrs),
                        CollPenaltyTimeoutInDays = Convert.ToInt32(collPenaltyTimeoutInDays)
                    };

                    categories.Add(newCategory);
                    newCategories.Add(newCategory); // Track new categories separately for response
                }
            }

            // Add new categories to the database
            if (categories.Any())
            {
                await _dbContext.Categories.AddRangeAsync(categories);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing categories
            if (existingCategories.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Categories imported successfully.",
                newRecords = newCategories.Count,
                existingRecords = existingCategories.Count,
                newCategoryNames = newCategories.Select(c => c.CatDesc).ToList(),
                existingCategoryNames = existingCategories.Select(c => c.CatDesc).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportCategoriesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Categories");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "CatDesc";
            worksheet.Cells[1, 2].Value = "ArCatDesc";
            worksheet.Cells[1, 3].Value = "Commission";
            worksheet.Cells[1, 4].Value = "QouteTime";
            worksheet.Cells[1, 5].Value = "CustomerComm";
            worksheet.Cells[1, 6].Value = "CollComm";
            worksheet.Cells[1, 7].Value = "BuyerComm";
            worksheet.Cells[1, 8].Value = "Distance";
            worksheet.Cells[1, 9].Value = "CityId";
            worksheet.Cells[1, 10].Value = "IsActive";
            worksheet.Cells[1, 11].Value = "ZoneId";
            worksheet.Cells[1, 12].Value = "TxnType";
            worksheet.Cells[1, 13].Value = "LockInPeriod";
            worksheet.Cells[1, 14].Value = "ReqLeadTime";
            worksheet.Cells[1, 15].Value = "CollectorPenaltyAmt";
            worksheet.Cells[1, 16].Value = "BusinessExtraHrs";
            worksheet.Cells[1, 17].Value = "CollPenaltyTimeoutInDays";

            // Retrieve the list of categories from the database
            var categories = await _dbContext.Categories.ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < categories.Count; i++)
            {
                var category = categories[i];

                worksheet.Cells[i + 2, 1].Value = category.CatDesc;
                worksheet.Cells[i + 2, 2].Value = category.ArCatDesc;
                worksheet.Cells[i + 2, 3].Value = category.Commission;
                worksheet.Cells[i + 2, 4].Value = category.QouteTime;
                worksheet.Cells[i + 2, 5].Value = category.CustomerComm;
                worksheet.Cells[i + 2, 6].Value = category.CollComm;
                worksheet.Cells[i + 2, 7].Value = category.BuyerComm;
                worksheet.Cells[i + 2, 8].Value = category.Distance;
                worksheet.Cells[i + 2, 9].Value = category.CityId;
                worksheet.Cells[i + 2, 10].Value = category.IsActive;
                worksheet.Cells[i + 2, 11].Value = category.ZoneId;
                worksheet.Cells[i + 2, 12].Value = category.TxnType;
                worksheet.Cells[i + 2, 13].Value = category.LockInPeriod;
                worksheet.Cells[i + 2, 14].Value = category.ReqLeadTime;
                worksheet.Cells[i + 2, 15].Value = category.CollectorPenaltyAmt;
                worksheet.Cells[i + 2, 16].Value = category.BusinessExtraHrs;
                worksheet.Cells[i + 2, 17].Value = category.CollPenaltyTimeoutInDays;
            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        
    }
}
