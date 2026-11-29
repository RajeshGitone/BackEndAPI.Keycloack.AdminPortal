using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    internal class Result : BusinessPromoCodes
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}