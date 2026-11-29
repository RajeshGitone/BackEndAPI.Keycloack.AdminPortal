using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class Chatbot_OptionsRepository : IChatbot_OptionsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<Chatbot_OptionsRepository> _logger;

        public Chatbot_OptionsRepository(ApplicationDBContext dBContext,ILogger<Chatbot_OptionsRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<bool> CheckRequestStageExistsAsync(int? optionsId)
        {
            throw new NotImplementedException();
        }

        public async Task<Chatbot_Options> CreateChatbot_OptionsAsync(Chatbot_Options chatbotOptions)
        {
            _dbContext.Chatbot_Options.Add(chatbotOptions);
            await _dbContext.SaveChangesAsync();
            return chatbotOptions;
        }

        public async Task DeleteChatbot_OptionsAsync(int Id)
        {
            var exitchatbotOptions = _dbContext.Chatbot_Options.FirstOrDefault(co => co.OptionId == Id);
            if (exitchatbotOptions == null)
            {
                throw new KeyNotFoundException("Chatbot_Options ID not found");
            }
            _dbContext.Chatbot_Options.Remove(exitchatbotOptions);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<byte[]> ExportChatbot_OptionsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Chatbot_Options");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "RoleId";
            worksheet.Cells[1, 2].Value = "OptionName";
            worksheet.Cells[1, 3].Value = "Ar_OptionName";
            worksheet.Cells[1, 4].Value = "Hi_OptionName";


            // Retrieve the list of categories from the database
            var chatbot_Options = await _dbContext.Chatbot_Options.ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < chatbot_Options.Count; i++)
            {
                var chatbotOptions = chatbot_Options[i];

                worksheet.Cells[i + 2, 1].Value = chatbotOptions.RoleID;
                worksheet.Cells[i + 2, 2].Value = chatbotOptions.OptionName;
                worksheet.Cells[i + 2, 3].Value = chatbotOptions.Ar_OptionName;
                worksheet.Cells[i + 2, 4].Value = chatbotOptions.Hi_OptionName;
            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<IEnumerable<Chatbot_Options>> GetChatbot_OptionsAsync()
        {
           return await _dbContext.Chatbot_Options.ToListAsync();
        }

        public async Task<Chatbot_Options?> GetChatbot_OptionsByIdAsync(int optionId)
        {
            return await _dbContext.Chatbot_Options
                .Include(co => co.chatbot_Roles)
                .FirstOrDefaultAsync(co => co.OptionId == optionId);
        }

        public async Task<IEnumerable<Chatbot_Options>> GetChatbot_OptionsPaginationAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            Chatbot_OptionsSortOption? sortOption = null)
        {
            var query = _dbContext.Chatbot_Options
                        .Include(co => co.chatbot_Roles)
                        .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(co => 
                                    co.OptionId.ToString().Contains(searchTerm) ||
                                    co.OptionName.Contains(searchTerm) ||
                                    co.chatbot_Roles.RoleName.Contains(searchTerm) ||
                                    co.Ar_OptionName.Contains(searchTerm) ||
                                    co.Hi_OptionName.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(co =>
                                    co.OptionId.ToString().Contains(filterCriteria) ||
                                    co.OptionName.Contains(filterCriteria) ||
                                    co.chatbot_Roles.RoleName.Contains(filterCriteria) ||
                                    co.Ar_OptionName.Contains(filterCriteria) ||
                                    co.Hi_OptionName.Contains(filterCriteria));
            }

            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    Chatbot_OptionsSortOption.OptionIdAsc => query.OrderBy(co => co.OptionId),
                    Chatbot_OptionsSortOption.OptionIdDesc => query.OrderByDescending(co => co.OptionId),
                    Chatbot_OptionsSortOption.RoleIdAsc => query.OrderBy(co => co.RoleID),
                    Chatbot_OptionsSortOption.RoleIdDesc => query.OrderByDescending(co => co.RoleID),
                    Chatbot_OptionsSortOption.OptionNameAsc => query.OrderBy(co => co.OptionName),
                    Chatbot_OptionsSortOption.OptionNameDesc => query.OrderByDescending(co => co.OptionName),
                    Chatbot_OptionsSortOption.Ar_OptionNameAsc => query.OrderBy(co => co.Ar_OptionName),
                    Chatbot_OptionsSortOption.Ar_OptionNameDesc => query.OrderByDescending(co => co.Ar_OptionName),
                    Chatbot_OptionsSortOption.Hi_OptionNameAsc => query.OrderBy(co => co.Hi_OptionName),
                    Chatbot_OptionsSortOption.Hi_OptionNameDesc => query.OrderByDescending(co => co.Hi_OptionName),

                    _ => query
                };
            }
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalChatbot_OptionsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Chatbot_Options
                        .Include(co => co.chatbot_Roles)
                        .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(co =>
                                    co.OptionId.ToString().Contains(searchTerm) ||
                                    co.OptionName.Contains(searchTerm) ||
                                    co.chatbot_Roles.RoleName.Contains(searchTerm) ||
                                    co.Ar_OptionName.Contains(searchTerm) ||
                                    co.Hi_OptionName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(co =>
                                    co.OptionId.ToString().Contains(filterCriteria) ||
                                    co.OptionName.Contains(filterCriteria) ||
                                    co.chatbot_Roles.RoleName.Contains(filterCriteria) ||
                                    co.Ar_OptionName.Contains(filterCriteria) ||
                                    co.Hi_OptionName.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task UpdateChatbot_OptionsAsync(Chatbot_Options chatbotOption)
        {
            // Find the existing chatbot option based on OptionId
            var existingChatbotOption = await _dbContext.Chatbot_Options
                .FirstOrDefaultAsync(co => co.OptionId == chatbotOption.OptionId);

            if (existingChatbotOption == null)
            {
                throw new KeyNotFoundException("Data not found.");
            }

            // Optionally validate if RoleID exists in Chatbot_Roles
            if (chatbotOption.RoleID.HasValue)
            {
                var chatbotRole = await _dbContext.Chatbot_Roles
                    .FirstOrDefaultAsync(cr => cr.RoleID == chatbotOption.RoleID);

                if (chatbotRole == null)
                {
                    throw new KeyNotFoundException("Chatbot role ID not found.");
                }
            }

            // Update fields of the existing entity with the values from the input entity
            existingChatbotOption.RoleID = chatbotOption.RoleID;
            //existingChatbotOption.RoleName = chatbotOption.RoleName;
            existingChatbotOption.OptionName = chatbotOption.OptionName;
            existingChatbotOption.Ar_OptionName = chatbotOption.Ar_OptionName;
            existingChatbotOption.Hi_OptionName = chatbotOption.Hi_OptionName;

            // Update the entity in the database
            _dbContext.Chatbot_Options.Update(existingChatbotOption);
            await _dbContext.SaveChangesAsync();
        }



    }
}
