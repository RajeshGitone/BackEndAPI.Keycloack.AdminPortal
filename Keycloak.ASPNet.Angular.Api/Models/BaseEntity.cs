namespace Keycloak.ASPNet.Angular.Api.Models
{
    public abstract class BaseEntity
    {
        public abstract object GetIdentifier(); // Models can implement their own identifier logic
    }
}