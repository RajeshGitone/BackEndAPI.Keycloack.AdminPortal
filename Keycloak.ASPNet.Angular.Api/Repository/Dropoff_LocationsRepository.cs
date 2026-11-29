using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class Dropoff_LocationsRepository : IDropoff_LocationsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<Dropoff_LocationsRepository> _logger;

        public Dropoff_LocationsRepository(ApplicationDBContext dbContext,ILogger<Dropoff_LocationsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }
        public Task<bool> CheckDropoff_LocationsExistsAsync(string? LocationName)
        {
            throw new NotImplementedException();
        }

        public Task<Dropoff_Locations> CreateDropoff_LocationsAsync(Dropoff_Locations dropOfLocations)
        {
            throw new NotImplementedException();
        }

        public Task DeleteDropoff_LocationsAsync(int locId)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ExportDropoff_LocationsToExcelAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Dropoff_Locations> GetDropoff_LocationsByIdAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Dropoff_Locations>> GetDropoff_LocationsByNameAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            Dropoff_LocationsSortOption? sortOption = null)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetTotalDropoff_LocationsCountAsync(string? searchTerm, string? filterCriteria)
        {
            throw new NotImplementedException();
        }

        public Task<object> ImportDropoff_LocationsFromExcelAsync(IFormFile file)
        {
            throw new NotImplementedException();
        }

        public Task UpdateDropoff_LocationsAsync(Dropoff_Locations dropOfLocations)
        {
            throw new NotImplementedException();
        }
    }
}
