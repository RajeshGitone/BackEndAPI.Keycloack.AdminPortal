using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBrandInterface
    {
        Task<IEnumerable<Brand>> GetBrandByIdAsync(int Id);
    }
}
