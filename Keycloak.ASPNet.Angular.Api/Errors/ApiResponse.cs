using System;

namespace Keycloak.ASPNet.Angular.Api.Errors
{
    public class ApiResponse
    {
        public ApiResponse(int statusCode, string? message = null) 
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
        }

        private string GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "A Bad Request you had Made",
                401 => "Authorization token is missing.",
                404 => "No records found for the given status.",
                500 => "An Error Occurred",
                _ => "An unknown error occurred." // Provide a default message instead of null
            };
        }

        public int StatusCode { get; set; }
        public string? Message { get; set; } // Ensure Message can be null
    }
}
