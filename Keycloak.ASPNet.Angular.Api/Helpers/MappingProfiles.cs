using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.CategoryPointsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.ChatBot;
using Keycloak.ASPNet.Angular.Api.DTOs.CityDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.ZoneDTO;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.DTOs.RescheduleReasonDTO;
using Keycloak.ASPNet.Angular.Api.Models.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.Lookup_ValuesDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.PromotionTypesDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestStagesDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RedeemPartnersDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.BusinessHoursDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.IssueTrackTypesDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.DeActivationReasonDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.TextTranslationsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_OptionsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_QandADTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestTypeCityDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RoleRequestTypeMappingDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.PushNotificationInfosDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.UsersDTO;

namespace Keycloak.ASPNet.Angular.Api.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // City mappings
            CreateMap<City, CityDto>()
                .ReverseMap();

            CreateMap<CreateCityDto, City>()
                .ReverseMap();

            CreateMap<UpdateCityDto, City>()
                .ReverseMap();

            // Zone mappings
            CreateMap<Zones, ZoneDto>()
                .ForMember(z => z.CityName, o => o.MapFrom(s => s.City != null ? s.City.CityName : null))
                .ReverseMap();

            CreateMap<CreateZoneDto, Zones>()
                .ReverseMap();

            CreateMap<UpdateZoneDto, Zones>()
                .ReverseMap();

            // Category mappings
            CreateMap<Categories, CategoryDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null))
                .ForMember(dest => dest.ZoneName, opt => opt.MapFrom(src => src.Zones != null ? src.Zones.ZoneName : null))
                .ReverseMap();

            CreateMap<CreateCategoryDto, Categories>()
                .ReverseMap();

            CreateMap<UpdateCategoryDto, Categories>()
                .ReverseMap();


            // ----------------- RequestStages Mappings -----------------
            CreateMap<RequestStages, RequestStagesDto>()
                .ForMember(dest => dest.ChStatus, opt => opt.MapFrom(src => src.StatusInfo != null ? src.StatusInfo.ChStatus : null))
                .ReverseMap();

            CreateMap<CreateRequestStagesDto, RequestStages>().ReverseMap();
            CreateMap<UpdateRequestStagesDto, RequestStages>().ReverseMap();


            // CategoryPoints mappings
            CreateMap<CategoryPoints, CategoryPointsDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null))
                .ForMember(dest => dest.ZoneName, opt => opt.MapFrom(src => src.Zones != null ? src.Zones.ZoneName : null))
                .ForMember(dest => dest.CatName, opt => opt.MapFrom(src => src.Categories != null ? src.Categories.CatDesc : null))
                .ReverseMap();

            CreateMap<CreateCategoryPointsDto, CategoryPoints>()
                .ReverseMap();

            CreateMap<UpdateCategoryPointsDto, CategoryPoints>()
                .ReverseMap();

            // ---- Chatbot_Messages Mapping ----
            CreateMap<Chatbot_Messages, ChatbotMessageDto>()
                .ReverseMap(); // Automatically maps from ChatbotMessageDto to Chatbot_Messages

            CreateMap<CreateChatbotMessageDto, Chatbot_Messages>()
                .ReverseMap(); // Automatically maps from Chatbot_Messages to CreateChatbotMessageDto

            CreateMap<UpdateChatbotMessageDto, Chatbot_Messages>()
                .ReverseMap(); // Automatically maps from Chatbot_Messages to UpdateChatbotMessageDto

            // ---- Chatbot_Roles Mapping ----
            // Map from Chatbot_Roles to ChatbotRoleDto
            CreateMap<Chatbot_Roles, Chatbot_RoleDto>()
                //.ForMember(z => z.En_AgentMobile, o => o.MapFrom(s => s.EnAgentInfo.AgentMobile == '1' ? s.EnAgentInfo.CcNumber : null))
                //.ForMember(z => z.Ar_AgentMobile, o => o.MapFrom(s => s.ArAgentInfo.AgentMobile == 4 ? s.ArAgentInfo.CcNumber : null))
                //.ForMember(z => z.Hi_AgentMobile, o => o.MapFrom(s => s.HiAgentInfo != null ? s.HiAgentInfo.CcNumber : null))
                .ReverseMap();

            CreateMap<AgentInfo, AgentInfo>()
    .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile)); // Map properties as required

            //// Map ChatbotRole to ChatbotRoleDto, ensuring AgentInfo objects are properly mapped to AgentInfoDto
            //CreateMap<Chatbot_Roles, ChatbotRoleDto>()
            //    .ForMember(dest => dest.EnAgentInfo, opt => opt.MapFrom(src => src.EnAgentInfo))
            //    .ForMember(dest => dest.ArAgentInfo, opt => opt.MapFrom(src => src.ArAgentInfo))
            //    .ForMember(dest => dest.HiAgentInfo, opt => opt.MapFrom(src => src.HiAgentInfo));

            CreateMap<ChatbotRoles, ChatbotRolesDto>().ReverseMap(); 
            // Mapping from CreateChatbotRoleDto to Chatbot_Roles
            CreateMap<CreateChatbotRoleDto, ChatbotRoles>()
                //.ForMember(dest => dest.EnAgentInfo, opt => opt.MapFrom(src => src.EnAgentInfoId != null ? new AgentInfo { AgentId = src.EnAgentInfoId.Value } : null)) // Assuming AgentInfoId is a foreign key
                //.ForMember(dest => dest.ArAgentInfo, opt => opt.MapFrom(src => src.ArAgentInfoId != null ? new AgentInfo { AgentId = src.ArAgentInfoId.Value } : null))
                //.ForMember(dest => dest.HiAgentInfo, opt => opt.MapFrom(src => src.HiAgentInfoId != null ? new AgentInfo { AgentId = src.HiAgentInfoId.Value } : null))
                .ReverseMap(); // Maps from Chatbot_Roles to CreateChatbotRoleDto

            // Mapping from UpdateChatbotRoleDto to Chatbot_Roles
            CreateMap<UpdateChatbotRoleDto, ChatbotRoles>()
                //.ForMember(dest => dest.EnAgentInfo, opt => opt.MapFrom(src => src.EnAgentInfoId != null ? new AgentInfo { AgentId = src.EnAgentInfoId.Value } : null)) // Same as Create
                //.ForMember(dest => dest.ArAgentInfo, opt => opt.MapFrom(src => src.ArAgentInfoId != null ? new AgentInfo { AgentId = src.ArAgentInfoId.Value } : null))
                //.ForMember(dest => dest.HiAgentInfo, opt => opt.MapFrom(src => src.HiAgentInfoId != null ? new AgentInfo { AgentId = src.HiAgentInfoId.Value } : null))
                .ReverseMap(); // Maps from Chatbot_Roles to UpdateChatbotRoleDto


            CreateMap<Banks, BankDto>()
                    .ReverseMap();  // Automatically maps from BankDto to Bank

            // Mapping from CreateBankDto to Bank
            CreateMap<CreateBankDto, Banks>()
                .ReverseMap();  // Automatically maps from Bank to CreateBankDto

            // Mapping from UpdateBankDto to Bank
            CreateMap<UpdateBankDto, Banks>()
                .ReverseMap();  // Automatically maps from Bank to UpdateBankDto
                                // RejectedReason mappings
                                // Ignore LineID for Create operation
                                // ----------------- RejectedReason Mappings -----------------
            CreateMap<CreateRejectedReasonsDto, Rejectedreasons>().ReverseMap();
            CreateMap<UpdateRejectedReasonsDto, Rejectedreasons>().ReverseMap();

            // ----------------- RescheduleReason Mappings -----------------
            CreateMap<CreateRescheduleReasonDto, RescheduleReason>().ReverseMap();
            CreateMap<UpdateRescheduleReasonDto, RescheduleReason>().ReverseMap();
            CreateMap<RescheduleReason, RescheduleReasonDto>().ReverseMap();

            // ----------------- LookUp_Header Mappings -----------------
            CreateMap<CreateLookup_HeaderDto, LookUp_Header>().ReverseMap();
            CreateMap<UpdateLookup_HeaderDto, LookUp_Header>().ReverseMap();
            CreateMap<LookUp_Header, Lookup_HeaderDto>().ReverseMap();

            // ----------------- LookUpValues Mappings -----------------
            CreateMap<CreateLookUpValuesDto, LookUp_Values>().ReverseMap();
            CreateMap<UpdateLookUpValuesDto, LookUp_Values>().ReverseMap();
            CreateMap<LookUp_Values, LookUpValuesDto>().ReverseMap();
            // ----------------- StatusInfo Mappings -----------------
            CreateMap<CreateStatusInfoDto, StatusInfo>().ReverseMap();
            CreateMap<UpdateStatusInfoDto, StatusInfo>().ReverseMap();
            CreateMap<StatusInfo, StatusInfoDto>().ReverseMap();

            // ----------------- SmartSort_Roles Mappings -----------------

            // Map from CreateSmartSortRoleDto to SmartSort_Roles
            CreateMap<CreateSmartSortRoleDto, SmartSort_Roles>()
               
                .ReverseMap(); // Map from SmartSort_Roles to CreateSmartSortRoleDto

            // Map from UpdateSmartSortRoleDto to SmartSort_Roles
            CreateMap<UpdateSmartSortRoleDto, SmartSort_Roles>()
                
                .ReverseMap(); // Map from SmartSort_Roles to UpdateSmartSortRoleDto

            // Map from SmartSort_Roles to SmartSortRolesDto
            CreateMap<SmartSort_Roles, SmartSortRolesDto>()
               
               .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null))
                .ReverseMap(); // Map from SmartSortRolesDto to SmartSort_Roles

            // ----------------- PromotionTypes Mappings -----------------

            // Map from CreatePromotionTypeDto to PromotionTypes
            CreateMap<CreatePromotionTypeDto, PromotionTypes>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId)) // If there's a CityId in Create DTO
                .ReverseMap(); // Map from PromotionTypes to CreatePromotionTypeDto

            // Map from UpdatePromotionTypeDto to PromotionTypes
            CreateMap<UpdatePromotionTypeDto, PromotionTypes>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId)) // If there's a CityId in Update DTO
                .ReverseMap(); // Map from PromotionTypes to UpdatePromotionTypeDto

            // Map from PromotionTypes to PromotionTypesDto
            CreateMap<PromotionTypes, PromotionTypeDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null)) // Mapping CityName from City model
                .ReverseMap(); // Map from PromotionTypesDto to PromotionTypes


            // ----------------- OnBoardingScreenImages Mappings -----------------
            CreateMap<CreateOnBoardingScreenImagesDto, OnBoardingScreenImages>()
               .ReverseMap();

            CreateMap<UpdateOnBoardingScreenImagesDto, OnBoardingScreenImages>()
                .ReverseMap();

            CreateMap<OnBoardingScreenImages, OnBoardingScreenImagesDto>()
                .ReverseMap();

            // Map from CreateRedeemPartnerDto to RedeemPartners
            CreateMap<CreateRedeemPartnersDto, RedeemPartners>()
                .ForMember(dest => dest.CityID, opt => opt.MapFrom(src => src.CityID))  // Mapping CityId
                .ForMember(dest => dest.ZoneID, opt => opt.MapFrom(src => src.ZoneID))  // Mapping ZoneId
                .ReverseMap(); // Map from RedeemPartners to CreateRedeemPartnerDto

            // Map from UpdateRedeemPartnerDto to RedeemPartners
            CreateMap<UpdateRedeemPartnersDto, RedeemPartners>()
                .ForMember(dest => dest.CityID, opt => opt.MapFrom(src => src.CityID))  // Mapping CityId
                .ForMember(dest => dest.ZoneID, opt => opt.MapFrom(src => src.ZoneID))  // Mapping ZoneId
                .ReverseMap(); // Map from RedeemPartners to UpdateRedeemPartnerDto

            // Map from RedeemPartners to RedeemPartnerDto (for read operations)
            CreateMap<RedeemPartners, RedeemPartnersDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null)) // Mapping CityName from City model
                .ForMember(dest => dest.ZoneName, opt => opt.MapFrom(src => src.Zones != null ? src.Zones.ZoneName : null)) // Mapping ZoneName from Zone model
                .ReverseMap(); // Map from RedeemPartnerDto to RedeemPartners

            // ----------------- BusinessHours Mappings -----------------
            // BusinessHours Mappings
            // Map from CreateBusinessHoursDto to BusinessHours
            CreateMap<CreateBusinessHoursDto, BusinessHours>()
               // .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))  // Ensure UserId is mapped correctly from DTO
                .ReverseMap(); // Reverse Map from BusinessHours to CreateBusinessHoursDto

            // Map from UpdateBusinessHoursDto to BusinessHours
            CreateMap<UpdateBusinessHoursDto, BusinessHours>()
               // .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))  // Ensure UserId is mapped correctly from DTO
                .ReverseMap(); // Reverse Map from BusinessHours to UpdateBusinessHoursDto

            // Map from BusinessHours to BusinessHoursDto, including User's FullName
            CreateMap<BusinessHours, BusinessHoursDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Users != null ? src.Users.FullName : null)) // Mapping FullName from User model
                .ReverseMap(); // Reverse Map from BusinessHoursDto to BusinessHours

            // ----------------- Issue Track Types Mappings -----------------
            CreateMap<CreateIssueTrackTypesDto, IssueTrackTypes>()
               .ReverseMap();

            CreateMap<UpdateIssueTrackTypesDto, IssueTrackTypes>()
                .ReverseMap();

            CreateMap<IssueTrackTypes, IssueTrackTypesDto>()
                .ReverseMap();

            // ----------------- DeActivationReasons Mappings -----------------

            // Map from CreateDeActivationReasonDto to DeActivationReasons
            CreateMap<CreateDeActivationReasonDto, DeActivationReasons>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId)) // Map CityId from DTO
                .ReverseMap(); // Reverse map from DeActivationReasons to CreateDeActivationReasonDto

            // Map from UpdateDeActivationReasonDto to DeActivationReasons
            CreateMap<UpdateDeActivationReasonDto, DeActivationReasons>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId)) // Map CityId from DTO
                .ReverseMap(); // Reverse map from DeActivationReasons to UpdateDeActivationReasonDto

            // Map from DeActivationReasons to DeActivationReasonDto (for CityId and CityName)
            CreateMap<DeActivationReasons, DeActivationReasonDto>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId)) // Map CityId
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null)) // Map CityName from related City model
                .ReverseMap(); // Reverse map from DeActivationReasonDto to DeActivationReasons
                    
            // ----------------- RequestInstructions Mappings -----------------
                 // Map from CreateRequestInstructionsDto to RequestInstructions
            CreateMap<CreateRequestInstructionsDto, RequestInstructions>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId))
                .ForMember(dest => dest.CreatedDateTime, opt => opt.MapFrom(src => DateTime.Now)) // Set CreatedDateTime to current date/time
                .ReverseMap();

            // Map from UpdateRequestInstructionsDto to RequestInstructions
            CreateMap<UpdateRequestInstructionsDto, RequestInstructions>()
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId))
                .ReverseMap();

            // Map from RequestInstructions to RequestInstructionsDto
            CreateMap<RequestInstructions, RequestInstructionsDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null)) // Map CityName
                .ReverseMap();

            // ----------------- BusinessPromoCodes Mappings -----------------

            // Map from CreateBusinessPromoCodeDto to BusinessPromoCodes
            CreateMap<CreateBusinessPromoCodesDTO, BusinessPromoCodes>().ReverseMap();

            // Map from UpdateBusinessPromoCodeDto to BusinessPromoCodes
            CreateMap<UpdateBusinessPromoCodesDTO, BusinessPromoCodes>().ReverseMap();

            // Map from BusinessPromoCodes to BusinessPromoCodesDto
            CreateMap<BusinessPromoCodes, BusinessPromoCodesDTO>()
                 .ForMember(dest => dest.PromotionName,opt => opt.MapFrom(src => src.PromotionTypes != null ? src.PromotionTypes.PromotionName : null))
                 .ReverseMap();
            // Mapping from AppDownloads to AppDownloadsDto
            CreateMap<AppDownloads, AppDownloadsDto>()
                .ReverseMap();  // Automatically maps from AppDownloadsDto to AppDownloads

            // Mapping from CreateAppDownloadsDto to AppDownloads
            CreateMap<CreateAppDownloadsDto, AppDownloads>()
                .ReverseMap();  // Automatically maps from AppDownloads to CreateAppDownloadsDto

            // Mapping from UpdateAppDownloadsDto to AppDownloads
            CreateMap<UpdateAppDownloadsDto, AppDownloads>()
                .ReverseMap();   // Automatically maps from AppDownloads to UpdateAppDownloadsDto

            // ----------------- TextTranslations Mappings -----------------

            CreateMap<TextTranslations, TextTranslationsDto>().ReverseMap();  // Automatically maps from AppDownloadsDto to AppDownloads

            // Mapping from CreateTextTranslationsDto to TextTranslationsDto
            CreateMap<CreateTextTranslationsDto, TextTranslations>()
                .ReverseMap();

            // Mapping from UpdateTextTranslationsDto to TextTranslationsDto
            CreateMap<UpdateTextTranslationsDto, TextTranslations>()
                .ReverseMap();

            //// ----------------- Chatbot_Options Mappings -----------------
            CreateMap<Chatbot_Options, Chatbot_OptionsDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.chatbot_Roles != null ? src.chatbot_Roles.RoleName : null))
                .ReverseMap();

            CreateMap<CreateChatbot_OptionsDto, Chatbot_Options>().ReverseMap();
            CreateMap<UpdateChatbot_OptionsDto, Chatbot_Options>().ReverseMap();

            //// ----------------- Chatbot_QandA Mappings -----------------
            CreateMap<Chatbot_QandA, Chatbot_QandADto>()
                .ForMember(dest => dest.OptionName, opt => opt.MapFrom(src => src.Chatbot_Options != null ? src.Chatbot_Options.OptionName : null))
                .ReverseMap();

            CreateMap<CreateChatbot_QandADto, Chatbot_QandA>().ReverseMap();
            CreateMap<UpdateChatbot_QandADto, Chatbot_QandA>().ReverseMap();

            //// ----------------- RequestTypeCity Mappings -----------------
            CreateMap<RequestTypeCity, RequestTypeCityDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City !=null ? src.City.CityName : null))
                .ForMember(dest => dest.ZoneName, opt =>opt.MapFrom(src => src.Zones != null ? src.Zones.ZoneName : null))
                .ReverseMap();

            CreateMap<CreateRequestTypeCityDto, RequestTypeCity>().ReverseMap();
            CreateMap<UpdateRequestTypeCityDto,RequestTypeCity>().ReverseMap();

            //// ----------------- RoleRequestTypeMapping Mappings -----------------
            //CreateMap<Role_RequestTypeMappings, RoleRequestTypeMappingDto>()
            //    .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.SmartSort_Roles != null ? src.SmartSort_Roles.RoleName : null))
            //    .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.RequestTypeCity != null ? src.RequestTypeCity.CityId : null))
            //    .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null))
            //    .ReverseMap();

            CreateMap<Role_RequestTypeMappings, RoleRequestTypeMappingDto>()
           .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.SmartSort_Roles != null ? src.SmartSort_Roles.RoleName : null))
           .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.SmartSort_Roles != null ? src.SmartSort_Roles.CityId : 0))  // Default to 0
           .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.SmartSort_Roles.City != null ? src.SmartSort_Roles.City.CityName : null))
           .ForMember(dest => dest.RequestTypeCityName,opt => opt.MapFrom(src => src.RequestTypeCity != null ? src.RequestTypeCity.RequestType : null ))
           .ReverseMap();

            CreateMap<CreateRoleRequestTypeMappingDto, Role_RequestTypeMappings>().ReverseMap();
            CreateMap<UpdateRoleRequestTypeMappingDto, Role_RequestTypeMappings>().ReverseMap();


            CreateMap<BusinessHoursList, BusinessHoursListDto>()
                .ReverseMap();

            //// ----------------- UserTypeHistories Mappings -----------------
            CreateMap<UserTypeHistories,UserTypeHistoriesDto>().ReverseMap();
            //.ForMember(dest => dest.Name_Readonly, opt => opt.MapFrom(src => src.Requestor != null ? src.Requestor.FullName : null))
            //.ForMember(dest => dest.ReqSubType_Readonly, opt => opt.MapFrom(src => src.SmartSort_Roles != null ? src.SmartSort_Roles.RoleName : null))
            //.ForMember(dest => dest.Collector_Readonly, opt => opt.MapFrom(src => src.Collector != null ? src.Collector.FullName : null))

            //// ----------------- BrandList Mappings -----------------
            CreateMap<BrandList, BrandListDto>().ReverseMap();

            //// ----------------- BrandSubCategory Mappings -----------------
            CreateMap<BrandSubCategory, BrandSubCategoryDto>();//.ReverseMap();

            //// ----------------- BrandSubCategoryList Mappings -----------------
            CreateMap<BrandSubCategoryList, BrandSubCategoryListDto>();//.ReverseMap();

            //// ----------------- Brand Mappings -----------------
            CreateMap<Brand, BrandDto>();//.ReverseMap();

            //// ----------------- TrackRequests Mappings -----------------
            CreateMap<TrackRequests, TrackRequestsDto>()
                .ForMember(dest => dest.ChStatus,opt => opt.MapFrom(src => src.statusInfo != null ? src.statusInfo.ChStatus : null))
                .ReverseMap();

            //// ----------------- Rating Mappings -----------------
            CreateMap<Rating, RatingDto>();//.ReverseMap();

            //// ----------------- UsersDeviceVersionHistory Mappings -----------------
            CreateMap<UsersDeviceVersionHistory, UsersDeviceVersionHistoryDto>();//.ReverseMap();

            //// ----------------- Notification_History Mappings -----------------
            CreateMap<Notification_History, Notification_HistoryDto>()
                .ForMember(dest => dest.FullName,opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.ReqSubType,opt => opt.MapFrom(src => src.User != null ? src.User.ReqSubType : null))
                .ReverseMap();
            //// ----------------- Documents Mappings -----------------
            CreateMap<Documents, DocumentsDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ReverseMap();

            //// ----------------- Vehicles Mappings -----------------
            CreateMap<Vehicles, VehiclesDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.ReqSubType, opt => opt.MapFrom(src => src.User != null ? src.User.ReqSubType : null))
                .ForMember(dest => dest.Zonename, opt => opt.MapFrom(src => src.Zone != null ? src.Zone.ZoneName : null))
                .ReverseMap();
            //// ----------------- ActiveCollectors Mappings -----------------
            CreateMap<ActiveCollectors, ActiveCollectorsDto>().ReverseMap();

            //// ----------------- BusinessHourLogs Mappings -----------------
            CreateMap<BusinessHourLogs, BusinessHourLogsDto>().ReverseMap();

            //// ----------------- AgentInfo Mappings -----------------
            CreateMap<AgentInfo, AgentInfoDto>().ReverseMap();

            //// ----------------- CollectorAssignment Mappings -----------------
            CreateMap<CollectorAssignment, CollectorAssignmentDto>()
                .ForMember(dest => dest.ZoneName, opt => opt.MapFrom(src => src.Zones != null ? src.Zones.ZoneName : null))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Collector != null ? src.Collector.FullName : null))
                .ReverseMap();

            //// ----------------- PushNotificationInfos Mappings -----------------
            CreateMap<PushNotificationInfos, PushNotificationInfosDto>().ReverseMap();
            CreateMap<CreatePushNotificationInfosDto, PushNotificationInfos>().ReverseMap();
            CreateMap<UpdatePushNotificationInfosDto, PushNotificationInfos>().ReverseMap();

            //// ----------------- Users Mappings -----------------
            CreateMap<Users, UsersDto>().ReverseMap();
            CreateMap<CreateUsersDto, Users>().ReverseMap();
            CreateMap<UpdateUsersDto, Users>().ReverseMap();

            //// ----------------- recycle collectors Mappings -----------------
            CreateMap<RecycleCollector, RecycleCollectorDto>().ReverseMap();


            //// ----------------- recycle collectioncenter Mappings -----------------
            CreateMap<RecycleCollectionCenter, RecycleCollectionCenterDto>().ReverseMap();

        }
    }
}
