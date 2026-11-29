using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Keycloak.ASPNet.Angular.Api.Errors;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Repository;
using Keycloak.ASPNet.Angular.Api.UnitofWork;

namespace Keycloak.ASPNet.Angular.Api.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register application services with the dependency injection container
            services.AddScoped<IUnitOfWork,UnitOfWork>();
            //services.AddScoped<ICategoryInterfaces, CategoryRepository>();
            //services.AddScoped<ICategoryPointsInterfaces, CategoryPointsRepository>();
            //services.AddScoped<IRequestTypeCityInterfaces, RequestTypeCityRepository>();
            //services.AddScoped<ISmartSortRolesInterfaces, SmartSortRolesRepository>();
            //services.AddScoped<IRole_RequestTypeMappingsInterfaces, RoleRequestTypeMappingsRepository>();
            //services.AddScoped<IPromotionTypesInterfaces, PromotionTypesRepository>();
            //services.AddScoped<IChatbotMessagesInterface, ChatbotMessagesRepository>();
            //services.AddScoped<IChatbotOptionsInterface, ChatbotOptionsRepository>();
            //services.AddScoped<IChatbotRolesInterface, ChatbotRolesRepository>();
            //services.AddScoped<IChatbotQandAInterface, ChatbotQandARepository>();
            //services.AddScoped<ILookUpHeaderInterface, LookUpHeaderRepository>();
            //services.AddScoped<ILookUpValuesInterface, LookUpValuesRepository>();
            //services.AddScoped<IOnBoardingScreenImagesInterfaces, OnBoardingScreenImagesRepository>();

            // Customize the API behavior for model validation responses
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(e => e.Value?.Errors.Count > 0) // Null-check before accessing Errors
                        .SelectMany(x => x.Value?.Errors ?? Enumerable.Empty<ModelError>()) // Handle null Value safely
                        .Select(x => x.ErrorMessage)
                        .ToArray();

                    var errorResponse = new ApiValidationErrorResponse
                    {
                        Errors = errors
                    };

                    // Return a BadRequest response with the validation errors
                    return new BadRequestObjectResult(errorResponse);
                };
            });

            return services;
        }
    }
}
