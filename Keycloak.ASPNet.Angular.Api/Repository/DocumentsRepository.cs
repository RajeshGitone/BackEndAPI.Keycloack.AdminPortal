using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class DocumentsRepository : IDocumentsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<DocumentsRepository> _logger;

        public DocumentsRepository(ApplicationDBContext dBContext,ILogger<DocumentsRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<Documents> GetDocumentsByIdAsync(int Id)
        {
            return _dbContext.Documents
                .Include(u => u.User)
                .FirstOrDefaultAsync(u => u.DocumentId == Id);  // Corrected to filter by DocumentId

        }

        //public async Task<int> GetDocumentsCountAsync()
        //{
        //    return await _dbContext.Documents.CountAsync();
        //}

        public async Task<IEnumerable<Documents>> GetDocumentsPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null,
            DocumentsSortOption? sortOption = null)
        {
            var query = _dbContext.Documents
                .Include(u => u.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(
                    d => d.UserID.ToString().Contains(searchTerm) ||
                    d.User.FullName.ToString().Contains(searchTerm)||
                    d.FileType.Contains(searchTerm) ||
                    d.Verify.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(
                    d => d.UserID.ToString().Contains(filterCriteria) ||
                    d.User.FullName.ToString().Contains(searchTerm) ||
                    d.FileType.Contains(filterCriteria) ||
                    d.Verify.Contains(filterCriteria));
            }
            if (sortOption.HasValue)
            { 
                query = sortOption switch
                {
                    DocumentsSortOption.DocumentIDAsc => query.OrderBy(d => d.DocumentId),
                    DocumentsSortOption.DocumentIDDesc => query.OrderByDescending(d => d.DocumentId),
                    DocumentsSortOption.UserIDAsc => query.OrderBy(d => d.UserID),
                    DocumentsSortOption.UserIDDesc => query.OrderByDescending(d => d.UserID),
                    DocumentsSortOption.FileTypeAsc => query.OrderBy(d => d.FileType),
                    DocumentsSortOption.FileTypeDesc => query.OrderByDescending(d => d.FileType),
                    _ => query
                };
            }

            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
        public async Task<int> GetDocumentsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Documents
                .Include(u => u.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(
                    d => d.UserID.ToString().Contains(searchTerm) ||
                    d.User.FullName.ToString().Contains(searchTerm) ||
                    d.FileType.Contains(searchTerm) ||
                    d.Verify.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(
                    d => d.UserID.ToString().Contains(filterCriteria) ||
                     d.User.FullName.ToString().Contains(searchTerm) ||
                    d.FileType.Contains(filterCriteria) ||
                    d.Verify.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }
    }
}
