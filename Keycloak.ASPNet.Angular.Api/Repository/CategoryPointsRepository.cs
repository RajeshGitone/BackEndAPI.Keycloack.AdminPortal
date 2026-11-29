using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class CategoryPointsRepository : ICategoryPointsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<CategoryPointsRepository> _logger;

        // Injecting dependencies via constructor
        public CategoryPointsRepository(ApplicationDBContext dbContext, ILogger<CategoryPointsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a CategoryPoint by its ID
        public async Task<CategoryPoints?> GetCategoryPointByIdAsync(int pointId)
        {
            return await _dbContext.CategoryPoints
                .Include(cp => cp.Categories)
                .Include(cp => cp.Zones)
                .Include(cp => cp.City)
                .FirstOrDefaultAsync(cp => cp.PointId == pointId);
        }

        // Get a paginated list of CategoryPoints with optional filtering and sorting
        public async Task<IEnumerable<CategoryPoints>> GetAllCategoryPointsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            CategoryPointsSortOption? sortOption = null)
        {
            var query = _dbContext.CategoryPoints
                .Include(cp => cp.Categories)
                .Include(cp => cp.Zones)
                .Include(cp => cp.City)
                .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cp => cp.Category != null && cp.Category.Contains(searchTerm) ||
                                    cp.UserType != null && cp.UserType.Contains(searchTerm) ||
                                    cp.MaterialType != null && cp.MaterialType.Contains(searchTerm) ||
                                    cp.RequestType != null && cp.RequestType.Contains(searchTerm) ||
                                    cp.City != null && cp.City.CityName != null && cp.City.CityName.Contains(searchTerm) ||
                                    cp.Zones != null && cp.Zones.ZoneName != null && cp.Zones.ZoneName.Contains(searchTerm));
            }

            // Apply filter for Category, Zone, or City if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cp =>
                    cp.City != null && cp.City.CityName.Contains(filterCriteria) ||
                    cp.Zones != null && cp.Zones.ZoneName.Contains(filterCriteria) ||
                    cp.Category != null && cp.Category.Contains(filterCriteria) ||
                    cp.UserType != null && cp.UserType.Contains(filterCriteria) ||
                    cp.MaterialType != null && cp.MaterialType.Contains(filterCriteria) ||
                    cp.RequestType != null && cp.RequestType.Contains(filterCriteria));
            }

            // Apply sorting based on CategorySortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    CategoryPointsSortOption.PointIdAscending => query.OrderBy(cp => cp.CatId),
                    CategoryPointsSortOption.PointIdDescending => query.OrderByDescending(cp => cp.CatId),
                    CategoryPointsSortOption.CategoryAscending => query.OrderBy(cp => cp.Category),
                    CategoryPointsSortOption.CategoryDescending => query.OrderByDescending(cp => cp.Category),
                    CategoryPointsSortOption.IsActiveAscending => query.OrderBy(cp => cp.IsActive),
                    CategoryPointsSortOption.IsActiveDescending => query.OrderByDescending(cp => cp.IsActive),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        // Get all CategoryPoints without pagination
        public async Task<IEnumerable<CategoryPoints>> GetCategoryPointsAsync()
        {
            var query = _dbContext.CategoryPoints
                .Include(cp => cp.Categories)
                .Include(cp => cp.Zones)
                .Include(cp => cp.City)
                .AsQueryable();

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<CategoryPoints>> GetCategoryPointsByCityAsync(int cityId)
        {
            return await _dbContext.CategoryPoints
                .Include(cp => cp.Categories)
                .Include(cp => cp.Zones)  // Ensure you include Zones as well
                .Where(cp => cp.CityId == cityId)
                .ToListAsync();
        }

        // Get the total number of CategoryPoints for pagination
        public async Task<int> GetTotalCategoryPointCountAsync(string? searchTerm,string? filterCriteria)
        {
            var query = _dbContext.CategoryPoints
               .Include(cp => cp.Categories)
               .Include(cp => cp.Zones)
               .Include(cp => cp.City)
               .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cp => cp.Category != null && cp.Category.Contains(searchTerm) ||
                                    cp.UserType != null && cp.UserType.Contains(searchTerm) ||
                                    cp.MaterialType != null && cp.MaterialType.Contains(searchTerm) ||
                                    cp.RequestType != null && cp.RequestType.Contains(searchTerm) ||
                                    cp.City != null && cp.City.CityName != null && cp.City.CityName.Contains(searchTerm) ||
                                    cp.Zones != null && cp.Zones.ZoneName != null && cp.Zones.ZoneName.Contains(searchTerm));
            }

            // Apply filter for Category, Zone, or City if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cp =>
                    cp.City != null && cp.City.CityName.Contains(filterCriteria) ||
                    cp.Zones != null && cp.Zones.ZoneName.Contains(filterCriteria) ||
                    cp.Category != null && cp.Category.Contains(filterCriteria) ||
                    cp.UserType != null && cp.UserType.Contains(filterCriteria) ||
                    cp.MaterialType != null && cp.MaterialType.Contains(filterCriteria) ||
                    cp.RequestType != null && cp.RequestType.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        // Check if a CategoryPoint with the given name exists
        public async Task<bool> CheckCategoryPointExistsAsync(
            string? categoryName,
            int? zoneId,
            int? cityId,
            int? catId,
            string? materialType,
            string? requestType,
            string? userType
            )
        {
            //if (string.IsNullOrEmpty(categoryName))
            //{
            //    return false;
            //}

            //return await _dbContext.CategoryPoints
            //    .AnyAsync(cp => cp.Category == categoryName);

            return await _dbContext.CategoryPoints
               .AnyAsync(cp => cp.Category == categoryName &&
                               cp.ZoneId == zoneId &&
                               cp.CityId == cityId &&
                               cp.CatId == catId &&
                               cp.MaterialType == materialType &&
                               cp.RequestType == requestType &&
                               cp.UserType == userType);
        }

        public async Task<CategoryPoints> CreateCategoryPointAsync(CategoryPoints categoryPoint)
        {
            // Check if a CategoryPoint with the same combination exists
            var existingCategoryPoint = await _dbContext.CategoryPoints
                .FirstOrDefaultAsync(cp => cp.ZoneId == categoryPoint.ZoneId
                                        && cp.CityId == categoryPoint.CityId
                                        && cp.CatId == categoryPoint.CatId
                                        && cp.Category == categoryPoint.Category
                                        && cp.MaterialType == categoryPoint.MaterialType
                                        && cp.RequestType == categoryPoint.RequestType
                                        && cp.UserType == categoryPoint.UserType);

            if (existingCategoryPoint != null)
            {
                // If a duplicate is found, throw an exception or handle it as needed
                throw new InvalidOperationException("A CategoryPoint with the same details already exists.");
            }

            // If no duplicate, add the new CategoryPoint
            _dbContext.CategoryPoints.Add(categoryPoint);
            await _dbContext.SaveChangesAsync();

            return categoryPoint;
        }


        // Update an existing CategoryPoint
        public async Task UpdateCategoryPointAsync(CategoryPoints categoryPoint)
        {
            // Check if a CategoryPoint with the same combination already exists (excluding the current one being updated)
            var existingCategoryPoint = await _dbContext.CategoryPoints
                .FirstOrDefaultAsync(cp => cp.ZoneId == categoryPoint.ZoneId
                                         && cp.CityId == categoryPoint.CityId
                                         && cp.CatId == categoryPoint.CatId
                                         && cp.Category == categoryPoint.Category
                                         && cp.MaterialType == categoryPoint.MaterialType
                                         && cp.RequestType == categoryPoint.RequestType
                                         && cp.UserType == categoryPoint.UserType
                                         && cp.PointId != categoryPoint.PointId);  // Exclude the current record being updated

            if (existingCategoryPoint != null)
            {
                // If a duplicate is found, throw an exception or handle it as needed
                throw new InvalidOperationException("A CategoryPoint with the same details already exists.");
            }

            // Find the existing CategoryPoint that needs to be updated
            var currentCategoryPoint = await _dbContext.CategoryPoints.FindAsync(categoryPoint.PointId);
            if (currentCategoryPoint == null)
            {
                throw new KeyNotFoundException("CategoryPoint not found.");
            }

            // Update the fields with the new values
            currentCategoryPoint.Category = categoryPoint.Category;
            currentCategoryPoint.ArCategory = categoryPoint.ArCategory;
            currentCategoryPoint.MaterialType = categoryPoint.MaterialType;
            currentCategoryPoint.Uom = categoryPoint.Uom;
            currentCategoryPoint.ArUom = categoryPoint.ArUom;
            currentCategoryPoint.PointsAssign = categoryPoint.PointsAssign;
            currentCategoryPoint.Price = categoryPoint.Price;
            currentCategoryPoint.UserType = categoryPoint.UserType;
            currentCategoryPoint.CatId = categoryPoint.CatId;
            currentCategoryPoint.CatName = categoryPoint.CatName;
            currentCategoryPoint.ArCatName = categoryPoint.ArCatName;
            currentCategoryPoint.Commission = categoryPoint.Commission;
            currentCategoryPoint.Coll_Comm = categoryPoint.Coll_Comm;
            currentCategoryPoint.Buyer_Comm = categoryPoint.Buyer_Comm;
            currentCategoryPoint.Qty = categoryPoint.Qty;
            currentCategoryPoint.MinQty = categoryPoint.MinQty;
            currentCategoryPoint.ZoneId = categoryPoint.ZoneId;
            currentCategoryPoint.CityId = categoryPoint.CityId;
            currentCategoryPoint.IsActive = categoryPoint.IsActive;
            currentCategoryPoint.Penalty = categoryPoint.Penalty;
            currentCategoryPoint.Vat = categoryPoint.Vat;
            currentCategoryPoint.VatAmount = categoryPoint.VatAmount;
            currentCategoryPoint.RequestType = categoryPoint.RequestType;

            // Save the changes to the database
            _dbContext.CategoryPoints.Update(currentCategoryPoint);
            await _dbContext.SaveChangesAsync();
        }


        // Delete a CategoryPoint by its ID
        public async Task DeleteCategoryPointAsync(int pointId)
        {
            var categoryPoint = await _dbContext.CategoryPoints.FindAsync(pointId);
            if (categoryPoint == null)
            {
                throw new KeyNotFoundException("CategoryPoint not found.");
            }

            _dbContext.CategoryPoints.Remove(categoryPoint);
            await _dbContext.SaveChangesAsync();
        }

        //public async Task<object> ImportCategoryPointsFromExcelAsync(IFormFile file)
        //{
        //    if (file == null || file.Length <= 0)
        //        throw new ArgumentException("Invalid file.");

        //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //    using var package = new ExcelPackage(file.OpenReadStream());
        //    var worksheet = package.Workbook.Worksheets[0];

        //    var categoryPoints = new List<CategoryPoints>();
        //    var existingCategoryPoints = new List<CategoryPoints>();
        //    var newCategoryPoints = new List<CategoryPoints>();

        //    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
        //    {
        //        if (worksheet.Cells[row, 1].Text == "")
        //        {
        //            continue; // Skip empty rows
        //        }

        //        var category = worksheet.Cells[row, 1].Text;
        //        var arCategory = worksheet.Cells[row, 2].Text;
        //        var materialType = worksheet.Cells[row, 3].Text;
        //        var uom = worksheet.Cells[row, 4].Text;
        //        var arUom = worksheet.Cells[row, 5].Text;
        //        var pointsAssign = worksheet.Cells[row, 6].Text;
        //        var price = worksheet.Cells[row, 7].Text;
        //        var userType = worksheet.Cells[row, 8].Text;
        //        var requestType = worksheet.Cells[row, 9].Text;
        //        var catId = worksheet.Cells[row, 10].Text;
        //        var catName = worksheet.Cells[row, 11].Text;
        //        var arCatName = worksheet.Cells[row, 12].Text;
        //        var commission = worksheet.Cells[row, 13].Text;
        //        var collComm = worksheet.Cells[row, 14].Text;
        //        var buyerComm = worksheet.Cells[row, 15].Text;
        //        var qty = worksheet.Cells[row, 16].Text;
        //        var minQty = worksheet.Cells[row, 17].Text;
        //        var zoneId = worksheet.Cells[row, 18].Text;
        //        var cityId = worksheet.Cells[row, 19].Text;
        //        var isActive = worksheet.Cells[row, 20].Text;
        //        var penalty = worksheet.Cells[row, 21].Text;
        //        var vat = worksheet.Cells[row, 22].Text;
        //        var vatAmount = worksheet.Cells[row, 23].Text;


        //        // Check if a CategoryPoint with the same combination exists in the database
        //        var existingCategoryPoint = await _dbContext.CategoryPoints
        //            .FirstOrDefaultAsync(cp => cp.ZoneId == Convert.ToInt32(zoneId)
        //                                     && cp.CityId == Convert.ToInt32(cityId)
        //                                     && cp.CatId == Convert.ToInt32(catId)
        //                                     && cp.Category == category
        //                                     && cp.MaterialType == materialType
        //                                     && cp.RequestType == requestType
        //                                     && cp.UserType == userType);

        //        if (existingCategoryPoint != null)
        //        {

        //            // Update the existing CategoryPoint's fields
        //            existingCategoryPoint.Category = category;
        //            existingCategoryPoint.ArCategory = arCategory;
        //            existingCategoryPoint.MaterialType = materialType;
        //            existingCategoryPoint.Uom = uom;
        //            existingCategoryPoint.ArUom = arUom;
        //            existingCategoryPoint.PointsAssign = Convert.ToDecimal(pointsAssign);
        //            existingCategoryPoint.Price = Convert.ToDecimal(price);
        //            existingCategoryPoint.UserType = userType;
        //            existingCategoryPoint.RequestType = requestType;
        //            existingCategoryPoint.CatId = Convert.ToInt32(catId);
        //            existingCategoryPoint.CatName = catName;
        //            existingCategoryPoint.ArCatName = arCatName;
        //            existingCategoryPoint.Commission = Convert.ToDecimal(commission);
        //            existingCategoryPoint.Coll_Comm = Convert.ToDecimal(collComm);
        //            existingCategoryPoint.Buyer_Comm = Convert.ToDecimal(buyerComm);
        //            existingCategoryPoint.Qty = Convert.ToInt32(qty);
        //            existingCategoryPoint.MinQty = Convert.ToInt32(minQty);
        //            existingCategoryPoint.ZoneId = Convert.ToInt32(zoneId);
        //            existingCategoryPoint.CityId = Convert.ToInt32(cityId);
        //            existingCategoryPoint.IsActive = Convert.ToInt32(isActive);
        //            existingCategoryPoint.Penalty = Convert.ToDecimal(penalty);
        //            existingCategoryPoint.Vat = Convert.ToDecimal(vat);
        //            existingCategoryPoint.VatAmount = Convert.ToDecimal(vatAmount);


        //            existingCategoryPoints.Add(existingCategoryPoint); // Track it for future reference
        //        }
        //        else
        //        {
        //            // If no matching record exists, create a new CategoryPoint
        //            var newCategoryPoint = new CategoryPoints
        //            {
        //                Category = category,
        //                ArCategory = arCategory,
        //                MaterialType = materialType,
        //                Uom = uom,
        //                ArUom = arUom,
        //                PointsAssign = Convert.ToDecimal(pointsAssign),
        //                Price = Convert.ToDecimal(price),
        //                UserType = userType,
        //                RequestType = requestType,
        //                CatId = Convert.ToInt32(catId),
        //                CatName = catName,
        //                ArCatName = arCatName,
        //                Commission = Convert.ToDecimal(commission),
        //                Coll_Comm = Convert.ToDecimal(collComm),
        //                Buyer_Comm = Convert.ToDecimal(buyerComm),
        //                Qty = Convert.ToInt32(qty),
        //                MinQty = Convert.ToInt32(minQty),
        //                ZoneId = Convert.ToInt32(zoneId),
        //                CityId = Convert.ToInt32(cityId),
        //                IsActive = Convert.ToInt32(isActive),
        //                Penalty = Convert.ToDecimal(penalty),
        //                Vat = Convert.ToDecimal(vat),
        //                VatAmount = Convert.ToDecimal(vatAmount),

        //            };

        //            newCategoryPoints.Add(newCategoryPoint); // Track new entry
        //        }
        //    }

        //    // Add the new CategoryPoints to the database
        //    await _dbContext.CategoryPoints.AddRangeAsync(newCategoryPoints);

        //    // Save changes for both updated and new records
        //    await _dbContext.SaveChangesAsync();

        //    return new
        //    {
        //        Success = true,
        //        UpdatedCount = existingCategoryPoints.Count,
        //        AddedCount = newCategoryPoints.Count
        //    };
        //}

        public async Task<object> ImportCategoryPointsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var newCategoryPoints = new List<CategoryPoints>();
            var updatedCategoryPoints = new List<CategoryPoints>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "")
                {
                    continue; // Skip empty rows
                }

                var category = worksheet.Cells[row, 1].Text;
                var arCategory = worksheet.Cells[row, 2].Text;
                var materialType = worksheet.Cells[row, 3].Text;
                var uom = worksheet.Cells[row, 4].Text;
                var arUom = worksheet.Cells[row, 5].Text;
                var pointsAssign = worksheet.Cells[row, 6].Text;
                var price = worksheet.Cells[row, 7].Text;
                var userType = worksheet.Cells[row, 8].Text;
                var requestType = worksheet.Cells[row, 9].Text;
                var catId = worksheet.Cells[row, 10].Text;
                var catName = worksheet.Cells[row, 11].Text;
                var arCatName = worksheet.Cells[row, 12].Text;
                var commission = worksheet.Cells[row, 13].Text;
                var collComm = worksheet.Cells[row, 14].Text;
                var buyerComm = worksheet.Cells[row, 15].Text;
                var qty = worksheet.Cells[row, 16].Text;
                var minQty = worksheet.Cells[row, 17].Text;
                var zoneId = worksheet.Cells[row, 18].Text;
                var cityId = worksheet.Cells[row, 19].Text;
                var isActive = worksheet.Cells[row, 20].Text;
                var penalty = worksheet.Cells[row, 21].Text;
                var vat = worksheet.Cells[row, 22].Text;
                var vatAmount = worksheet.Cells[row, 23].Text;

                // SQL Concept: Check if a CategoryPoint with the same combination exists
                var existingCategoryPoint = await _dbContext.CategoryPoints
                    .FirstOrDefaultAsync(cp => cp.ZoneId == Convert.ToInt32(zoneId)
                                             && cp.CityId == Convert.ToInt32(cityId)
                                             && cp.CatId == Convert.ToInt32(catId)
                                             && cp.Category == category
                                             && cp.MaterialType == materialType
                                             && cp.RequestType == requestType
                                             && cp.UserType == userType);

                if (existingCategoryPoint != null)
                {
                    // SQL Concept: Update the existing record
                    existingCategoryPoint.Category = category;
                    existingCategoryPoint.ArCategory = arCategory;
                    existingCategoryPoint.MaterialType = materialType;
                    existingCategoryPoint.Uom = uom;
                    existingCategoryPoint.ArUom = arUom;
                    existingCategoryPoint.PointsAssign = Convert.ToDecimal(pointsAssign);
                    existingCategoryPoint.Price = Convert.ToDecimal(price);
                    existingCategoryPoint.UserType = userType;
                    existingCategoryPoint.RequestType = requestType;
                    existingCategoryPoint.CatId = Convert.ToInt32(catId);
                    existingCategoryPoint.CatName = catName;
                    existingCategoryPoint.ArCatName = arCatName;
                    existingCategoryPoint.Commission = Convert.ToDecimal(commission);
                    existingCategoryPoint.Coll_Comm = Convert.ToDecimal(collComm);
                    existingCategoryPoint.Buyer_Comm = Convert.ToDecimal(buyerComm);
                    existingCategoryPoint.Qty = Convert.ToInt32(qty);
                    existingCategoryPoint.MinQty = Convert.ToInt32(minQty);
                    existingCategoryPoint.ZoneId = Convert.ToInt32(zoneId);
                    existingCategoryPoint.CityId = Convert.ToInt32(cityId);
                    existingCategoryPoint.IsActive = Convert.ToInt32(isActive);
                    existingCategoryPoint.Penalty = Convert.ToDecimal(penalty);
                    existingCategoryPoint.Vat = Convert.ToDecimal(vat);
                    existingCategoryPoint.VatAmount = Convert.ToDecimal(vatAmount);

                    updatedCategoryPoints.Add(existingCategoryPoint);
                }
                else
                {
                    // SQL Concept: Insert a new record
                    var newCategoryPoint = new CategoryPoints
                    {
                        Category = category,
                        ArCategory = arCategory,
                        MaterialType = materialType,
                        Uom = uom,
                        ArUom = arUom,
                        PointsAssign = Convert.ToDecimal(pointsAssign),
                        Price = Convert.ToDecimal(price),
                        UserType = userType,
                        RequestType = requestType,
                        CatId = Convert.ToInt32(catId),
                        CatName = catName,
                        ArCatName = arCatName,
                        Commission = Convert.ToDecimal(commission),
                        Coll_Comm = Convert.ToDecimal(collComm),
                        Buyer_Comm = Convert.ToDecimal(buyerComm),
                        Qty = Convert.ToInt32(qty),
                        MinQty = Convert.ToInt32(minQty),
                        ZoneId = Convert.ToInt32(zoneId),
                        CityId = Convert.ToInt32(cityId),
                        IsActive = Convert.ToInt32(isActive),
                        Penalty = Convert.ToDecimal(penalty),
                        Vat = Convert.ToDecimal(vat),
                        VatAmount = Convert.ToDecimal(vatAmount),
                    };

                    newCategoryPoints.Add(newCategoryPoint);
                }
            }

            // SQL Concept: Insert new CategoryPoints into the database
            await _dbContext.CategoryPoints.AddRangeAsync(newCategoryPoints);

            // Save changes for both updated and new records (SQL COMMIT concept)
            await _dbContext.SaveChangesAsync();

            return new
            {
                Success = true,
                UpdatedCount = updatedCategoryPoints.Count,
                AddedCount = newCategoryPoints.Count
            };
        }


        // Export CategoryPoints to Excel
        public async Task<byte[]> ExportCategoryPointsToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var categoryPoints = await _dbContext.CategoryPoints.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Category Points");

            // Adding header row
            worksheet.Cells[1, 1].Value = "Category";
            worksheet.Cells[1, 2].Value = "ArCategory";
            worksheet.Cells[1, 3].Value = "MaterialType";
            worksheet.Cells[1, 4].Value = "Uom";
            worksheet.Cells[1, 5].Value = "ArUom";
            worksheet.Cells[1, 6].Value = "PointsAssign";
            worksheet.Cells[1, 7].Value = "Price";
            worksheet.Cells[1, 8].Value = "UserType";
            worksheet.Cells[1, 9].Value = "RequestType";
            worksheet.Cells[1, 10].Value = "CatId";
            worksheet.Cells[1, 11].Value = "CatName";
            worksheet.Cells[1, 12].Value = "ArCatName";
            worksheet.Cells[1, 13].Value = "Commission";
            worksheet.Cells[1, 14].Value = "Coll_Comm";
            worksheet.Cells[1, 15].Value = "Buyer_Comm";
            worksheet.Cells[1, 16].Value = "Qty";
            worksheet.Cells[1, 17].Value = "MinQty";
            worksheet.Cells[1, 18].Value = "ZoneId";
            worksheet.Cells[1, 19].Value = "CityId";
            worksheet.Cells[1, 20].Value = "IsActive";
            worksheet.Cells[1, 21].Value = "Penalty";
            worksheet.Cells[1, 22].Value = "Vat";
            worksheet.Cells[1, 23].Value = "VatAmount";
           

            // Adding data rows
            int row = 2;
            foreach (var point in categoryPoints)
            {
                worksheet.Cells[row, 1].Value = point.Category;
                worksheet.Cells[row, 2].Value = point.ArCategory;
                worksheet.Cells[row, 3].Value = point.MaterialType;
                worksheet.Cells[row, 4].Value = point.Uom;
                worksheet.Cells[row, 5].Value = point.ArUom;
                worksheet.Cells[row, 6].Value = point.PointsAssign;
                worksheet.Cells[row, 7].Value = point.Price;
                worksheet.Cells[row, 8].Value = point.UserType;
                worksheet.Cells[row, 9].Value = point.RequestType;
                worksheet.Cells[row, 10].Value = point.CatId;
                worksheet.Cells[row, 11].Value = point.CatName;
                worksheet.Cells[row, 12].Value = point.ArCatName;
                worksheet.Cells[row, 13].Value = point.Commission;
                worksheet.Cells[row, 14].Value = point.Coll_Comm;
                worksheet.Cells[row, 15].Value = point.Buyer_Comm;
                worksheet.Cells[row, 16].Value = point.Qty;
                worksheet.Cells[row, 17].Value = point.MinQty;
                worksheet.Cells[row, 18].Value = point.ZoneId;
                worksheet.Cells[row, 19].Value = point.CityId;
                worksheet.Cells[row, 20].Value = point.IsActive;
                worksheet.Cells[row, 21].Value = point.Penalty;
                worksheet.Cells[row, 22].Value = point.Vat;
                worksheet.Cells[row, 23].Value = point.VatAmount;
               
                row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file
        }

    }
}
