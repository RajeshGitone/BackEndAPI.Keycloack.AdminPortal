using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class TextTranslationsRepository : ITextTranslationsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<TextTranslationsRepository> _logger;

        public TextTranslationsRepository(ApplicationDBContext dBContext, ILogger<TextTranslationsRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }

        public async Task<bool> CheckTextTranslationsAsync(string? Title)
        {
            if (string.IsNullOrEmpty(Title))
            {
                return false;
            }

            return await _dbContext.TextTranslations
                .AnyAsync(t => t.Title == Title);
        }

        public async Task<TextTranslations> CreateTextTranslationsAsync(TextTranslations TextTranslations)
        {
            _dbContext.TextTranslations.Add(TextTranslations);
            await _dbContext.SaveChangesAsync();
            return TextTranslations;
        }

        public async Task DeleteTextTranslationsAsync(int Id)
        {
            var existingTextTranslations = await _dbContext.TextTranslations.FindAsync(Id);
            if (existingTextTranslations == null)
            {
                throw new KeyNotFoundException("TextTranslations not found.");
            }

            _dbContext.TextTranslations.Remove(existingTextTranslations);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<TextTranslations?> GetTextTranslationsById(int TextId)
        {
            return await _dbContext.TextTranslations
               .FirstOrDefaultAsync(l => l.TextId == TextId);
        }
        // Get a paginated list of TextTranslations with optional filtering and sorting
        public async Task<IEnumerable<TextTranslations>> GetPaginatedTextTranslationsAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            TextTranslationsSortOption? sortOption = null)
        {
           
            var query = _dbContext.TextTranslations.AsQueryable();

            // Apply search filter if searchTerm is provided
            if(searchTerm != null)
            {
                query = query.Where(t =>
                                    t.Title.Contains(searchTerm) ||
                                    t.TextType.Contains(searchTerm) ||
                                    t.EnglishText.Contains(searchTerm) ||
                                    t.KeyWord.Contains(searchTerm) ||
                                    t.Remarks.Contains(searchTerm));
            }

            if (filterCriteria != null)
            {
                query = query.Where(t =>
                                    t.Title.Contains(filterCriteria) ||
                                    t.TextType.Contains(filterCriteria) ||
                                    t.EnglishText.Contains(filterCriteria) ||
                                    t.KeyWord.Contains(filterCriteria) ||
                                    t.Remarks.Contains(filterCriteria));
            }

            // Apply sorting based on LookUpHeaderSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {

                    TextTranslationsSortOption.TextIdAscending => query.OrderBy(t => t.TextId),
                    TextTranslationsSortOption.TextIdDescending => query.OrderByDescending(t => t.TextId),
                    TextTranslationsSortOption.TitleAscending => query.OrderBy(t => t.Title),
                    TextTranslationsSortOption.TitleDescending => query.OrderByDescending(t => t.Title),
                    TextTranslationsSortOption.TextTypeAscending => query.OrderBy(t => t.TextType),
                    TextTranslationsSortOption.TextTypeDescending => query.OrderByDescending(t => t.TextType),

                    _=> query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        

        public async Task UpdateTextTranslationsAsync(TextTranslations TextTranslations)
        {
            _dbContext.TextTranslations.Update(TextTranslations);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<int> GetTotalTextTranslationsCountAsync(string? searchTerm, string? filterCriteria)
        {
            var query = _dbContext.TextTranslations.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (searchTerm != null)
            {
                query = query.Where(t =>
                                    t.Title.Contains(searchTerm) ||
                                    t.TextType.Contains(searchTerm) ||
                                    t.EnglishText.Contains(searchTerm) ||
                                    t.KeyWord.Contains(searchTerm) ||
                                    t.Remarks.Contains(searchTerm));
            }

            if (filterCriteria != null)
            {
                query = query.Where(t =>
                                    t.Title.Contains(filterCriteria) ||
                                    t.TextType.Contains(filterCriteria) ||
                                    t.EnglishText.Contains(filterCriteria) ||
                                    t.KeyWord.Contains(filterCriteria) ||
                                    t.Remarks.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public async Task<byte[]> ExportTextTranslationsToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var TextTranslations = await _dbContext.TextTranslations.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Text Translations");

            // Adding header row
            worksheet.Cells[1, 1].Value = "Title";
            worksheet.Cells[1, 2].Value = "EnglishText";
            worksheet.Cells[1, 3].Value = "ArabicText";
            worksheet.Cells[1, 4].Value = "KeyWord";
            worksheet.Cells[1, 5].Value = "TextType";
            worksheet.Cells[1, 6].Value = "Remarks";
            


            // Adding data rows
            //int row = 2;
            //foreach (var point in TextTranslations)
            for(int i=0;i< TextTranslations.Count;i++)
            {
                var point = TextTranslations[i];

                worksheet.Cells[i + 2, 1].Value = point.Title;
                worksheet.Cells[i + 2, 2].Value = point.EnglishText;
                worksheet.Cells[i + 2, 3].Value = point.ArabicText;
                worksheet.Cells[i + 2, 4].Value = point.KeyWord;
                worksheet.Cells[i + 2, 5].Value = point.TextType;
                worksheet.Cells[i + 2, 6].Value = point.Remarks;

                //row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file

        }

        public async Task<object> ImportTextTranslationsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var newTextTranslations = new List<TextTranslations>();
            var updatedTextTranslations = new List<TextTranslations>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "")
                {
                    continue; // Skip empty rows
                }

                var Title = worksheet.Cells[row, 1].Text;
                var EnglishText = worksheet.Cells[row, 2].Text;
                var ArabicText = worksheet.Cells[row, 3].Text;
                var KeyWord = worksheet.Cells[row, 4].Text;
                var TextType = worksheet.Cells[row, 5].Text;
                var Remarks = worksheet.Cells[row, 6].Text;
                

                // SQL Concept: Check if a CategoryPoint with the same combination exists
                var existingTextTranslations = await _dbContext.TextTranslations
                    .FirstOrDefaultAsync(tt => tt.Title == Title
                                             && tt.KeyWord == KeyWord);

                if (existingTextTranslations != null)
                {
                    // SQL Concept: Update the existing record
                    existingTextTranslations.Title = Title;
                    existingTextTranslations.EnglishText = EnglishText;
                    existingTextTranslations.ArabicText = ArabicText;
                    existingTextTranslations.KeyWord = KeyWord;
                    existingTextTranslations.TextType = TextType;
                    existingTextTranslations.Remarks = Remarks;



                    updatedTextTranslations.Add(existingTextTranslations);
                }
                else
                {
                    // SQL Concept: Insert a new record
                    var newTextTranslation = new TextTranslations
                    {
                        Title= Title,
                        EnglishText= EnglishText,
                        ArabicText= ArabicText,
                        KeyWord= KeyWord,
                        TextType= TextType,
                        Remarks= Remarks,
                    };

                    newTextTranslations.Add(newTextTranslation);
                }
            }

            // SQL Concept: Insert new CategoryPoints into the database
            await _dbContext.TextTranslations.AddRangeAsync(newTextTranslations);

            // Save changes for both updated and new records (SQL COMMIT concept)
            await _dbContext.SaveChangesAsync();

            return new
            {
                Success = true,
                UpdatedCount = updatedTextTranslations.Count,
                AddedCount = newTextTranslations.Count
            };
        }
    }
}
