using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics.Eventing.Reader;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class UsersRepository : IUsersInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<UsersRepository> _logger;

        public UsersRepository(ApplicationDBContext dBContext,ILogger<UsersRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }

        public async Task<Users> CreateUsersAsync(Users users)
        {
            _dbContext.Users.Add(users);
            await _dbContext.SaveChangesAsync();
            return users;
        }

        public async Task DeleteUsersAsync(int UserId)
        {
            var user = await _dbContext.Users.FindAsync(UserId);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<Users?> GetUsersByIDAsync(int UserId)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == UserId);
        }

        public async Task<IEnumerable<Users?>> GetUsersByVersionAsync(string? version)
        {
            List<Users?> user;
            if (string.IsNullOrEmpty(version))
            {
                var version1 = "";
                user = await _dbContext.Users
                    .Where(u => u.AppVersion == version || u.AppVersion == version1).ToListAsync();
            }
            else
            {
                user = await _dbContext.Users
                    .Where(u => u.AppVersion == version).ToListAsync();
            }

            return user;
        }

        public async Task<int> GetUsersCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Users
                .Include(c => c.City)
                .Include(z => z.Zones)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => u.UserId.ToString().Contains(searchTerm) ||
                                    u.UserName.Contains(searchTerm) ||
                                    u.UserType.Contains(searchTerm) ||
                                    u.ReqType.Contains(searchTerm) ||
                                    u.ReqSubType.Contains(searchTerm) ||
                                    u.FullName.Contains(searchTerm) ||
                                    u.Phone.Contains(searchTerm) ||
                                    u.City.CityName.Contains(searchTerm) ||
                                    u.Zones.ZoneName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(u => u.UserId.ToString().Contains(filterCriteria) ||
                                    u.UserName.Contains(filterCriteria) ||
                                    u.UserType.Contains(filterCriteria) ||
                                    u.ReqType.Contains(filterCriteria) ||
                                    u.ReqSubType.Contains(filterCriteria) ||
                                    u.FullName.Contains(filterCriteria) ||
                                    u.Phone.Contains(filterCriteria) ||
                                    u.City.CityName.Contains(filterCriteria) ||
                                    u.Zones.ZoneName.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Users>> GetUsersPaginationAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            UsersSortOption? sortOption = null)
        {
            var query = _dbContext.Users
                .Include(c => c.City)
                .Include(z => z.Zones)
                .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => u.UserId.ToString().Contains(searchTerm) ||
                                    u.UserName.Contains(searchTerm) ||
                                    u.UserType.Contains(searchTerm) ||
                                    u.ReqType.Contains(searchTerm) ||
                                    u.ReqSubType.Contains(searchTerm) ||
                                    u.FullName.Contains(searchTerm) ||
                                    u.Phone.Contains(searchTerm) ||
                                    u.City.CityName.Contains(searchTerm) ||
                                    u.Zones.ZoneName.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(u => u.UserId.ToString().Contains(filterCriteria) ||
                                    u.UserName.Contains(filterCriteria) ||
                                    u.UserType.Contains(filterCriteria) ||
                                    u.ReqType.Contains(filterCriteria) ||
                                    u.ReqSubType.Contains(filterCriteria) ||
                                    u.FullName.Contains(filterCriteria) ||
                                    u.Phone.Contains(filterCriteria) ||
                                    u.City.CityName.Contains(filterCriteria) ||
                                    u.Zones.ZoneName.Contains(filterCriteria));
            }

            if(sortOption.HasValue)
            {
                query = sortOption.Value switch
                { 
                    UsersSortOption.UserIdAsc => query.OrderBy(u => u.UserId),
                    UsersSortOption.UserIdDesc => query.OrderByDescending(u => u.UserId),
                    UsersSortOption.CustTypeAsc => query.OrderBy(u => u.CustType),
                    UsersSortOption.CustTypeDesc => query.OrderByDescending(u => u.CustType),
                    UsersSortOption.UserTypeAsc => query.OrderBy(u => u.UserType),
                    UsersSortOption.UserTypeDesc => query.OrderByDescending(u => u.UserType),
                    UsersSortOption.ReqTypeAsc => query.OrderBy(u => u.ReqType),
                    UsersSortOption.ReqTypeDesc => query.OrderByDescending(u => u.ReqType),
                    UsersSortOption.ReqSubTypeAsc => query.OrderBy(u => u.ReqSubType),
                    UsersSortOption.ReqSubTypeDesc => query.OrderByDescending(u => u.ReqSubType),
                    UsersSortOption.FullNameAsc => query.OrderBy(u => u.FullName),
                    UsersSortOption.FullNameDesc => query.OrderByDescending(u => u.FullName),
                    _=> query
                };
            }
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task UpdateUsersAsync(Users users)
        {
            _dbContext.Users.Update(users);
            await _dbContext.SaveChangesAsync();

        }
    }
}
