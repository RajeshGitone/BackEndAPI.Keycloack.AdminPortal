using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces.ChatBot_InterFaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class ChatbotQandARepository : IChatbotQandAInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<ChatbotQandARepository> _logger;

        public ChatbotQandARepository(ApplicationDBContext dBContext,ILogger<ChatbotQandARepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<bool> CheckChatbotQandAExistsAsync(int? QuestionId)
        {
            throw new NotImplementedException();
        }

        public async Task<Chatbot_QandA> CreateChatbotQandAAsync(Chatbot_QandA chatbot_QandA)
        {
            _dbContext.Chatbot_QandA.Add(chatbot_QandA);
            await _dbContext.SaveChangesAsync();
            return chatbot_QandA;
        }

        public async Task DeleteChatbotQandAAsync(int Id)
        {
            var exitchatbotQandA = _dbContext.Chatbot_QandA.FirstOrDefault(qa => qa.QuestionId == Id);
            if (exitchatbotQandA == null)
            {
                throw new KeyNotFoundException("Chatbot_QandA ID not found");
            }
            _dbContext.Chatbot_QandA.Remove(exitchatbotQandA);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<byte[]> ExportChatbotQandAToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Chatbot_QandA");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "OptionId";
            worksheet.Cells[1, 2].Value = "Question_Desc";
            worksheet.Cells[1, 3].Value = "Answer_Desc";
            worksheet.Cells[1, 4].Value = "Ar_Question_Desc";
            worksheet.Cells[1, 5].Value = "Ar_Answer_Desc";
            worksheet.Cells[1, 6].Value = "Hi_Question_Desc";
            worksheet.Cells[1, 7].Value = "Hi_Answer_Desc";
            worksheet.Cells[1, 8].Value = "IncludeAgentContact";


            // Retrieve the list of categories from the database
            var chatbotQandA = await _dbContext.Chatbot_QandA.ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < chatbotQandA.Count; i++)
            {
                var chatbot_QandA = chatbotQandA[i];

                worksheet.Cells[i + 2, 1].Value = chatbot_QandA.OptionId;
                worksheet.Cells[i + 2, 2].Value = chatbot_QandA.Question_Desc;
                worksheet.Cells[i + 2, 3].Value = chatbot_QandA.Answer_Desc;
                worksheet.Cells[i + 2, 4].Value = chatbot_QandA.Ar_Question_Desc;
                worksheet.Cells[i + 2, 5].Value = chatbot_QandA.Ar_Answer_Desc;
                worksheet.Cells[i + 2, 6].Value = chatbot_QandA.Hi_Question_Desc;
                worksheet.Cells[i + 2, 7].Value = chatbot_QandA.Hi_Answer_Desc;
                worksheet.Cells[i + 2, 8].Value = chatbot_QandA.IncludeAgentContact;
            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public Task<IEnumerable<Chatbot_QandA>> GetChatbotQandAAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Chatbot_QandA?> GetChatbotQandAByIdAsync(int QuestionId)
        {
            return await _dbContext.Chatbot_QandA
                    .Include(qa => qa.Chatbot_Options)
                    .FirstOrDefaultAsync(qa => qa.QuestionId == QuestionId);
        }

        public async Task<IEnumerable<Chatbot_QandA>> GetChatbotQandAPaginationAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            Chatbot_QandASortOption? sortOption = null)
        {
            var query = _dbContext.Chatbot_QandA
                .Include(qa => qa.Chatbot_Options)
                .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cqa =>
                                    cqa.Chatbot_Options.OptionName.Contains(searchTerm) ||
                                    cqa.Question_Desc.Contains(searchTerm) ||
                                    cqa.Answer_Desc.Contains(searchTerm) ||
                                    cqa.Ar_Question_Desc.Contains(searchTerm) ||
                                    cqa.Ar_Answer_Desc.Contains(searchTerm) ||
                                    cqa.Hi_Question_Desc.Contains(searchTerm) ||
                                    cqa.Hi_Answer_Desc.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cqa =>
                                    cqa.Chatbot_Options.OptionName.Contains(filterCriteria) ||
                                    cqa.Question_Desc.Contains(filterCriteria) ||
                                    cqa.Answer_Desc.Contains(filterCriteria) ||
                                    cqa.Ar_Question_Desc.Contains(filterCriteria) ||
                                    cqa.Ar_Answer_Desc.Contains(filterCriteria) ||
                                    cqa.Hi_Question_Desc.Contains(filterCriteria) ||
                                    cqa.Hi_Answer_Desc.Contains(filterCriteria));
            }

            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    Chatbot_QandASortOption.QuestionIdAsc => query.OrderBy(qa => qa.QuestionId),
                    Chatbot_QandASortOption.QuestionIdDesc => query.OrderByDescending(qa => qa.QuestionId),
                    Chatbot_QandASortOption.OptionIdAsc => query.OrderBy(qa => qa.OptionId),
                    Chatbot_QandASortOption.OptionIdDesc => query.OrderByDescending(qa => qa.OptionId),

                    _ => query
                };
            }
            return await query
                .Skip((pageNumber-1)*pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalChatbotQandACountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Chatbot_QandA
                        .Include(qa => qa.Chatbot_Options)
                        .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cqa =>
                                    cqa.Chatbot_Options.OptionName.Contains(searchTerm) ||
                                    cqa.Question_Desc.Contains(searchTerm) ||
                                    cqa.Answer_Desc.Contains(searchTerm) ||
                                    cqa.Ar_Question_Desc.Contains(searchTerm) ||
                                    cqa.Ar_Answer_Desc.Contains(searchTerm) ||
                                    cqa.Hi_Question_Desc.Contains(searchTerm) ||
                                    cqa.Hi_Answer_Desc.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cqa =>
                                    cqa.Chatbot_Options.OptionName.Contains(filterCriteria) ||
                                    cqa.Question_Desc.Contains(filterCriteria) ||
                                    cqa.Answer_Desc.Contains(filterCriteria) ||
                                    cqa.Ar_Question_Desc.Contains(filterCriteria) ||
                                    cqa.Ar_Answer_Desc.Contains(filterCriteria) ||
                                    cqa.Hi_Question_Desc.Contains(filterCriteria) ||
                                    cqa.Hi_Answer_Desc.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task UpdateChatbotQandAAsync(Chatbot_QandA chatbot_QandA)
        {
            // Find the existing Chatbot_QandA using QuestionId
            var existingChatbotQandA = await _dbContext.Chatbot_QandA.FindAsync(chatbot_QandA.QuestionId);

            // Check if the Chatbot_QandA with the given QuestionId exists
            if (existingChatbotQandA == null)
            {
                throw new KeyNotFoundException("Chatbot_QandA with the specified QuestionId not found");
            }

            // Update fields from the Chatbot_QandA entity
            existingChatbotQandA.OptionId = chatbot_QandA.OptionId;
           // existingChatbotQandA.OptionName = chatbot_QandA.OptionName;
            existingChatbotQandA.Question_Desc = chatbot_QandA.Question_Desc;
            existingChatbotQandA.Answer_Desc = chatbot_QandA.Answer_Desc;
            existingChatbotQandA.Ar_Question_Desc = chatbot_QandA.Ar_Question_Desc;
            existingChatbotQandA.Ar_Answer_Desc = chatbot_QandA.Ar_Answer_Desc;
            existingChatbotQandA.Hi_Question_Desc = chatbot_QandA.Hi_Question_Desc;
            existingChatbotQandA.Hi_Answer_Desc = chatbot_QandA.Hi_Answer_Desc;
            existingChatbotQandA.IncludeAgentContact = chatbot_QandA.IncludeAgentContact;

            // Update the record in the context
            _dbContext.Chatbot_QandA.Update(existingChatbotQandA);

            // Save changes to the database
            await _dbContext.SaveChangesAsync();
        }


    }
}
