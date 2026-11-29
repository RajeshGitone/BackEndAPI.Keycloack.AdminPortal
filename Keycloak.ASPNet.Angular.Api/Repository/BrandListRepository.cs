using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BrandListRepository : IBrandListInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BrandListRepository> _logger;

        public BrandListRepository(ApplicationDBContext dBContext,ILogger<BrandListRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }

        public async Task<int> GetBrandListCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.BrandLists.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bl =>
                    bl.Name.Contains(searchTerm) ||
                    bl.Category_Count.ToString().Contains(searchTerm) ||
                    bl.Id.ToString().Contains(searchTerm)
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bl =>
                    bl.Name.Contains(filterCriteria) ||
                    bl.Category_Count.ToString().Contains(filterCriteria) ||
                    bl.Id.ToString().Contains(filterCriteria)
                );
            }

            // Return the count of filtered records
            return await query.CountAsync();
        }


        public async Task<IEnumerable<BrandList>> GetBrandListPaginationAsync(
     int Page,
     int pageSize,
     string? searchTerm = null,
     string? filterCriteria = null,
     BrandListSortOption? sortOption = null)
        {
            var query = _dbContext.BrandLists.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bl =>
                    bl.Name.Contains(searchTerm) ||
                    bl.Category_Count.ToString().Contains(searchTerm) ||
                    bl.Id.ToString().Contains(searchTerm)
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bl =>
                    bl.Name.Contains(filterCriteria) ||
                    bl.Category_Count.ToString().Contains(filterCriteria) ||
                    bl.Id.ToString().Contains(filterCriteria)
                );
            }

            // Apply sorting if provided
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    BrandListSortOption.IdAsc => query.OrderBy(bl => bl.Id),
                    BrandListSortOption.IdDesc => query.OrderByDescending(bl => bl.Id),
                    BrandListSortOption.NameAsc => query.OrderBy(bl => bl.Name),
                    BrandListSortOption.NameDesc => query.OrderByDescending(bl => bl.Name),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((Page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<BrandSubCategory>> GetBrandSubCategoryByCategoryAsync(String Category)
        {
            //return await _dbContext.BrandSubCategories.FirstOrDefaultAsync(bsc => bsc.Category == Category);
            return await _dbContext.BrandSubCategories.Where(bsc => bsc.Category == Category).ToListAsync();
            //return await BrandSubCategories.ToListAsync();
        }

        public async Task<byte[]> ExportBrandListToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var BrandList = await _dbContext.BrandLists.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("BrandList");

            // Adding header row
            worksheet.Cells[1, 1].Value = "Id";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Category_Count";



            // Adding data rows
            //int row = 2;
            //foreach (var point in RoleRequestType)
            for (int i = 0; i < BrandList.Count; i++)
            {
                var point = BrandList[i];

                worksheet.Cells[i + 2, 1].Value = point.Id;
                worksheet.Cells[i + 2, 2].Value = point.Name;
                worksheet.Cells[i + 2, 3].Value = point.Category_Count;

                //row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file
        }
    }
}
