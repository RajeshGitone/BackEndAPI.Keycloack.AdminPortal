using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class UserTypeHistoriesRepository : IUserTypeHistoriesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<UserTypeHistoriesRepository> _logger;

        public UserTypeHistoriesRepository(ApplicationDBContext dbContext, ILogger<UserTypeHistoriesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<int> GetUserTypeHistoriesCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.UserTypeHistories.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bp =>
                    bp.UserId.ToString().Contains(searchTerm) ||
                    bp.Name_Readonly.Contains(searchTerm) ||
                    bp.ReqSubType_Readonly.Contains(searchTerm) ||
                    bp.CollectorId.ToString().Contains(searchTerm) ||
                    bp.CollectorName_Readonly.Contains(searchTerm) ||
                    bp.UpdatedDateTime.ToString().Contains(searchTerm)
                );
            }

            // Apply filter criteria
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bp =>
                    bp.UserId.ToString().Contains(filterCriteria) ||
                    bp.Name_Readonly.Contains(filterCriteria) ||
                    bp.ReqSubType_Readonly.Contains(filterCriteria) ||
                    bp.CollectorId.ToString().Contains(filterCriteria) ||
                      bp.CollectorName_Readonly.Contains(filterCriteria) ||
                    bp.UpdatedDateTime.ToString().Contains(filterCriteria)
                );
            }

            // Return the count of filtered records
            return await query.CountAsync();
        }

        public async Task<IEnumerable<UserTypeHistories>> GetUserTypeHistoriesPaginationAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            UserTypeHistoriesSortOption? sortOption = null)
        {
            var query = _dbContext.UserTypeHistories.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bp =>
                    bp.UserId.ToString().Contains(searchTerm) ||
                    bp.Name_Readonly.Contains(searchTerm) ||
                    bp.ReqSubType_Readonly.Contains(searchTerm) ||
                    bp.CollectorId.ToString().Contains(searchTerm) ||
                    bp.CollectorName_Readonly.Contains(searchTerm) ||
                    bp.UpdatedDateTime.ToString().Contains(searchTerm)
                );
            }

            // Apply filter criteria
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bp =>
                    bp.UserId.ToString().Contains(filterCriteria) ||
                    bp.Name_Readonly.Contains(filterCriteria) ||
                    bp.ReqSubType_Readonly.Contains(filterCriteria) ||
                    bp.CollectorId.ToString().Contains(filterCriteria) ||
                      bp.CollectorName_Readonly.Contains(filterCriteria) ||
                    bp.UpdatedDateTime.ToString().Contains(filterCriteria)
                );
            }

            // Apply sorting based on the provided sortOption
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    UserTypeHistoriesSortOption.HistoryIdAsc => query.OrderBy(u => u.HistoryId),
                    UserTypeHistoriesSortOption.HistoryIdDesc => query.OrderByDescending(u => u.HistoryId),
                    UserTypeHistoriesSortOption.UserIdAsc => query.OrderBy(u => u.UserId),
                    UserTypeHistoriesSortOption.UserIdDesc => query.OrderByDescending(u => u.UserId),
                    UserTypeHistoriesSortOption.UserTypeIdAsc => query.OrderBy(u => u.UserTypeId),
                    UserTypeHistoriesSortOption.UserTypeIdDesc => query.OrderByDescending(u => u.UserTypeId),
                    UserTypeHistoriesSortOption.CollectorIdAsc => query.OrderBy(u => u.CollectorId),
                    UserTypeHistoriesSortOption.CollectorIdDesc => query.OrderByDescending(u => u.CollectorId),
                    _ => query
                };
            }

            // Apply pagination (skip and take based on the page and page size)
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }

    //public Task<IEnumerable<UserTypeHistories>> GetUserTypeHistoriesPaginationAsync(
    //    int pageNumber, 
    //    int pageSize, 
    //    string? searchTerm = null, 
    //    string? filterCriteria = null, WeeklyWiseSubcategorySortOption? sortOption = null)
    //{
    //    throw new NotImplementedException();
    //}

    //Task IUserTypeHistoriesInterface.GetUserTypeHistoriesPaginationAsync(int pageNumber, int pageSize, string? searchTerm, string? filterCriteria, UserTypeHistoriesSortOption? sortOption)
    //{
    //    throw new NotImplementedException();
    //}
}

