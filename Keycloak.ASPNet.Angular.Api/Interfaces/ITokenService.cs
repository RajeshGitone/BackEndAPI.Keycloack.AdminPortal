namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(string userName, string userType, string reqType, string reqSubType);
    }
}
