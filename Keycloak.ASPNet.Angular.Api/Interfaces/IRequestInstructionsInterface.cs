using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for RequestInstructions
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRequestInstructionsInterface
    {
        // Get a RequestInstruction by its ID
        Task<RequestInstructions?> GetRequestInstructionByIdAsync(int id);

        // Get a paginated list of RequestInstructions with optional filtering and sorting
        Task<IEnumerable<RequestInstructions>> GetAllRequestInstructionsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestInstructionsSortOption? sortOption = null // Optional sorting option (e.g., by description, created date, etc.)
        );

        // Get all RequestInstructions (no pagination)
        Task<IEnumerable<RequestInstructions>> GetRequestInstructionsAsync();

        // Get the total number of RequestInstructions for pagination
        Task<int> GetTotalRequestInstructionCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a RequestInstruction with the given description exists
        Task<bool> CheckRequestInstructionExistsAsync(string? description);

        // Create a new RequestInstruction
        Task<RequestInstructions> CreateRequestInstructionAsync(RequestInstructions requestInstruction);

        // Update an existing RequestInstruction
        Task UpdateRequestInstructionAsync(RequestInstructions requestInstruction);

        // Delete an existing RequestInstruction
        Task DeleteRequestInstructionAsync(int id);

        // Import RequestInstructions from an Excel file
        Task<object> ImportRequestInstructionsFromExcelAsync(IFormFile file);

        // Export RequestInstructions to an Excel file
        Task<byte[]> ExportRequestInstructionsToExcelAsync();
    }
}
