using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BrandRepository : IBrandInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<BrandRepository> _logger;

        public BrandRepository(ApplicationDBContext dBContext, ILogger<BrandRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<IEnumerable<Brand>> GetBrandByIdAsync(int Id)
        {
            return await _dBContext.Brands.Where(b => b.BrandId == Id).ToListAsync();
        }
    }
}
