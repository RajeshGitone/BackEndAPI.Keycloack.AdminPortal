using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class OnBoardingScreenImagesRepository : IOnBoardingScreenImagesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<OnBoardingScreenImagesRepository> _logger;

        // Constructor injection for ApplicationDBContext
        public OnBoardingScreenImagesRepository(ApplicationDBContext dbContext , ILogger<OnBoardingScreenImagesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        // Get an OnBoardingScreenImage by its Id
        public async Task<OnBoardingScreenImages?> GetOnBoardingScreenImageByIdAsync(int id)
        {
            return await _dbContext.OnBoardingScreenImages
                .FirstOrDefaultAsync(img => img.Id == id);
        }

        // Get a paginated list of OnBoardingScreenImages with optional filtering and sorting
        public async Task<IEnumerable<OnBoardingScreenImages>> GetAllOnBoardingScreenImagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            OnBoardingScreenImagesSortOption? sortOption = null)
        {
            var query = _dbContext.OnBoardingScreenImages.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(img =>
                                    img.Title.Contains(searchTerm) || 
                                    img.Description.Contains(searchTerm) ||
                                    img.Ar_Title.Contains(searchTerm) || 
                                    img.Ar_Description.Contains(searchTerm) ||
                                    img.IsActive.ToString().Contains(searchTerm) ||
                                    img.DocFileName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(img =>
                                    img.Title.Contains(filterCriteria) ||
                                    img.Description.Contains(filterCriteria) ||
                                    img.Ar_Title.Contains(filterCriteria) ||
                                    img.Ar_Description.Contains(filterCriteria) ||
                                    img.IsActive.ToString().Contains(filterCriteria) ||
                                    img.DocFileName.Contains(filterCriteria));
            }

            // Apply sorting based on OnBoardingScreenImagesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    OnBoardingScreenImagesSortOption.OrderNoAscending => query.OrderBy(img => img.OrderNo),
                    OnBoardingScreenImagesSortOption.OrderNoDescending => query.OrderByDescending(img => img.OrderNo),
                    OnBoardingScreenImagesSortOption.TitleAscending => query.OrderBy(img => img.Title),
                    OnBoardingScreenImagesSortOption.TitleDescending => query.OrderByDescending(img => img.Title),
                    // Add other sorting cases if needed
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all OnBoardingScreenImages (no pagination)
        public async Task<IEnumerable<OnBoardingScreenImages>> GetOnBoardingScreenImagesAsync()
        {
            return await _dbContext.OnBoardingScreenImages.ToListAsync();
        }

        // Get the total number of OnBoardingScreenImages for pagination
        public async Task<int> GetTotalOnBoardingScreenImageCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.OnBoardingScreenImages.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(img =>
                                    img.Title.Contains(searchTerm) ||
                                    img.Description.Contains(searchTerm) ||
                                    img.Ar_Title.Contains(searchTerm) ||
                                    img.Ar_Description.Contains(searchTerm) ||
                                    img.IsActive.ToString().Contains(searchTerm) ||
                                    img.DocFileName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(img =>
                                    img.Title.Contains(filterCriteria) ||
                                    img.Description.Contains(filterCriteria) ||
                                    img.Ar_Title.Contains(filterCriteria) ||
                                    img.Ar_Description.Contains(filterCriteria) ||
                                    img.IsActive.ToString().Contains(filterCriteria) ||
                                    img.DocFileName.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        // Check if an OnBoardingScreenImage with the given title exists
        public async Task<bool> CheckOnBoardingScreenImageExistsAsync(string? title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return false;
            }

            return await _dbContext.OnBoardingScreenImages
                .AnyAsync(img => img.Title == title);
        }

        // Create a new OnBoardingScreenImage
        public async Task<OnBoardingScreenImages> CreateOnBoardingScreenImageAsync(OnBoardingScreenImages onBoardingScreenImage)
        {
            _dbContext.OnBoardingScreenImages.Add(onBoardingScreenImage);
            await _dbContext.SaveChangesAsync();
            return onBoardingScreenImage;
        }

        // Update an existing OnBoardingScreenImage
        public async Task UpdateOnBoardingScreenImageAsync(OnBoardingScreenImages onBoardingScreenImage)
        {
            var existingImage = await _dbContext.OnBoardingScreenImages
                .FindAsync(onBoardingScreenImage.Id);

            if (existingImage == null)
            {
                throw new KeyNotFoundException("OnBoardingScreenImage not found.");
            }

            existingImage.Title = onBoardingScreenImage.Title;
            existingImage.Ar_Title = onBoardingScreenImage.Ar_Title;
            existingImage.Description = onBoardingScreenImage.Description;
            existingImage.Ar_Description = onBoardingScreenImage.Ar_Description;
            existingImage.OrderNo = onBoardingScreenImage.OrderNo;
            existingImage.IsActive = onBoardingScreenImage.IsActive;
            existingImage.Img_Path = onBoardingScreenImage.Img_Path;
            existingImage.Img_File = onBoardingScreenImage.Img_File;
            existingImage.DocFileName = onBoardingScreenImage.DocFileName;
            existingImage.DocContentType = onBoardingScreenImage.DocContentType;
            existingImage.DocLength = onBoardingScreenImage.DocLength;
            existingImage.Doc = onBoardingScreenImage.Doc;

            _dbContext.OnBoardingScreenImages.Update(existingImage);
            await _dbContext.SaveChangesAsync();
        }

        // Delete an existing OnBoardingScreenImage by its Id
        public async Task DeleteOnBoardingScreenImageAsync(int id)
        {
            var image = await _dbContext.OnBoardingScreenImages
                .FindAsync(id);

            if (image == null)
            {
                throw new KeyNotFoundException("OnBoardingScreenImage not found.");
            }

            _dbContext.OnBoardingScreenImages.Remove(image);
            await _dbContext.SaveChangesAsync();
        }

        // Import OnBoardingScreenImages from an Excel file
        public async Task<object> ImportOnBoardingScreenImagesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var onboardingScreenImages = new List<OnBoardingScreenImages>();
            var existingImages = new List<OnBoardingScreenImages>();
            var newImages = new List<OnBoardingScreenImages>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var title = worksheet.Cells[row, 1].Text;
                var arTitle = worksheet.Cells[row, 2].Text;
                var description = worksheet.Cells[row, 3].Text;
                var arDescription = worksheet.Cells[row, 4].Text;

                var existingImage = await _dbContext.OnBoardingScreenImages
                    .FirstOrDefaultAsync(i => i.Title == title && i.Description == description);

                if (existingImage != null)
                {
                    existingImages.Add(existingImage);
                }
                else
                {
                    var newImage = new OnBoardingScreenImages
                    {
                        Title = title,
                        Ar_Title = arTitle,
                        Description = description,
                        Ar_Description = arDescription,
                    };

                    newImages.Add(newImage);
                    _dbContext.OnBoardingScreenImages.Add(newImage);
                }
            }

            await _dbContext.SaveChangesAsync();

            return new { ExistingImages = existingImages.Count, NewImages = newImages.Count };
        }


        // Export OnBoardingScreenImages to an Excel file

        public async Task<byte[]> ExportOnBoardingScreenImagesToExcelAsync()
        {
            var onboardingScreenImages = await _dbContext.OnBoardingScreenImages
                .Select(i => new
                {
                    i.Title,
                    i.Ar_Title,
                    i.Description,
                    i.Ar_Description
                })
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("OnBoardingScreenImages");

            worksheet.Cells[1, 1].Value = "Title";
            worksheet.Cells[1, 2].Value = "Ar_Title";
            worksheet.Cells[1, 3].Value = "Description";
            worksheet.Cells[1, 4].Value = "Ar_Description";

            for (int row = 0; row < onboardingScreenImages.Count; row++)
            {
                worksheet.Cells[row + 2, 1].Value = onboardingScreenImages[row].Title;
                worksheet.Cells[row + 2, 2].Value = onboardingScreenImages[row].Ar_Title;
                worksheet.Cells[row + 2, 3].Value = onboardingScreenImages[row].Description;
                worksheet.Cells[row + 2, 4].Value = onboardingScreenImages[row].Ar_Description;
            }

            return await Task.FromResult(package.GetAsByteArray());
        }
    }
}
