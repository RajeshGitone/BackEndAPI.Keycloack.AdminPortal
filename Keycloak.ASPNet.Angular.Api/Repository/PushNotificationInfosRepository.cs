using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class PushNotificationInfosRepository : IPushNotificationInfosInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<PushNotificationInfosRepository> _logger;

        public PushNotificationInfosRepository(ApplicationDBContext dBContext,ILogger<PushNotificationInfosRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }

        public async Task<PushNotificationInfos> CreatePushNotificationInfosAsync(PushNotificationInfos pushNotificationInfos)
        {
            _dbContext.PushNotificationInfos.Add(pushNotificationInfos);
            await _dbContext.SaveChangesAsync();
            return pushNotificationInfos;
        }

        public async Task DeletePushNotificationInfosAsync(int Id)
        {
            var pushNotificationInfo = await _dbContext.PushNotificationInfos.FindAsync(Id);
            if (pushNotificationInfo != null)
            {
                _dbContext.PushNotificationInfos.Remove(pushNotificationInfo);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<byte[]> ExportPushNotificationInfosToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Banks");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Title";
            worksheet.Cells[1, 2].Value = "Description";
            worksheet.Cells[1, 3].Value = "ScreenNumber";
            worksheet.Cells[1, 4].Value = "UserType";
            worksheet.Cells[1, 5].Value = "Ar_Description";
            worksheet.Cells[1, 6].Value = "Ar_Title";
            worksheet.Cells[1, 7].Value = "dataContent";
            worksheet.Cells[1, 8].Value = "Remarks";
            worksheet.Cells[1, 9].Value = "NotificationKey";

            // Retrieve the list of banks from the database
            var pushNotificationInfos = await _dbContext.PushNotificationInfos.ToListAsync();

            // Write bank data to the worksheet
            for (int i = 0; i < pushNotificationInfos.Count; i++)
            {
                var bank = pushNotificationInfos[i];

                worksheet.Cells[i + 2, 1].Value = bank.Title;
                worksheet.Cells[i + 2, 2].Value = bank.Description;
                worksheet.Cells[i + 2, 3].Value = bank.ScreenNumber;
                worksheet.Cells[i + 2, 4].Value = bank.UserType;
                worksheet.Cells[i + 2, 5].Value = bank.Ar_Description;
                worksheet.Cells[i + 2, 6].Value = bank.Ar_Title;
                worksheet.Cells[i + 2, 7].Value = bank.dataContent;
                worksheet.Cells[i + 2, 8].Value = bank.Remarks;
                worksheet.Cells[i + 2, 9].Value = bank.NotificationKey;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<IEnumerable<PushNotificationInfos>> GetPushNotificationInfosAsync()
        {
            return await _dbContext.PushNotificationInfos.ToListAsync();
        }

        public async Task<PushNotificationInfos> GetPushNotificationInfosByIdAsync(int Id)
        {
            return await _dbContext.PushNotificationInfos.FirstOrDefaultAsync(pn => pn.Id == Id);
        }

        public async Task<IEnumerable<PushNotificationInfos>> GetPushNotificationInfosPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            PushNotificationInfosSortOption? sortOption = null)
        {
            var query = _dbContext.PushNotificationInfos.AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(pn => pn.ScreenNumber.ToString().Contains(searchTerm) ||
                                    pn.UserType.ToString().Contains(searchTerm) ||
                                    pn.Title.Contains(searchTerm) ||
                                    pn.Description.Contains(searchTerm) ||
                                    pn.Ar_Title.Contains(searchTerm) ||
                                    pn.Ar_Description.Contains(searchTerm) ||
                                    pn.dataContent.Contains(searchTerm) ||
                                    pn.Remarks.Contains(searchTerm) ||
                                    pn.NotificationKey.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(pn => pn.ScreenNumber.ToString().Contains(filterCriteria) ||
                                    pn.UserType.ToString().Contains(filterCriteria) ||
                                    pn.Title.Contains(filterCriteria) ||
                                    pn.Description.Contains(filterCriteria) ||
                                    pn.Ar_Title.Contains(filterCriteria) ||
                                    pn.Ar_Description.Contains(filterCriteria) ||
                                    pn.dataContent.Contains(filterCriteria) ||
                                    pn.Remarks.Contains(filterCriteria) ||
                                    pn.NotificationKey.Contains(filterCriteria));
            }

            if(sortOption.HasValue)
            {
                query = sortOption.Value switch
                { 
                    PushNotificationInfosSortOption.TitleAsc => query.OrderBy(pn => pn.Title),
                    PushNotificationInfosSortOption.TitleDesc => query.OrderByDescending(pn => pn.Title),
                    PushNotificationInfosSortOption.DescriptionAsc => query.OrderBy(pn => pn.Description),
                    PushNotificationInfosSortOption.DescriptionDesc => query.OrderByDescending(pn => pn.Description),
                    PushNotificationInfosSortOption.ScreenNumberAsc => query.OrderBy(pn => pn.ScreenNumber),
                    PushNotificationInfosSortOption.ScreenNumberDesc => query.OrderByDescending(pn => pn.ScreenNumber),
                    PushNotificationInfosSortOption.UserTypeAsc => query.OrderBy(pn => pn.UserType),
                    PushNotificationInfosSortOption.UserTypeDesc => query.OrderByDescending(pn => pn.UserType),
                    PushNotificationInfosSortOption.NotificationKeyAsc => query.OrderBy(pn => pn.NotificationKey),
                    PushNotificationInfosSortOption.NotificationKeyDesc => query.OrderByDescending(pn => pn.NotificationKey)
                };
            }

            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalPushNotificationInfosCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.PushNotificationInfos.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(pn => pn.ScreenNumber.ToString().Contains(searchTerm) ||
                                    pn.UserType.ToString().Contains(searchTerm) ||
                                    pn.Title.Contains(searchTerm) ||
                                    pn.Description.Contains(searchTerm) ||
                                    pn.Ar_Title.Contains(searchTerm) ||
                                    pn.Ar_Description.Contains(searchTerm) ||
                                    pn.dataContent.Contains(searchTerm) ||
                                    pn.Remarks.Contains(searchTerm) ||
                                    pn.NotificationKey.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(pn => pn.ScreenNumber.ToString().Contains(filterCriteria) ||
                                    pn.UserType.ToString().Contains(filterCriteria) ||
                                    pn.Title.Contains(filterCriteria) ||
                                    pn.Description.Contains(filterCriteria) ||
                                    pn.Ar_Title.Contains(filterCriteria) ||
                                    pn.Ar_Description.Contains(filterCriteria) ||
                                    pn.dataContent.Contains(filterCriteria) ||
                                    pn.Remarks.Contains(filterCriteria) ||
                                    pn.NotificationKey.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<object> ImportPushNotificationInfosFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var pushnotifications = new List<PushNotificationInfos>();
            var existingpushnotifications = new List<PushNotificationInfos>();
            var newpushnotifications = new List<PushNotificationInfos>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var Title = worksheet.Cells[row, 1].Text;
                var Description = worksheet.Cells[row, 2].Text;
                var ScreenNumber = worksheet.Cells[row, 3].Text;
                var UserType = worksheet.Cells[row, 4].Text;
                var Ar_Description = worksheet.Cells[row, 5].Text;
                var Ar_Title = worksheet.Cells[row, 6].Text;
                var dataContent = worksheet.Cells[row, 7].Text;
                var Remarks = worksheet.Cells[row, 8].Text;
                var NotificationKey = worksheet.Cells[row, 9].Text;


                var newpushnotification = new PushNotificationInfos
                    {
                        Title = Title,
                        Description = Description,
                        ScreenNumber = Convert.ToInt32(ScreenNumber),
                        UserType = Convert.ToInt32(UserType),
                        Ar_Description = Ar_Description,
                        Ar_Title = Ar_Title,
                        dataContent = dataContent,
                        Remarks = Remarks,
                        NotificationKey = NotificationKey
                    };

                    pushnotifications.Add(newpushnotification);
                    newpushnotifications.Add(newpushnotification); // Track new banks separately for response
                
            }

            // Add new banks to the database
            if (pushnotifications.Any())
            {
                await _dbContext.PushNotificationInfos.AddRangeAsync(pushnotifications);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing banks
            //if (existingBanks.Any())
            //{
            //    await _dbContext.SaveChangesAsync();
            //}

            var response = new
            {
                message = "PushNotification imported successfully.",
                //newRecords = newBanks.Count,
                //existingRecords = existingBanks.Count,
                //newBankNames = newBanks.Select(b => b.BankName).ToList(),
                //existingBankNames = existingBanks.Select(b => b.BankName).ToList()
            };

            return response;
        }

        public async Task UpdatePushNotificationInfosAsync(PushNotificationInfos pushNotificationInfos)
        {
            //var exit = await _dbContext.PushNotificationInfos.FirstOrDefault(pn => pn.Id == pushNotificationInfos.Id);
            //if(exit != null)
            //{
            //    throw new KeyNotFoundException("PushNotificationInfos not found.");
            //}

            //exit.Title = pushNotificationInfos.Title;
            //exit.Description = pushNotificationInfos.Description;
            //exit.ScreenNumber = pushNotificationInfos.ScreenNumber;
            //exit.UserType = pushNotificationInfos.UserType;
            //exit.Ar_Description = pushNotificationInfos.Ar_Description;
            //exit.Ar_Title = pushNotificationInfos.Ar_Title;
            //exit.dataContent = pushNotificationInfos.dataContent;
            //exit.Remarks = pushNotificationInfos.Remarks;
            //exit.NotificationKey = pushNotificationInfos.NotificationKey;


            _dbContext.PushNotificationInfos.Update(pushNotificationInfos);
            await _dbContext.SaveChangesAsync();
        }
    }
}
