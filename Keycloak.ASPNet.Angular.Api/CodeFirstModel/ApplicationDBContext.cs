using Keycloak.ASPNet.Angular.Api.Config;
using Keycloak.ASPNet.Angular.Api.Data.Config;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Identity.Client;
using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace Keycloak.ASPNet.Angular.Api.CodeFirstModel
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext()
        {
        }

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {

        }

        public virtual DbSet<City> City { get; set; }
        public virtual DbSet<Zones> Zones { get; set; }
        public virtual DbSet<Users> Users { get; set; } 
        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<CategoryPoints> CategoryPoints { get; set; }
        public virtual DbSet<Chatbot_Messages> Chatbot_Messages { get; set; }
        public virtual DbSet<Chatbot_Roles> Chatbot_Roles { get; set; }
        public virtual DbSet<ChatbotRoles> ChatbotRoles { get; set; }
        public virtual DbSet<Chatbot_Options> Chatbot_Options { get; set; }
        public virtual DbSet<Chatbot_QandA> Chatbot_QandA { get; set; }
        public virtual DbSet<RequestTypeCity> RequestTypeCity { get; set; }
        public virtual DbSet<SmartSort_Roles> SmartSort_Roles { get; set; }
        public virtual DbSet<Banks> Banks { get; set; }
        public virtual DbSet<Rejectedreasons> Rejectedreasons { get; set; }
        public virtual DbSet<RescheduleReason> RescheduleReason { get; set; }
        public virtual DbSet<LookUp_Header> LookUp_Header { get; set; }
        public virtual DbSet<LookUp_Values> LookUp_Values { get; set; }
        public virtual DbSet<StatusInfo> StatusInfo { get; set; }
        public virtual DbSet<Role_RequestTypeMappings> Role_RequestTypeMappings { get; set; }
        public virtual DbSet<PromotionTypes> PromotionTypes { get; set; }
        public virtual DbSet<ForceUpdateVersion> ForceUpdateVersion { get; set; }
        public virtual DbSet<PushNotificationInfos> PushNotificationInfos { get; set; }
        public virtual DbSet<TextTranslations> TextTranslations { get; set; }
        public virtual DbSet<OnBoardingScreenImages> OnBoardingScreenImages {  get; set; } 
        public virtual DbSet<BusinessPromoCodes> BusinessPromoCodes { get; set; }
        public virtual DbSet<RequestInstructions> RequestInstructions { get; set; }
        public virtual DbSet<IssueTrackTypes> IssueTrackTypes { get; set; }
        public virtual DbSet<RequestStages> RequestStages { get; set; }
        public virtual DbSet<DeActivationReasons> DeActivationReasons { get; set; }
        public virtual DbSet<RedeemPartners> RedeemPartners { get; set; }  
        public virtual DbSet<VatMaster> VatMaster { get; set; }
        public virtual DbSet<CashDenominations> CashDenominations { get; set; }
        public virtual DbSet<BusinessHours> BusinessHours { get; set; }
        public virtual DbSet<AppDownloads> AppDownloads { get; set; }
        public virtual DbSet<Dropoff_Locations> Dropoff_Locations { get; set; }
        //public virtual DbSet<WeeklyWiseSubcategory> WeeklyWiseSubcategories { get; set; }
        public virtual DbSet<UserTypeHistories> UserTypeHistories { get; set; }
        public DbSet<BrandList> BrandLists { get; set; }
        public DbSet<BrandSubCategory> BrandSubCategories { get; set; }
        public DbSet<BrandSubCategoryList> BrandSubCategoryLists { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<TrackRequests> TrackRequests { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<UsersDeviceVersionHistory> UsersDeviceVersionHistories { get; set; }
        public DbSet<BusinessHoursList> BusinessHoursLists { get; set; }
        public DbSet<Notification_History> Notification_Histories { get; set; }
        public DbSet<Documents> Documents { get; set; }
        public DbSet<Vehicles> Vehicles { get; set; }
        public DbSet<ActiveCollectors> ActiveCollectors { get; set; }
        public DbSet<BusinessHourLogs> BusinessHourLogs { get; set; }
        public DbSet<AgentInfo> AgentInfo { get; set; }
        public DbSet<CollectorAssignment> CollectorAssignments { get; set; }
        public DbSet<RecycleCollector> RecycleCollectors { get; set; }
        public DbSet<RecycleCollectionCenter> RecycleCollectionCenters { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all configurations
            modelBuilder.ApplyConfiguration(new CityConfiguration());
            modelBuilder.ApplyConfiguration(new ZoneConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryPointsConfiguration());
            modelBuilder.ApplyConfiguration(new ChatbotMessagesConfiguration());
            modelBuilder.ApplyConfiguration(new Chatbot_RolesConfiguration());
            modelBuilder.ApplyConfiguration(new ChatbotRolesConfiguration());
            modelBuilder.ApplyConfiguration(new Chatbot_OptionsConfiguration());
            modelBuilder.ApplyConfiguration(new Chatbot_QandAConfiguration());
            modelBuilder.ApplyConfiguration(new SmartSortRolesConfiguration());
            modelBuilder.ApplyConfiguration(new BanksConfiguration());
            modelBuilder.ApplyConfiguration(new RejectedReasonsConfiguration());
            modelBuilder.ApplyConfiguration(new RescheduleReasonConfiguration());
            modelBuilder.ApplyConfiguration(new LookUp_HeaderConfiguration());
            modelBuilder.ApplyConfiguration(new LookUpValuesConfiguration());
            modelBuilder.ApplyConfiguration(new StatusInfoConfiguration());
            modelBuilder.ApplyConfiguration(new RoleRequestTypeMappingsConfiguration());
            modelBuilder.ApplyConfiguration(new PromotionTypesConfiguration());
            modelBuilder.ApplyConfiguration(new RequestTypeCityConfiguration());
            modelBuilder.ApplyConfiguration(new OnBoardingScreenImagesConfiguration());
            modelBuilder.ApplyConfiguration(new RedeemPartnersConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessHoursConfiguration());
            modelBuilder.ApplyConfiguration(new IssueTrackTypesConfiguration());
            modelBuilder.ApplyConfiguration(new DeActivationReasonsConfiguration());
            modelBuilder.ApplyConfiguration(new RequestInstructionsConfiguration());   
            modelBuilder.ApplyConfiguration(new BusinessPromoCodesConfiguration());
            modelBuilder.ApplyConfiguration(new AppDownloadsConfiguration());
            modelBuilder.ApplyConfiguration(new RequestStagesConfiguration());

            modelBuilder.ApplyConfiguration(new TextTranslationsConfiguration());
            modelBuilder.ApplyConfiguration(new Dropoff_LocationsConfiguration());
            //modelBuilder.ApplyConfiguration(new WeeklyWiseSubcategoryConfiguration());
            modelBuilder.ApplyConfiguration(new UsersConfiguration());
            modelBuilder.ApplyConfiguration(new UserTypeHistoriesConfiguration());
            modelBuilder.ApplyConfiguration(new BrandListConfiguration());
            modelBuilder.ApplyConfiguration(new BrandSubCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new BrandSubCategoryListConfiguration());
            modelBuilder.ApplyConfiguration(new BrandConfiguration());
            modelBuilder.ApplyConfiguration(new TrackRequestsConfiguration());
            modelBuilder.ApplyConfiguration(new RatingConfiguration());
            modelBuilder.ApplyConfiguration(new UsersDeviceVersionHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessHoursListConfiguration());
            modelBuilder.ApplyConfiguration(new Notification_HistoryConfiguration());
            modelBuilder.ApplyConfiguration(new DocumentsConfiguration());
            modelBuilder.ApplyConfiguration(new VehiclesConfiguration());
            modelBuilder.ApplyConfiguration(new ActiveCollectorsConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessHourLogsConfiguration());
            modelBuilder.ApplyConfiguration(new AgentInfoConfiguration());
            modelBuilder.ApplyConfiguration(new CollectorAssignmentConfiguration());
            modelBuilder.ApplyConfiguration(new PushNotificationInfosConfiguration());
            modelBuilder.ApplyConfiguration(new RecycleCollectorConfiguration());
            modelBuilder.ApplyConfiguration(new RecycleCollectionCenterConfiguration());


            //modelBuilder.ApplyConfiguration(new UOMConfiguration());
            //modelBuilder.ApplyConfiguration(new LegalAgreementsConfiguration());

            modelBuilder.Entity<Brand>().HasNoKey();
            modelBuilder.Entity<UsersDeviceVersionHistory>().HasNoKey();
            modelBuilder.Entity<BusinessHoursList>().HasNoKey();
            modelBuilder.Entity<ActiveCollectors>().HasNoKey();


            modelBuilder.Entity<Users>()
        .HasKey(u => u.UserId);


            //public virtual DbSet<Categories> Categories { get; set; }

            //public virtual DbSet<CategoryPoints> CategoryPoints { get; set; }

            //public virtual DbSet<RequestTypeCity> RequestTypeCity { get; set; }


        }
    }
}
