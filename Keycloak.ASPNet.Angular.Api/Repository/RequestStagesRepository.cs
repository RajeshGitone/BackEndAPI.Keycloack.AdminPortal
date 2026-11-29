using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RequestStagesRepository : IRequestStagesInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RequestStagesRepository> _logger;

        public RequestStagesRepository(ApplicationDBContext dBContext, ILogger<RequestStagesRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<bool> CheckRequestStageExistsAsync(int? StatusId)
        {
            throw new NotImplementedException();
        }

        public async Task<RequestStages> CreateRequestStagesAsync(RequestStages requestStage)
        {
            var stageinfo = _dbContext.StatusInfo.FirstOrDefault(rs => rs.StatusID == requestStage.StatusID);

            if (stageinfo == null)
            {
                throw new KeyNotFoundException("Status info is not found");
            }

            _dbContext.RequestStages.Add(requestStage);
            await _dbContext.SaveChangesAsync();
            return requestStage;
        }

        public async Task DeleteRequestStagesAsync(int id)
        {
            var exitrequeststage = _dbContext.RequestStages.FirstOrDefault(rs => rs.Id == id);
            if (exitrequeststage == null)
            {
                throw new KeyNotFoundException("Request Stage ID not found");
            }
            _dbContext.RequestStages.Remove(exitrequeststage);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<byte[]> ExportRequestStagesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Categories");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "StatusId";
            worksheet.Cells[1, 2].Value = "RequesTypeKey";
            worksheet.Cells[1, 3].Value = "PendingStageNo_Requestor";


            // Retrieve the list of categories from the database
            var requestStages = await _dbContext.RequestStages.ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < requestStages.Count; i++)
            {
                var requestStages1 = requestStages[i];

                worksheet.Cells[i + 2, 1].Value = requestStages1.StatusID;
                worksheet.Cells[i + 2, 2].Value = requestStages1.RequesTypeKey;
                worksheet.Cells[i + 2, 3].Value = requestStages1.PendingStageNo_Requestor;

            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<IEnumerable<RequestStages>> GetAllRequestStagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestStagesSortOption? sortOption = null)
        {
            //IQueryable<RequestStages> 
                var query = _dbContext.RequestStages
                .Include(rs => rs.StatusInfo)
                .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rs =>
                                    rs.StatusInfo.ChStatus.Contains(searchTerm) ||
                                    rs.RequesTypeKey.Contains(searchTerm) ||
                                    rs.PendingStageNo_Requestor.ToString().Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rs =>
                                    rs.StatusInfo.ChStatus.Contains(filterCriteria) ||
                                    rs.RequesTypeKey.Contains(filterCriteria) ||
                                    rs.PendingStageNo_Requestor.ToString().Contains(filterCriteria));
            }

            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RequestStagesSortOption.PendingStageNo_RequestorAsc => query.OrderBy(rs => rs.PendingStageNo_Requestor),
                    RequestStagesSortOption.PendingStageNo_RequestorDesc => query.OrderByDescending(rs => rs.PendingStageNo_Requestor),
                    RequestStagesSortOption.StatusIdAsc => query.OrderBy(rs => rs.StatusID),
                    RequestStagesSortOption.StatusIdDesc => query.OrderByDescending(rs => rs.StatusID),
                    RequestStagesSortOption.RequestTypeKeyAsc => query.OrderBy(rs => rs.RequesTypeKey),
                    RequestStagesSortOption.RequestTypeKeyDesc => query.OrderByDescending(rs => rs.RequesTypeKey),

                    _ => query
                };
            }
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<RequestStages?> GetRequestStageByIdAsync(int id)
        {
            return await _dbContext.RequestStages
                .Include(rs => rs.StatusInfo)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<RequestStages>> GetRequestStagesAsync()
        {
            return await _dbContext.RequestStages.ToListAsync();
        }

        public async Task<int> GetTotalRequestStageCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.RequestStages
                .Include(rs => rs.StatusInfo)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rs =>
                                    rs.StatusInfo.ChStatus.Contains(searchTerm) ||
                                    rs.RequesTypeKey.Contains(searchTerm) ||
                                    rs.PendingStageNo_Requestor.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rs =>
                                    rs.StatusInfo.ChStatus.Contains(filterCriteria) ||
                                    rs.RequesTypeKey.Contains(filterCriteria) ||
                                    rs.PendingStageNo_Requestor.ToString().Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public Task<object> ImportRequestStagesFromExcelAsync(IFormFile file)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateRequestStagesAsync(RequestStages requestStage)
        {
            // Fetch the existing RequestStage from the database using the provided ID
            var existingRequestStage = await _dbContext.RequestStages.FirstOrDefaultAsync(rs => rs.Id == requestStage.Id);

            // If no matching record is found, throw an exception
            if (existingRequestStage == null)
            {
                throw new KeyNotFoundException("Data not found");
            }

            // Check if the StatusInfo associated with the provided StatusID exists
            var stageInfo = await _dbContext.StatusInfo.FirstOrDefaultAsync(si => si.StatusID == requestStage.StatusID);

            // If the StatusInfo does not exist, throw an exception
            if (stageInfo == null)
            {
                throw new KeyNotFoundException("Status info is not found");
            }

            // Update the existing RequestStage entity with the new values from the input requestStage
            existingRequestStage.StatusID = requestStage.StatusID;
            // existingRequestStage.ChStatus = requestStage.ChStatus;
            existingRequestStage.RequesTypeKey = requestStage.RequesTypeKey;
            existingRequestStage.PendingStageNo_Requestor = requestStage.PendingStageNo_Requestor;

            // Mark the entity as modified and update it in the database
            _dbContext.RequestStages.Update(existingRequestStage);

            // Save the changes to the database
            await _dbContext.SaveChangesAsync();
        }
    }
}
