using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class AgentInfoRepository : IAgentInfoInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<AgentInfoRepository> _logger;

        public AgentInfoRepository(ApplicationDBContext dBContext, ILogger<AgentInfoRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public async Task<IEnumerable<AgentInfo?>> GetAgentInfoPaginationAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            AgentInfoSortOption? sortOption = null
            )
        {
            var query = _dbContext.AgentInfo.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a => a.CcNumber.ToString().Contains(searchTerm) ||
                                    a.UserType.Contains(searchTerm) ||
                                    a.AgentMobile.Contains(searchTerm) ||
                                    a.Mobile.Contains(searchTerm) ||
                                    a.CallCenter.Contains(searchTerm) ||
                                    a.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(filterCriteria))
            {
                query = query.Where(a => a.CcNumber.ToString().Contains(filterCriteria) ||
                                    a.UserType.Contains(filterCriteria) ||
                                    a.AgentMobile.Contains(filterCriteria) ||
                                    a.Mobile.Contains(filterCriteria) ||
                                     a.CallCenter.Contains(filterCriteria) ||
                                    a.IsActive.ToString().Contains(filterCriteria));
            }
            if (sortOption != null)
            {
                query = sortOption.Value switch
                {
                    AgentInfoSortOption.AidAsc => query.OrderBy(a => a.Aid),
                    AgentInfoSortOption.AidDesc => query.OrderByDescending(a => a.Aid),
                    AgentInfoSortOption.UserTypeAsc => query.OrderBy(a => a.UserType),
                    AgentInfoSortOption.UserTypeDesc => query.OrderByDescending(a => a.UserType),
                    AgentInfoSortOption.AgentMobileAsc => query.OrderBy(a => a.AgentMobile),
                    AgentInfoSortOption.AgentMobileDesc => query.OrderByDescending(a => a.AgentMobile),
                    AgentInfoSortOption.MobileAsc => query.OrderBy(a => a.Mobile),
                    AgentInfoSortOption.MobileDesc => query.OrderByDescending(a => a.Mobile),
                    AgentInfoSortOption.CcNumberAsc => query.OrderBy(a => a.CcNumber),
                    AgentInfoSortOption.CcNumberDesc => query.OrderByDescending(a => a.CcNumber),
                    AgentInfoSortOption.CallCenterAsc => query.OrderBy(a => a.CallCenter),
                    AgentInfoSortOption.CallCenterDesc => query.OrderByDescending(a => a.CallCenter),
                    AgentInfoSortOption.MobileTempAsc => query.OrderBy(a => a.MobileTemp),
                    AgentInfoSortOption.MobileTempDesc => query.OrderByDescending(a => a.MobileTemp),
                    AgentInfoSortOption.IsActiveAsc => query.OrderBy(a => a.IsActive),
                    AgentInfoSortOption.IsActiveDesc => query.OrderByDescending(a => a.IsActive),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<AgentInfo?> GetAgentInfoByAgentIdAsync(long AID)
        {
            return await _dbContext.AgentInfo.FirstOrDefaultAsync(a => a.Aid == AID);
        }

        public async Task<int> GetAgentInfoCountAsync(string? searchTerm, string? filterCriteria)
        {
            var query = _dbContext.AgentInfo.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a => a.CcNumber.ToString().Contains(searchTerm) ||
                                    a.UserType.Contains(searchTerm) ||
                                    a.AgentMobile.Contains(searchTerm) ||
                                    a.Mobile.Contains(searchTerm) ||
                                      a.CallCenter.Contains(searchTerm) ||
                                    a.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(filterCriteria))
            {
                query = query.Where(a => a.CcNumber.ToString().Contains(filterCriteria) ||
                                    a.UserType.Contains(filterCriteria) ||
                                    a.AgentMobile.Contains(filterCriteria) ||
                                    a.Mobile.Contains(filterCriteria) ||
                                      a.CallCenter.Contains(filterCriteria) ||
                                    a.IsActive.ToString().Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public async Task<byte[]> ExportAgentInfoToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AgentInfo");

            worksheet.Cells[1, 1, 1, 5].Merge = true;
            worksheet.Cells[1, 1].Value = "Call Center Information";
            worksheet.Cells[1, 1].Style.Font.Size = 18;
            //worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            worksheet.Cells[2, 1].Value = "Agent Mobile";
            worksheet.Cells[2, 2].Value = "All Agents";
            worksheet.Cells[2, 3].Value = "Mobile";
            worksheet.Cells[2, 4].Value = "Call Centre Numbers";
            worksheet.Cells[2, 5].Value = "Is Active?";

            worksheet.Cells[2, 1, 2, 5].Style.Font.Bold = true;
            worksheet.Cells[2, 1, 2, 5].Style.Font.Size = 8;
            worksheet.Cells[2, 1, 2, 5].Style.Font.Name = "Arial";


            var agentInfo = await _dbContext.AgentInfo.ToListAsync();

            for(int i=0;i<agentInfo.Count;i++)
            {
               var agentInfo1 = agentInfo[i];
                worksheet.Cells[i + 3, 1].Value = agentInfo1.AgentMobile;
                worksheet.Cells[i + 3, 2].Value = agentInfo1.UserType;
                worksheet.Cells[i + 3, 3].Value = agentInfo1.Mobile;
                worksheet.Cells[i + 3, 4].Value = agentInfo1.CcNumber;
                worksheet.Cells[i + 3, 5].Value = agentInfo1.IsActive;

                worksheet.Cells[i + 3, 1, i + 3, 5].Style.Font.Size = 8;
                worksheet.Cells[i + 3, 1, i + 3, 5].Style.Font.Name = "Arial";
            }
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
