using Keycloak.ASPNet.Angular.Api.Interfaces.ChatBot_InterFaces;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICityInterfaces CityServices { get; }
        IZoneInterfaces ZoneServices { get; }
        ICategoriesInterface CategoryServices { get; }
        ICategoryPointsInterface CategoryPointsServices { get; } // Add this line
        IChatbotMessagesInterface ChatbotMessageServices { get; }
        IChatbotRolesInterfaces ChatbotRoleServices { get; } // Added this line
        IBanksInterface BanksServices { get; }
        IRejectedReasonsInterface RejectedReasonsServices { get; }
        IRescheduleReasonInterface RescheduleReasonServices { get; }
        ILookUpHeaderInterface LookUpHeaderServices { get; }
        ILookUpValuesInterface LookUpValuesServices { get; }
        IStatusInfoInterface StatusInfoServices { get; }
        ISmartSortRolesInterfaces SmartSortRoleServices { get; }
        IRoleRequestTypeMappingInterfaces RoleRequestTypeMappingsServices { get; }
        IPromotionTypesInterfaces PromotionTypesServices { get; }  

        IRequestTypeCityInterfaces RequestTypeCityServices { get; }
        IOnBoardingScreenImagesInterface OnBoardingScreenImagesServices { get; }
        IRedeemPartnersInterfaces RedeemPartnersServices { get; }
        IBusinessHoursInterfaces BusinessHoursServices { get; }
        IIssueTrackTypesInterface IssueTrackTypesServices { get; }
        IDeActivationReasonsInterfaces DeActivationReasonsServices { get; }
        IRequestInstructionsInterface RequestInstructionsServices { get; }
        IBusinessPromoCodesInterfaces BusinessPromoCodesServices { get; }
        IAppDownloadsInterface AppDownloadsServices { get; }
        IUOMInterfaces UOMsServices { get; }
        ILegalAgreementsInterfaces LegalAgreementsServices { get; }
        ITextTranslationsInterface TextTranslationsServices { get; }
        IRequestStagesInterfaces RequestStagesServices { get; }
        IChatbot_OptionsInterface ChatbotOptionsServices { get; }
        IChatbotQandAInterface ChatbotQandAServices { get; }
        IUsersInterface UsersServices { get; }
        IUserTypeHistoriesInterface UserTypeHistoriesServices { get; }
        IBrandListInterface BrandListServices { get; }
        IBrandSubCategoryListInterface BrandSubCategoryListServices { get; }
        IBrandInterface BrandServices { get; }
        ITrackRequestsInterface TrackRequestsServices { get; }
        IRatingInterface RatingServices { get; }
        IUsersDeviceVersionHistoryInterface UsersDeviceVersionHistoryServices { get; }
        INotification_HistoryInterface Notification_HistoryServices { get; }
        IDocumentsInterface DocumentsServices { get; }
        IVehiclesInterface VehiclesServices { get; }
        IActiveCollectorsInterface ActiveCollectorsServices { get; }
        IBusinessHourLogsInterface BusinessHourLogsServices { get; }
        IActiveCollectionCentreInterface ActiveCollectionCentreServices { get; }
        IAgentInfoInterface AgentInfoServices { get; }
        IBusinessHoursListInterface BusinessHoursListServices { get; }
        ICollectorAssignmentInterface CollectorAssignmentServices { get; }
        IPushNotificationInfosInterface PushNotificationInfosServices { get; }
        IRecycleCollectorInterface RecycleCollectorServices { get; }
        IRecycleCollectionCenterInterface RecycleCollectionCenterServices { get; } 
      

        Task SaveChangesAsync(); // Method to save changes to the database
    }
}
