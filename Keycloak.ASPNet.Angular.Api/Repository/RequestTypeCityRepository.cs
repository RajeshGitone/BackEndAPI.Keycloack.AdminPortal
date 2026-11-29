using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using Keycloak.ASPNet.Angular.Api.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Drawing;


namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RequestTypeCityRepository : IRequestTypeCityInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RequestTypeCityRepository> _logger;

        //public RequestTypeCityRepository(ApplicationDBContext dbContext, ILogger<RequestTypeCityRepository> _requestTypeCityRepositoryLogger)
        //{
        //    _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        //}

        public RequestTypeCityRepository(ApplicationDBContext dBContext,ILogger<RequestTypeCityRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public async Task<RequestTypeCity> CreateRequestTypeCityAsync(RequestTypeCity requestTypeCity)
        {
            // Validate input
            if (requestTypeCity == null)
            {
                throw new ArgumentNullException(nameof(requestTypeCity));
            }
            if (requestTypeCity.RequestType == "Direct Delivery")
            {
                requestTypeCity.RequestTypeKey = "Direct";
            }
            else if (requestTypeCity.RequestType == "Drop off Point")
            {
                requestTypeCity.RequestTypeKey = "Dropoff";
            }
            else 
            {
                requestTypeCity.RequestTypeKey = "Pickup";
            }

            // Check for duplicates based on a unique property
            var existingCity = await _dbContext.City.FirstOrDefaultAsync(rs =>rs.CityId == requestTypeCity.CityId);
            if (existingCity == null)
            {
                throw new InvalidOperationException($"A City does not exit.");
            }

            // Add and save the new RequestTypeCity
            _dbContext.RequestTypeCity.Add(requestTypeCity);
            await _dbContext.SaveChangesAsync();
            return requestTypeCity;
        }

        public async Task DeleteRequestTypeCityAsync(RequestTypeCity requestTypeCity)
        {
            // Validate input
            if (requestTypeCity == null)
                throw new ArgumentNullException(nameof(requestTypeCity));

            _dbContext.RequestTypeCity.Remove(requestTypeCity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RequestTypeCity?> GetRequestTypeCityByIdAsync(int Id)
        {
            return await _dbContext.RequestTypeCity
                    .Include(rs => rs.City)
                    .Include(rs => rs.Zones)
                    .FirstOrDefaultAsync(qa => qa.Id == Id);
        }

        public async Task<IEnumerable<RequestTypeCity>> GetAllRequestTypeCityAsync()
        {
            return await _dbContext.RequestTypeCity
                .Include(rt => rt.City)  // Include related City
                .Include(rt => rt.Zones)
                .ToListAsync();
        }

        public async Task<IEnumerable<RequestTypeCity>> GetRequestTypeCityPaginationAsync(
            int pageNumber, 
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestTypeCitySortOption? sortOption = null)
        {
            //if (pageNumber < 1)
            //    throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than 0.");
            //if (pageSize < 1)
            //    throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than 0.");

            //var requestTypeCitiesQuery = _dbContext.RequestTypeCity.AsQueryable();

            //requestTypeCitiesQuery = sortOption == SortOrder.Ascending
            //    ? requestTypeCitiesQuery.OrderBy(rt => rt.Id)
            //    : requestTypeCitiesQuery.OrderByDescending(rt => rt.Id);

            var Query = _dbContext.RequestTypeCity
                .Include(rt => rt.City)
                .Include(rt => rt.Zones)
                .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                Query = Query.Where(rt => rt.RequestType !=null && rt.RequestType.Contains(searchTerm) ||
                                    rt.RequestTypeKey != null && rt.RequestTypeKey.Contains(searchTerm) ||
                                    rt.City != null && rt.City.CityName != null && rt.City.CityName.Contains(searchTerm) ||
                                    rt.Zones != null && rt.Zones.ZoneName != null && rt.Zones.ZoneName.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                Query = Query.Where(rt => rt.RequestType != null && rt.RequestType.Contains(filterCriteria) ||
                                    rt.RequestTypeKey != null && rt.RequestTypeKey.Contains(filterCriteria) ||
                                    rt.City != null && rt.City.CityName != null && rt.City.CityName.Contains(filterCriteria) ||
                                    rt.Zones != null && rt.Zones.ZoneName != null && rt.Zones.ZoneName.Contains(filterCriteria));
            }

            if (sortOption.HasValue)
            {
                Query = sortOption.Value switch
                {

                    RequestTypeCitySortOption.ReqTypeIdAsc => Query.OrderBy(rt => rt.Id),
                    RequestTypeCitySortOption.ReqTypeIdDesc => Query.OrderByDescending(rt => rt.Id),
                    RequestTypeCitySortOption.RequestTypeAsc => Query.OrderBy(rt => rt.RequestType),
                    RequestTypeCitySortOption.RequestTypeDesc => Query.OrderByDescending(rt => rt.RequestType),
                    RequestTypeCitySortOption.AR_RequestTypeAsc => Query.OrderBy(rt => rt.Ar_RequestType),
                    RequestTypeCitySortOption.AR_RequestTypeDesc => Query.OrderByDescending(rt => rt.Ar_RequestType),
                    RequestTypeCitySortOption.IsActiveAsc => Query.OrderBy(rt => rt.IsActive),
                    RequestTypeCitySortOption.IsActiveDesc => Query.OrderByDescending(rt => rt.IsActive),

                                _ => Query
                };
            }

            return await Query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(rt => rt.City)  // Include related City
                .ToListAsync();
        }

        public async Task UpdateRequestTypeCityAsync(RequestTypeCity requestTypeCity)
        {
            //// Validate input
            // Validate input
            if (requestTypeCity == null)
            {
                throw new ArgumentNullException(nameof(requestTypeCity));
            }
            if (requestTypeCity.RequestType == "Direct Delivery")
            {
                requestTypeCity.RequestTypeKey = "Direct";
            }
            else if (requestTypeCity.RequestType == "Drop off Point")
            {
                requestTypeCity.RequestTypeKey = "Dropoff";
            }
            else
            {
                requestTypeCity.RequestTypeKey = "Pickup";
            }

            _dbContext.RequestTypeCity.Update(requestTypeCity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RequestTypeCity?> GetRequestTypeCityByNameAsync(string? requestTypeName)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(requestTypeName))
                return null;  // Return null if the input is invalid

            // Use null-conditional operator to prevent dereferencing a null reference
            return await _dbContext.RequestTypeCity
                .SingleOrDefaultAsync(rt => rt.RequestType != null &&
                                             rt.RequestType.Equals(requestTypeName, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<int> GetTotalRequestTypeCityCountAsync(string? searchTerm,string? filterCriteria)
        {
            var Query = _dbContext.RequestTypeCity
                .Include(rt => rt.City)
                .Include(rt => rt.Zones)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Query = Query.Where(rt => rt.RequestType != null && rt.RequestType.Contains(searchTerm) ||
                                    rt.RequestTypeKey != null && rt.RequestTypeKey.Contains(searchTerm) ||
                                    rt.City != null && rt.City.CityName != null && rt.City.CityName.Contains(searchTerm) ||
                                    rt.Zones != null && rt.Zones.ZoneName != null && rt.Zones.ZoneName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                Query = Query.Where(rt => rt.RequestType != null && rt.RequestType.Contains(filterCriteria) ||
                                    rt.RequestTypeKey != null && rt.RequestTypeKey.Contains(filterCriteria) ||
                                    rt.City != null && rt.City.CityName != null && rt.City.CityName.Contains(filterCriteria) ||
                                    rt.Zones != null && rt.Zones.ZoneName != null && rt.Zones.ZoneName.Contains(filterCriteria));
            }

            return await Query.CountAsync();
        }

        public async Task<byte[]> ExportRequestTypeCityToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var RequestTypeCity = await _dbContext.RequestTypeCity.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RequestTypeCity");

            // Adding header row
            worksheet.Cells[1, 1].Value = "CityId";
            worksheet.Cells[1, 2].Value = "ZoneId";
            worksheet.Cells[1, 3].Value = "RequestType";
            worksheet.Cells[1, 4].Value = "AR_RequestType";
            worksheet.Cells[1, 5].Value = "IsActive";
            worksheet.Cells[1, 6].Value = "CreatedBy";
            worksheet.Cells[1, 7].Value = "CreatedDate";
            worksheet.Cells[1, 8].Value = "ModifiedBy";
            worksheet.Cells[1, 9].Value = "ModifiedDate";
            worksheet.Cells[1, 10].Value = "RequestTypeKey";



            // Adding data rows
            //int row = 2;
            //foreach (var point in RequestTypeCity)
           for(int i=0;i<RequestTypeCity.Count;i++)
            {
                var point = RequestTypeCity[i];

                worksheet.Cells[i + 2, 1].Value = point.CityId;
                worksheet.Cells[i + 2, 2].Value = point.ZoneId;
                worksheet.Cells[i + 2, 3].Value = point.RequestType;
                worksheet.Cells[i + 2, 4].Value = point.Ar_RequestType;
                worksheet.Cells[i + 2, 5].Value = point.IsActive;
                worksheet.Cells[i + 2, 6].Value = point.CreatedBy;
                worksheet.Cells[i + 2, 7].Value = point.CreatedDate;
                worksheet.Cells[i + 2, 8].Value = point.ModifiedBy;
                worksheet.Cells[i + 2, 9].Value = point.ModifiedDate;
                worksheet.Cells[i + 2, 10].Value = point.RequestTypeKey;

                //row++;
            }
           worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();  // Return the byte array of the Excel file

        }

        public async Task<bool> CheckRequestTypeCityExistingAsync(int cityId, string? requestType)
        {
            if (string.IsNullOrEmpty(requestType))
            { 
                return false;
            }
            return await _dbContext.RequestTypeCity
                .AnyAsync(rtc => rtc.CityId == cityId && rtc.RequestType == requestType);
        }
    }
}
