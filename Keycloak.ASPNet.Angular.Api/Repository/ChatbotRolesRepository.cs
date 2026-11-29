using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class ChatbotRolesRepository : IChatbotRolesInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<ChatbotRolesRepository> _logger;

        public ChatbotRolesRepository(ApplicationDBContext dbContext, ILogger<ChatbotRolesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a ChatbotRole by its ID
        public async Task<Chatbot_Roles?> GetChatbotRoleByIdAsync(int roleId)
        {
            return await _dbContext.Chatbot_Roles.FirstOrDefaultAsync(cr => cr.RoleID == roleId);
            //.Include(cr => cr.EnAgentInfo) // Include related agent info if necessary
            //.Include(cr => cr.ArAgentInfo)
            //.Include(cr => cr.HiAgentInfo)
            //.FirstOrDefaultAsync(cr => cr.RoleID == roleId);
        }
        public async Task<ChatbotRoles?> GetChatbotRolesByIdAsync(int roleId)
        {
            return await _dbContext.ChatbotRoles.FirstOrDefaultAsync(cr => cr.RoleID == roleId);

        }

        // Get a paginated list of ChatbotRoles with optional filtering and sorting
        public async Task<IEnumerable<Chatbot_Roles>> GetAllChatbotRolesAsync(
                int pageNumber,
    int pageSize,
    string? searchTerm = null,
    string? filterCriteria = null, // Optional filter for agent name or role name
    ChatbotRolesSortOption? sortOption = null // Enum for sorting
)
        {
            var query = _dbContext.Chatbot_Roles.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cr =>
                                    cr.RoleID.ToString().Contains(searchTerm) ||
                                    cr.RoleName.Contains(searchTerm) ||
                                    cr.Ar_RoleName.Contains(searchTerm) ||
                                    cr.Hi_RoleName.Contains(searchTerm) ||
                                    cr.En_AgentMobile.ToString().Contains(searchTerm) ||
                                    cr.CC_NumberEn_Readonly.Contains(searchTerm) ||
                                    cr.Ar_AgentMobile.ToString().Contains(searchTerm) ||
                                    cr.CC_NumberAr_Readonly.Contains(searchTerm));
            }

            // Optional: Add additional filtering for agent info if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cr =>
                                    cr.RoleID.ToString().Contains(filterCriteria) ||
                                    cr.RoleName.Contains(filterCriteria) ||
                                    cr.Ar_RoleName.Contains(filterCriteria) ||
                                    cr.Hi_RoleName.Contains(filterCriteria) ||
                                    cr.En_AgentMobile.ToString().Contains(filterCriteria) ||
                                    cr.CC_NumberEn_Readonly.Contains(filterCriteria) ||
                                    cr.Ar_AgentMobile.ToString().Contains(filterCriteria) ||
                                    cr.CC_NumberAr_Readonly.Contains(filterCriteria));
            }

            // Apply sorting based on ChatbotRolesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    ChatbotRolesSortOption.RoleIDAscending => query.OrderBy(cr => cr.RoleID),
                    ChatbotRolesSortOption.RoleIDDescending => query.OrderByDescending(cr => cr.RoleID),
                    ChatbotRolesSortOption.RoleNameAscending => query.OrderBy(cr => cr.RoleName),
                    ChatbotRolesSortOption.RoleNameDescending => query.OrderByDescending(cr => cr.RoleName),
                    ChatbotRolesSortOption.Ar_RoleNameAscending => query.OrderBy(cr => cr.Ar_RoleName),
                    ChatbotRolesSortOption.Ar_RoleNameDescending => query.OrderByDescending(cr => cr.Ar_RoleName),
                    ChatbotRolesSortOption.Hi_RoleNameAscending => query.OrderBy(cr => cr.Hi_RoleName),
                    ChatbotRolesSortOption.Hi_RoleNameDescending => query.OrderByDescending(cr => cr.Hi_RoleName),
                    ChatbotRolesSortOption.En_AgentMobileAscending => query.OrderBy(cr => cr.En_AgentMobile ?? 0),  // Null-safe sorting by En_AgentMobile
                    ChatbotRolesSortOption.En_AgentMobileDescending => query.OrderByDescending(cr => cr.En_AgentMobile ?? 0), // Null-safe descending sort by En_AgentMobile
                    ChatbotRolesSortOption.Ar_AgentMobileAscending => query.OrderBy(cr => cr.Ar_AgentMobile ?? 0),  // Null-safe sorting by Ar_AgentMobile
                    ChatbotRolesSortOption.Ar_AgentMobileDescending => query.OrderByDescending(cr => cr.Ar_AgentMobile ?? 0), // Null-safe descending sort by Ar_AgentMobile
                    ChatbotRolesSortOption.Hi_AgentMobileAscending => query.OrderBy(cr => cr.Hi_AgentMobile ?? 0),  // Null-safe sorting by Hi_AgentMobile
                    ChatbotRolesSortOption.Hi_AgentMobileDescending => query.OrderByDescending(cr => cr.Hi_AgentMobile ?? 0), // Null-safe descending sort by Hi_AgentMobile
                    _ => query // Default case when no sortOption is provided, no sorting applied
                };
            }

            //// Include the agent information(mobile numbers)
            //query = query.Include(cr => cr.EnAgentInfo)
            //             .Include(cr => cr.ArAgentInfo)
            //             .Include(cr => cr.HiAgentInfo);


            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        // Get all ChatbotRoles (no pagination)
        public async Task<IEnumerable<Chatbot_Roles>> GetChatbotRolesAsync()
        {
            return await _dbContext.Chatbot_Roles
            //.Include(mapping => mapping.EnAgentInfo)
            //.Include(mapping => mapping.ArAgentInfo)
            //.Include(mapping => mapping.HiAgentInfo)
                .ToListAsync();
        }

        // Get the total number of ChatbotRoles for pagination
        public async Task<int> GetTotalChatbotRoleCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Chatbot_Roles.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(cr =>
                                    cr.RoleID.ToString().Contains(searchTerm) ||
                                    cr.RoleName.Contains(searchTerm) ||
                                    cr.Ar_RoleName.Contains(searchTerm) ||
                                    cr.Hi_RoleName.Contains(searchTerm) ||
                                    cr.En_AgentMobile.ToString().Contains(searchTerm) ||
                                    cr.CC_NumberEn_Readonly.Contains(searchTerm) ||
                                    cr.Ar_AgentMobile.ToString().Contains(searchTerm) ||
                                    cr.CC_NumberAr_Readonly.Contains(searchTerm));
            }

            // Optional: Add additional filtering for agent info if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(cr =>
                                    cr.RoleID.ToString().Contains(filterCriteria) ||
                                    cr.RoleName.Contains(filterCriteria) ||
                                    cr.Ar_RoleName.Contains(filterCriteria) ||
                                    cr.Hi_RoleName.Contains(filterCriteria) ||
                                    cr.En_AgentMobile.ToString().Contains(filterCriteria) ||
                                    cr.CC_NumberEn_Readonly.Contains(filterCriteria) ||
                                    cr.Ar_AgentMobile.ToString().Contains(filterCriteria) ||
                                    cr.CC_NumberAr_Readonly.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        // Check if a ChatbotRole with the given role name exists
        public async Task<bool> CheckChatbotRoleExistsAsync(string? roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                return false;
            }

            return await _dbContext.ChatbotRoles
                .AnyAsync(cr => cr.RoleName == roleName); // Check if the role exists by name
        }

        // Create a new ChatbotRole
        public async Task<ChatbotRoles> CreateChatbotRoleAsync(ChatbotRoles chatbotRole)
        {
            if(chatbotRole.En_AgentMobile==0)
            {
                chatbotRole.En_AgentMobile = 1;
            }
            if (chatbotRole.Ar_AgentMobile == 0)
            {
                chatbotRole.Ar_AgentMobile = 4;
            }

            _dbContext.ChatbotRoles.Add(chatbotRole);
            await _dbContext.SaveChangesAsync();
            return chatbotRole;
        }

        // Update an existing ChatbotRole
        public async Task UpdateChatbotRoleAsync(ChatbotRoles chatbotRole)
        {
            var existingRole = await _dbContext.ChatbotRoles.FindAsync(chatbotRole.RoleID);
            if (existingRole == null)
            {
                throw new KeyNotFoundException("ChatbotRole not found.");
            }

            existingRole.RoleName = chatbotRole.RoleName;
            existingRole.Ar_RoleName = chatbotRole.Ar_RoleName;
            existingRole.Hi_RoleName = chatbotRole.Hi_RoleName;
            existingRole.En_AgentMobile = chatbotRole.En_AgentMobile;
            existingRole.Ar_AgentMobile = chatbotRole.Ar_AgentMobile;
            existingRole.Hi_AgentMobile = chatbotRole.Hi_AgentMobile;
            existingRole.AgentInfoAid = chatbotRole.AgentInfoAid;
            existingRole.Aid = chatbotRole.Aid;
               

        _dbContext.ChatbotRoles.Update(existingRole);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a ChatbotRole by its ID
        public async Task DeleteChatbotRoleAsync(int roleId)
        {
            var role = await _dbContext.ChatbotRoles.FindAsync(roleId);
            if (role == null)
            {
                throw new KeyNotFoundException("ChatbotRole not found.");
            }

            _dbContext.ChatbotRoles.Remove(role);
            await _dbContext.SaveChangesAsync();
        }

        //        // Import ChatbotRoles from an Excel file
        //        public async Task<object> ImportChatbotRolesFromExcelAsync(IFormFile file)
        //        {
        //            if (file == null || file.Length <= 0)
        //                throw new ArgumentException("Invalid file.");

        //            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //            using var package = new ExcelPackage(file.OpenReadStream());
        //            var worksheet = package.Workbook.Worksheets[0];

        //            var chatbotRoles = new List<Chatbot_Roles>();
        //            var existingRoles = new List<Chatbot_Roles>();
        //            var newRoles = new List<Chatbot_Roles>();

        //            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
        //            {
        //                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
        //                {
        //                    continue; // Skip empty rows
        //                }

        //                var roleName = worksheet.Cells[row, 1].Text;
        //                var arRoleName = worksheet.Cells[row, 2].Text;
        //                var hiRoleName = worksheet.Cells[row, 3].Text;
        //                var enAgentMobile = worksheet.Cells[row, 4].Text;
        //                var arAgentMobile = worksheet.Cells[row, 5].Text;
        //                var hiAgentMobile = worksheet.Cells[row, 6].Text;

        //                var existingRole = await _dbContext.Chatbot_Roles
        //                    .FirstOrDefaultAsync(cr => cr.RoleName == roleName);

        //                if (existingRole != null)
        //                {
        //                    existingRole.RoleName = roleName;
        //                    existingRole.Ar_RoleName = arRoleName;
        //                    existingRole.Hi_RoleName = hiRoleName;
        //                    //existingRole.En_AgentMobile = string.IsNullOrEmpty(enAgentMobile) ? (int?)null : int.Parse(enAgentMobile);
        //                    //existingRole.Ar_AgentMobile = string.IsNullOrEmpty(arAgentMobile) ? (int?)null : int.Parse(arAgentMobile);
        //                    //existingRole.Hi_AgentMobile = string.IsNullOrEmpty(hiAgentMobile) ? (int?)null : int.Parse(hiAgentMobile);

        //                    existingRoles.Add(existingRole); // Track updated roles
        //                }
        //                else
        //                {
        //                    var newRole = new Chatbot_Roles
        //                    {
        //                        RoleName = roleName,
        //                        Ar_RoleName = arRoleName,
        //                        Hi_RoleName = hiRoleName,
        //                        //En_AgentMobile = string.IsNullOrEmpty(enAgentMobile) ? (int?)null : int.Parse(enAgentMobile),
        //                        //Ar_AgentMobile = string.IsNullOrEmpty(arAgentMobile) ? (int?)null : int.Parse(arAgentMobile),
        //                        //Hi_AgentMobile = string.IsNullOrEmpty(hiAgentMobile) ? (int?)null : int.Parse(hiAgentMobile)
        //                    };

        //                    chatbotRoles.Add(newRole);
        //                    newRoles.Add(newRole); // Track new roles separately for response
        //                }
        //            }

        //            // Add new roles to the database
        //            if (chatbotRoles.Any())
        //            {
        //                await _dbContext.Chatbot_Roles.AddRangeAsync(chatbotRoles);
        //                await _dbContext.SaveChangesAsync();
        //            }

        //            // Save any updates to existing roles
        //            if (existingRoles.Any())
        //            {
        //                await _dbContext.SaveChangesAsync();
        //            }

        //            var response = new
        //            {
        //                message = "ChatbotRoles imported successfully.",
        //                newRecords = newRoles.Count,
        //                existingRecords = existingRoles.Count,
        //                newRoleNames = newRoles.Select(r => r.RoleName).ToList(),
        //                existingRoleNames = existingRoles.Select(r => r.RoleName).ToList()
        //            };

        //            return response;
        //        }

        //        // Export ChatbotRoles to an Excel file
        //        public async Task<byte[]> ExportChatbotRolesToExcelAsync()
        //        {
        //            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //            using var package = new ExcelPackage();
        //            var worksheet = package.Workbook.Worksheets.Add("ChatbotRoles");

        //            // Set header row for all the columns
        //            worksheet.Cells[1, 1].Value = "RoleName";
        //            worksheet.Cells[1, 2].Value = "Ar_RoleName";
        //            worksheet.Cells[1, 3].Value = "Hi_RoleName";
        //            worksheet.Cells[1, 4].Value = "En_AgentMobile";
        //            worksheet.Cells[1, 5].Value = "Ar_AgentMobile";
        //            worksheet.Cells[1, 6].Value = "Hi_AgentMobile";

        //            // Retrieve the list of roles from the database
        //            var roles = await _dbContext.Chatbot_Roles.ToListAsync();

        //            // Write role data to the worksheet
        //            for (int i = 0; i < roles.Count; i++)
        //            {
        //                var role = roles[i];

        //                worksheet.Cells[i + 2, 1].Value = role.RoleName;
        //                worksheet.Cells[i + 2, 2].Value = role.Ar_RoleName;
        //                worksheet.Cells[i + 2, 3].Value = role.Hi_RoleName;
        //                worksheet.Cells[i + 2, 4].Value = role.En_AgentMobile;
        //                worksheet.Cells[i + 2, 5].Value = role.Ar_AgentMobile;
        //                worksheet.Cells[i + 2, 6].Value = role.Hi_AgentMobile;
        //            }

        //            // Return the file as a byte array
        //            return package.GetAsByteArray();
        //        }
    }
}
