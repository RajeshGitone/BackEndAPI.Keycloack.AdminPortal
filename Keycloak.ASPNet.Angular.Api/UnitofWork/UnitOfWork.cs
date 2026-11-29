using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Repository;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Interfaces.ChatBot_InterFaces;


namespace Keycloak.ASPNet.Angular.Api.UnitofWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<CityRepository> _cityRepositoryLogger;
        private readonly ILogger<ZoneRepository> _zoneRepositoryLogger;
        private readonly ILogger<CategoryRepository> _categoryRepositoryLogger;
        private readonly ILogger<CategoryPointsRepository> _categoryPointsRepositoryLogger;
        private readonly ILogger<ChatbotMessagesRepository> _chatbotMessagesRepositoryLogger;
        private readonly ILogger<ChatbotRolesRepository> _chatbotRolesRepositoryLogger;
        private readonly ILogger<BanksRepository> _banksRepositoryLogger;
        private readonly ILogger<RejectedReasonsRepository> _rejectedReasonsRepositoryLogger;
        private readonly ILogger<RescheduleReasonRepository> _rescheduleReasonRepositoryLogger;
        private readonly ILogger<LookUpHeaderRepository> _lookUpHeaderRepositoryLogger;
        private readonly ILogger<LookUpValuesRepository> _lookUpValuesRepositoryLogger;
        private readonly ILogger<StatusInfoRepository> _statusInfoRepositoryLogger;
        private readonly ILogger<SmartSortRolesRepository> _smartSortRoleRepositoryLogger;
        private readonly ILogger<PromotionTypesRepository> _promotionTypesRepositoryLogger;
        private readonly ILogger<RequestTypeCityRepository> _requestTypeCityRepositoryLogger;
        private readonly ILogger<OnBoardingScreenImagesRepository> _onBoardingScreenImagesRepositoryLogger;
        private readonly ILogger<RedeemPartnersRepository> _redeemPartnersRepositoryLogger;
        private readonly ILogger<BusinessHoursRepository> _businessHoursRepositoryLogger;
        private readonly ILogger<IssueTrackTypesRepository> _issueTrackTypesRepositoryLogger;
        private readonly ILogger<DeActivationReasonsRepository> _deactivationReasonsRepositoryLogger;
        private readonly ILogger<RequestInstructionsRepository> _requestInstructionsRepositoryLogger;
        private readonly ILogger<BusinessPromoCodesRepository> _businessPromoCodesRepositoryLogger;
        private readonly ILogger<AppDownloadsRepository> _appDownloadsRepositoryLogger;
        private readonly ILogger<UOMRepository> _uOMRepositoryLogger;
        private readonly ILogger<LegalAgreementsRepository> _legalAgreementsRepositoryLogger;
        private readonly ILogger<TextTranslationsRepository> _textTranslationsRepositoryLogger;
        private readonly ILogger<RequestStagesRepository> _requestStagesRepositoryLogger;
        private readonly ILogger<Chatbot_OptionsRepository> _chatbot_OptionsRepositoryLogger;

        private readonly ILogger<ChatbotQandARepository> _chatbotQandARepositoryLogger;
        private readonly ILogger<RoleRequestTypeMappingRepository> _roleRequestTypeMappingRepositoryLogger;
        private readonly ILogger<BusinessHoursListRepository> _businessHoursListRepositoryLogger;
        private readonly ILogger<UsersRepository> _usersRepositoryLogger;
        private readonly ILogger<UserTypeHistoriesRepository> _userTypeHistoriesRepositoryLogger;
        private readonly ILogger<BrandListRepository> _brandListRepositoryLogger;
        private readonly ILogger<BrandSubCategoryListRepository> _brandSubCategoryListRepositoryLogger;
        private readonly ILogger<BrandRepository> _brandRepositoryLogger;
        private readonly ILogger<TrackRequestsRepository> _trackRequestsRepositoryLogger;
        private readonly ILogger<RatingRepository> _ratingRepositoryLogger;
        private readonly ILogger<UsersDeviceVersionHistoryRepository> _usersDeviceVersionHistoryRepositoryLogger;
        private readonly ILogger<Notification_HistoryRepository> _notification_HistoryRepositoryLogger;
        private readonly ILogger<DocumentsRepository> _documentsLogger;
        private readonly ILogger<VehiclesRepository> _vehiclesRepositoryLogger;
        private readonly ILogger<ActiveCollectorsRepository> _activeCollectorsRepositoryLogger;
        private readonly ILogger<BusinessHourLogsRepository> _businessHourLogsRepositoryLogger;
        private readonly ILogger<ActiveCollectionCentreRepository> _activeCollectionCentreRepositoryLogger;
        private readonly ILogger<AgentInfoRepository> _agentInfoRepositoryLogger;
        private readonly ILogger<CollectorAssignmentRepository> _collectorAssignmentRepositoryLogger;
        private readonly ILogger<PushNotificationInfosRepository> _pushNotificationInfosRepositoryLogger;
        private readonly ILogger<RecycleCollectorsRepository> _recycleCollectorsRepositoryLogger;
        private readonly ILogger<RecycleCollectionCentersRepository> _recycleCollectionCentersRepositoryLogger;





        // Define the properties for services (repositories)
        public ICityInterfaces CityServices { get; }
        public IZoneInterfaces ZoneServices { get; }
        public ICategoriesInterface CategoryServices { get; }
        public ICategoryPointsInterface CategoryPointsServices { get; }
        public IChatbotMessagesInterface ChatbotMessageServices { get; }
        public IChatbotRolesInterfaces ChatbotRoleServices { get; }
        public IBanksInterface BanksServices { get; }
        public IRejectedReasonsInterface RejectedReasonsServices { get; }
        public IRescheduleReasonInterface RescheduleReasonServices { get; }
        public ILookUpHeaderInterface LookUpHeaderServices { get; }
        public ILookUpValuesInterface LookUpValuesServices { get; }
        public IStatusInfoInterface StatusInfoServices { get; }
        public ISmartSortRolesInterfaces SmartSortRoleServices { get; }
        public IRoleRequestTypeMappingInterfaces RoleRequestTypeMappingsServices { get; }
        public IPromotionTypesInterfaces PromotionTypesServices { get; }
        public IRequestTypeCityInterfaces RequestTypeCityServices { get; }
        public IOnBoardingScreenImagesInterface OnBoardingScreenImagesServices { get; }
        public IRequestStagesInterfaces RequestStagesServices { get; }
        public IRedeemPartnersInterfaces RedeemPartnersServices { get; }
        public IBusinessHoursInterfaces BusinessHoursServices { get; }
        public IIssueTrackTypesInterface IssueTrackTypesServices { get; }
        public IDeActivationReasonsInterfaces DeActivationReasonsServices { get; }
        public IRequestInstructionsInterface RequestInstructionsServices { get; }
        public IBusinessPromoCodesInterfaces BusinessPromoCodesServices { get; }
        public IAppDownloadsInterface AppDownloadsServices { get; }
        public IUOMInterfaces UOMsServices { get; }
        public ILegalAgreementsInterfaces LegalAgreementsServices { get; }

        public ITextTranslationsInterface TextTranslationsServices { get; }
        public IRequestStagesInterfaces ResquestStagesServices { get; }
        public IChatbot_OptionsInterface ChatbotOptionsServices { get; }

        public IChatbotQandAInterface ChatbotQandAServices { get; }
        public IBusinessHoursListInterface BusinessHoursListServices { get; }
        public IUsersInterface UsersServices { get; }
        public IUserTypeHistoriesInterface UserTypeHistoriesServices { get; }
        public IBrandListInterface BrandListServices { get; }
        public IBrandSubCategoryListInterface BrandSubCategoryListServices { get; }
        public IBrandInterface BrandServices { get; }
        public ITrackRequestsInterface TrackRequestsServices { get; }
        public IRatingInterface RatingServices { get; }
        public IUsersDeviceVersionHistoryInterface UsersDeviceVersionHistoryServices { get; }
        public INotification_HistoryInterface Notification_HistoryServices { get; }
        public IDocumentsInterface DocumentsServices { get; }
        public IVehiclesInterface VehiclesServices { get; }
        public IActiveCollectorsInterface ActiveCollectorsServices { get; }
        public IBusinessHourLogsInterface BusinessHourLogsServices { get; }
        public IActiveCollectionCentreInterface ActiveCollectionCentreServices { get; }
        public IAgentInfoInterface AgentInfoServices { get; }
        public ICollectorAssignmentInterface CollectorAssignmentServices { get; }
        public IPushNotificationInfosInterface PushNotificationInfosServices { get; }
        public IRecycleCollectorInterface RecycleCollectorServices { get; }
        public IRecycleCollectionCenterInterface RecycleCollectionCenterServices { get; }


        // Constructor to inject dependencies
        public UnitOfWork(ApplicationDBContext dbContext,
                          ILogger<CityRepository> cityRepositoryLogger,
                          ILogger<ZoneRepository> zoneRepositoryLogger,
                          ILogger<CategoryRepository> categoryRepositoryLogger,
                          ILogger<CategoryPointsRepository> categoryPointsRepositoryLogger,
                          ILogger<ChatbotMessagesRepository> chatbotMessagesRepositoryLogger,
                          ILogger<ChatbotRolesRepository> chatbotRolesRepositoryLogger,
                          ILogger<BanksRepository> banksRolesRepositoryLogger,
                          ILogger<RejectedReasonsRepository> rejectedReasonsRepositoryLogger,
                          ILogger<RescheduleReasonRepository> rescheduleReasonRepositoryLogger,
                          ILogger<LookUpHeaderRepository> lookupHeaderRepositoryLogger,
                          ILogger<LookUpValuesRepository> lookUpValuesRepositoryLogger,
                          ILogger<StatusInfoRepository> statusInfoRepositoryLogger,
                          ILogger<SmartSortRolesRepository> smartSortRoleRepositoryLogger,
                          ILogger<PromotionTypesRepository> promotionTypesRepositoryLogger,
                          ILogger<RequestTypeCityRepository> requestTypeCityRepositoryLogger,
                          ILogger<OnBoardingScreenImagesRepository> onBoardingScreenImagesRepositoryLogger,
                          ILogger<RedeemPartnersRepository> redeemPartnersRepositoryLogger,
                          ILogger<BusinessHoursRepository> businessHoursRepositoryLogger,
                          ILogger<IssueTrackTypesRepository> issueTrackTypesRepositoryLogger,
                          ILogger<DeActivationReasonsRepository> deActivationReasonsRepositoryLogger,
                          ILogger<RequestInstructionsRepository> requestInstructionsRepositoryLogger,
                          ILogger<BusinessPromoCodesRepository> businessPromoCodesRepositoryLogger,
                          ILogger<AppDownloadsRepository> appDownloadsRepositoryLogger,
                          ILogger<UOMRepository> uOMRepositoryLogger,
                          ILogger<LegalAgreementsRepository> legalAgreementsRepositoryLogger,
                          ILogger<TextTranslationsRepository> textTranslationsRepositoryLogger,
                           ILogger<RequestStagesRepository> requestStagesRepositoryLogger,
                          ILogger<Chatbot_OptionsRepository> chatbot_OptionsRepositoryLogger,
                          ILogger<ChatbotQandARepository> chatbotQandARepositoryLogger,
                          ILogger<RoleRequestTypeMappingRepository> roleRequestTypeMappingLogger,
                            ILogger<BusinessHoursListRepository> businessHoursListRepositoryLogger,
                            ILogger<UsersRepository> UsersLogger,
                            ILogger<UserTypeHistoriesRepository> userTypeHistoriesRepositoryLogger,
                            ILogger<BrandListRepository> brandListRepositoryLogger,
                            ILogger<BrandSubCategoryListRepository> brandSubCategoryListRepositoryLogger,
                            ILogger<BrandRepository> brandRepositoryLogger,
                            ILogger<TrackRequestsRepository> trackRequestsRepositoryLogger,
                            ILogger<RatingRepository> ratingRepositoryLogger,
                            ILogger<UsersDeviceVersionHistoryRepository> usersDeviceVersionHistoryRepositoryLogger,
                            ILogger<Notification_HistoryRepository> notification_HistoryRepositoryLogger,
                            ILogger<DocumentsRepository> documentsLogger,
                            ILogger<VehiclesRepository> vehiclesRepositoryLogger,
                            ILogger<ActiveCollectorsRepository> activeCollectorsRepositoryLogger,
                            ILogger<BusinessHourLogsRepository> businessHourLogsRepositoryLogger,
                            ILogger<ActiveCollectionCentreRepository> activeCollectionCentreRepositoryLogger,
                            ILogger<AgentInfoRepository> agentInfoRepositoryLogger,
                            ILogger<CollectorAssignmentRepository> collectorAssignmentRepositoryLogger,
                            ILogger<PushNotificationInfosRepository> pushNotificationInfosRepositoryLogger,
                            ILogger<RecycleCollectorsRepository> recycleCollectorsRepositoryLogger,
                            ILogger<RecycleCollectionCentersRepository> recycleCollectionCenterRepositoryLogger

            )

        {
            _dbContext = dbContext;
            _cityRepositoryLogger = cityRepositoryLogger;
            _zoneRepositoryLogger = zoneRepositoryLogger;
            _categoryRepositoryLogger = categoryRepositoryLogger;
            _categoryPointsRepositoryLogger = categoryPointsRepositoryLogger;
            _chatbotMessagesRepositoryLogger = chatbotMessagesRepositoryLogger;
            _chatbotRolesRepositoryLogger = chatbotRolesRepositoryLogger;
            _banksRepositoryLogger = banksRolesRepositoryLogger;
            _rejectedReasonsRepositoryLogger = rejectedReasonsRepositoryLogger;
            _rescheduleReasonRepositoryLogger = rescheduleReasonRepositoryLogger;
            _lookUpHeaderRepositoryLogger = lookupHeaderRepositoryLogger;
            _lookUpValuesRepositoryLogger = lookUpValuesRepositoryLogger;
            _statusInfoRepositoryLogger = statusInfoRepositoryLogger;
            _smartSortRoleRepositoryLogger = smartSortRoleRepositoryLogger;
            _promotionTypesRepositoryLogger = promotionTypesRepositoryLogger;
            _requestTypeCityRepositoryLogger = requestTypeCityRepositoryLogger;
            _onBoardingScreenImagesRepositoryLogger = onBoardingScreenImagesRepositoryLogger;
            _redeemPartnersRepositoryLogger = redeemPartnersRepositoryLogger;
            _businessHoursRepositoryLogger = businessHoursRepositoryLogger;
            _issueTrackTypesRepositoryLogger = issueTrackTypesRepositoryLogger;
            _deactivationReasonsRepositoryLogger = deActivationReasonsRepositoryLogger;
            _requestInstructionsRepositoryLogger = requestInstructionsRepositoryLogger;
            _businessPromoCodesRepositoryLogger = businessPromoCodesRepositoryLogger;
            _appDownloadsRepositoryLogger = appDownloadsRepositoryLogger;
            _uOMRepositoryLogger = uOMRepositoryLogger;
            _legalAgreementsRepositoryLogger = legalAgreementsRepositoryLogger;
            _textTranslationsRepositoryLogger = textTranslationsRepositoryLogger;
            _requestStagesRepositoryLogger = requestStagesRepositoryLogger;
            _chatbot_OptionsRepositoryLogger = chatbot_OptionsRepositoryLogger;
            _chatbotQandARepositoryLogger = chatbotQandARepositoryLogger;
            _roleRequestTypeMappingRepositoryLogger = roleRequestTypeMappingLogger;
            _businessHoursListRepositoryLogger = businessHoursListRepositoryLogger;
            _usersRepositoryLogger = UsersLogger;
            _userTypeHistoriesRepositoryLogger = userTypeHistoriesRepositoryLogger;
            _brandListRepositoryLogger = brandListRepositoryLogger;
            _brandSubCategoryListRepositoryLogger = brandSubCategoryListRepositoryLogger;
            _brandRepositoryLogger = brandRepositoryLogger;
            _trackRequestsRepositoryLogger = trackRequestsRepositoryLogger;
            _ratingRepositoryLogger = ratingRepositoryLogger;
            _usersDeviceVersionHistoryRepositoryLogger = usersDeviceVersionHistoryRepositoryLogger;
            _notification_HistoryRepositoryLogger = notification_HistoryRepositoryLogger;
            _documentsLogger = documentsLogger;
            _vehiclesRepositoryLogger = vehiclesRepositoryLogger;
            _activeCollectorsRepositoryLogger = activeCollectorsRepositoryLogger;
            _businessHourLogsRepositoryLogger = businessHourLogsRepositoryLogger;
            _activeCollectionCentreRepositoryLogger = activeCollectionCentreRepositoryLogger;
            _agentInfoRepositoryLogger = agentInfoRepositoryLogger;
            _collectorAssignmentRepositoryLogger = collectorAssignmentRepositoryLogger;
            _pushNotificationInfosRepositoryLogger = pushNotificationInfosRepositoryLogger;
            _recycleCollectorsRepositoryLogger = recycleCollectorsRepositoryLogger;
            _recycleCollectionCentersRepositoryLogger = recycleCollectionCenterRepositoryLogger;


            // Initialize the services (repositories) with the logger
            CityServices = new CityRepository(_dbContext, _cityRepositoryLogger);
            ZoneServices = new ZoneRepository(_dbContext, _zoneRepositoryLogger);
            CategoryServices = new CategoryRepository(_dbContext, _categoryRepositoryLogger);
            CategoryPointsServices = new CategoryPointsRepository(_dbContext, _categoryPointsRepositoryLogger);
            ChatbotMessageServices = new ChatbotMessagesRepository(_dbContext, _chatbotMessagesRepositoryLogger);
            ChatbotRoleServices = new ChatbotRolesRepository(_dbContext, _chatbotRolesRepositoryLogger);
            BanksServices = new BanksRepository(_dbContext, _banksRepositoryLogger);
            RejectedReasonsServices = new RejectedReasonsRepository(_dbContext, _rejectedReasonsRepositoryLogger);
            RescheduleReasonServices = new RescheduleReasonRepository(_dbContext, _rescheduleReasonRepositoryLogger);
            LookUpHeaderServices = new LookUpHeaderRepository(_dbContext, _lookUpHeaderRepositoryLogger);
            LookUpValuesServices = new LookUpValuesRepository(_dbContext, _lookUpValuesRepositoryLogger);
            StatusInfoServices = new StatusInfoRepository(_dbContext, _statusInfoRepositoryLogger);
            SmartSortRoleServices = new SmartSortRolesRepository(_dbContext, _smartSortRoleRepositoryLogger);
            PromotionTypesServices = new PromotionTypesRepository(_dbContext, _promotionTypesRepositoryLogger);
            RequestTypeCityServices = new RequestTypeCityRepository(_dbContext, _requestTypeCityRepositoryLogger);
            OnBoardingScreenImagesServices = new OnBoardingScreenImagesRepository(_dbContext, _onBoardingScreenImagesRepositoryLogger);
            RedeemPartnersServices = new RedeemPartnersRepository(_dbContext, _redeemPartnersRepositoryLogger);
            BusinessHoursServices = new BusinessHoursRepository(_dbContext, _businessHoursRepositoryLogger);
            IssueTrackTypesServices = new IssueTrackTypesRepository(_dbContext, _issueTrackTypesRepositoryLogger);
            DeActivationReasonsServices = new DeActivationReasonsRepository(_dbContext, _deactivationReasonsRepositoryLogger);
            RequestInstructionsServices = new RequestInstructionsRepository(_dbContext, _requestInstructionsRepositoryLogger);
            BusinessPromoCodesServices = new BusinessPromoCodesRepository(_dbContext, _businessPromoCodesRepositoryLogger);
            AppDownloadsServices = new AppDownloadsRepository(_dbContext, _appDownloadsRepositoryLogger);
            UOMsServices = new UOMRepository(_dbContext, _uOMRepositoryLogger);
            LegalAgreementsServices = new LegalAgreementsRepository(_dbContext, _legalAgreementsRepositoryLogger);
            TextTranslationsServices = new TextTranslationsRepository(_dbContext, _textTranslationsRepositoryLogger);
            RequestStagesServices = new RequestStagesRepository(_dbContext, _requestStagesRepositoryLogger);
            ChatbotOptionsServices = new Chatbot_OptionsRepository(_dbContext, _chatbot_OptionsRepositoryLogger);
            ChatbotQandAServices = new ChatbotQandARepository(_dbContext, _chatbotQandARepositoryLogger);
            RoleRequestTypeMappingsServices = new RoleRequestTypeMappingRepository(_dbContext, _roleRequestTypeMappingRepositoryLogger);
            BusinessHoursListServices = new BusinessHoursListRepository(_dbContext, _businessHoursListRepositoryLogger);
            UsersServices = new UsersRepository(_dbContext, _usersRepositoryLogger);
            UserTypeHistoriesServices = new UserTypeHistoriesRepository(_dbContext, _userTypeHistoriesRepositoryLogger);
            BrandListServices = new BrandListRepository(_dbContext, _brandListRepositoryLogger);
            BrandSubCategoryListServices = new BrandSubCategoryListRepository(_dbContext, _brandSubCategoryListRepositoryLogger);
            BrandServices = new BrandRepository(_dbContext, _brandRepositoryLogger);
            TrackRequestsServices = new TrackRequestsRepository(_dbContext, _trackRequestsRepositoryLogger);
            RatingServices = new RatingRepository(_dbContext, _ratingRepositoryLogger);
            UsersDeviceVersionHistoryServices = new UsersDeviceVersionHistoryRepository(_dbContext, _usersDeviceVersionHistoryRepositoryLogger);
            Notification_HistoryServices = new Notification_HistoryRepository(_dbContext, _notification_HistoryRepositoryLogger);
            DocumentsServices = new DocumentsRepository(_dbContext, _documentsLogger);
            VehiclesServices = new VehiclesRepository(_dbContext, _vehiclesRepositoryLogger);
            ActiveCollectorsServices = new ActiveCollectorsRepository(_dbContext, _activeCollectorsRepositoryLogger);
            BusinessHourLogsServices = new BusinessHourLogsRepository(_dbContext, _businessHourLogsRepositoryLogger);
            ActiveCollectionCentreServices = new ActiveCollectionCentreRepository(_dbContext, _activeCollectionCentreRepositoryLogger);
            AgentInfoServices = new AgentInfoRepository(_dbContext, _agentInfoRepositoryLogger);
            CollectorAssignmentServices = new CollectorAssignmentRepository(_dbContext, _collectorAssignmentRepositoryLogger);
            PushNotificationInfosServices = new PushNotificationInfosRepository(_dbContext, _pushNotificationInfosRepositoryLogger);
            RecycleCollectorServices = new RecycleCollectorsRepository(_dbContext, _recycleCollectorsRepositoryLogger);
            RecycleCollectionCenterServices = new RecycleCollectionCentersRepository(_dbContext, _recycleCollectionCentersRepositoryLogger);



        }

        // Save changes to the database
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        // Dispose of resources (DbContext)
        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}