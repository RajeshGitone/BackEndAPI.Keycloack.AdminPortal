using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BanksRepository : IBanksInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BanksRepository> _logger;

        // Injecting dependencies via constructor
        public BanksRepository(ApplicationDBContext dbContext, ILogger<BanksRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a Bank by its ID
        public async Task<Banks?> GetBankByIdAsync(int bankId)
        {
            return await _dbContext.Banks
                .FirstOrDefaultAsync(b => b.BankID == bankId);
        }

        // Get a paginated list of banks with optional filtering and sorting
        public async Task<IEnumerable<Banks>> GetAllBanksAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for IsActive
            BanksSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.Banks.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b =>
                    b.BankName.Contains(searchTerm) || b.AR_BankName.Contains(searchTerm));
            }

            // Apply filter for IsActive if provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                int? filterValue = int.TryParse(filterCriteria, out var activeStatus) ? activeStatus : null;
                if (filterValue.HasValue)
                {
                    query = query.Where(b => b.IsActive == filterValue);
                }
            }

            // Apply sorting based on BanksSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    BanksSortOption.BankIDAscending => query.OrderBy(b => b.BankID),
                    BanksSortOption.BankIDDescending => query.OrderByDescending(b => b.BankID),
                    BanksSortOption.BankNameAscending => query.OrderBy(b => b.BankName),
                    BanksSortOption.BankNameDescending => query.OrderByDescending(b => b.BankName),
                    BanksSortOption.IsActiveAscending => query.OrderBy(b => b.IsActive),
                    BanksSortOption.IsActiveDescending => query.OrderByDescending(b => b.IsActive),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all banks without pagination
        public async Task<IEnumerable<Banks>> GetBanksAsync()
        {
            return await _dbContext.Banks.ToListAsync();
        }

        // Get the total number of banks for pagination
        // Get the total number of banks for pagination with search term
        public async Task<int> GetTotalBankCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Banks.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b =>
                    b.BankName.Contains(searchTerm) || b.AR_BankName.Contains(searchTerm));
            }

            // Apply filter for IsActive if provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                int? filterValue = int.TryParse(filterCriteria, out var activeStatus) ? activeStatus : null;
                if (filterValue.HasValue)
                {
                    query = query.Where(b => b.IsActive == filterValue);
                }
            }

            // Return the count of records after applying filters
            return await query.CountAsync();
        }


        // Check if a bank with the given name exists
        public async Task<bool> CheckBankExistsAsync(string? bankName)
        {
            if (string.IsNullOrEmpty(bankName))
            {
                return false;
            }

            return await _dbContext.Banks
                .AnyAsync(b => b.BankName == bankName);
        }

        // Create a new Bank
        public async Task<Banks> CreateBankAsync(Banks bank)
        {
            _dbContext.Banks.Add(bank);
            await _dbContext.SaveChangesAsync();
            return bank;
        }

        // Update an existing Bank
        public async Task UpdateBankAsync(Banks bank)
        {
            var existingBank = await _dbContext.Banks.FindAsync(bank.BankID);
            if (existingBank == null)
            {
                throw new KeyNotFoundException("Bank not found.");
            }

            existingBank.BankName = bank.BankName;
            existingBank.AR_BankName = bank.AR_BankName;
            existingBank.IsActive = bank.IsActive;
            existingBank.IBAN_Prefix = bank.IBAN_Prefix;
            existingBank.BankAPIOracleData = bank.BankAPIOracleData;
            existingBank.BankAccountAPIOracleData = bank.BankAccountAPIOracleData;
            existingBank.BankBranchAPIOracleData = bank.BankBranchAPIOracleData;
            existingBank.SwiftCode = bank.SwiftCode;

            _dbContext.Banks.Update(existingBank);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a Bank by its ID
        public async Task DeleteBankAsync(int bankId)
        {
            var bank = await _dbContext.Banks.FindAsync(bankId);
            if (bank == null)
            {
                throw new KeyNotFoundException("Bank not found.");
            }

            _dbContext.Banks.Remove(bank);
            await _dbContext.SaveChangesAsync();
        }

        // Import banks from an Excel file
        public async Task<object> ImportBanksFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var banks = new List<Banks>();
            var existingBanks = new List<Banks>();
            var newBanks = new List<Banks>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var bankName = worksheet.Cells[row, 1].Text;
                var arBankName = worksheet.Cells[row, 2].Text;
                var isActive = worksheet.Cells[row, 3].Text;
                var ibanPrefix = worksheet.Cells[row, 4].Text;
                var bankAPIOracleData = worksheet.Cells[row, 5].Text;
                var bankAccountAPIOracleData = worksheet.Cells[row, 6].Text;
                var bankBranchAPIOracleData = worksheet.Cells[row, 7].Text;
                var swiftCode = worksheet.Cells[row, 8].Text;

                var existingBank = await _dbContext.Banks
                    .FirstOrDefaultAsync(b => b.BankName == bankName);

                if (existingBank != null)
                {
                    existingBank.BankName = bankName;
                    existingBank.AR_BankName = arBankName;
                    existingBank.IsActive = Convert.ToInt32(isActive);
                    existingBank.IBAN_Prefix = ibanPrefix;
                    existingBank.BankAPIOracleData = bankAPIOracleData;
                    existingBank.BankAccountAPIOracleData = bankAccountAPIOracleData;
                    existingBank.BankBranchAPIOracleData = bankBranchAPIOracleData;
                    existingBank.SwiftCode = swiftCode;

                    existingBanks.Add(existingBank); // Track updated banks
                }
                else
                {
                    var newBank = new Banks
                    {
                        BankName = bankName,
                        AR_BankName = arBankName,
                        IsActive = Convert.ToInt32(isActive),
                        IBAN_Prefix = ibanPrefix,
                        BankAPIOracleData = bankAPIOracleData,
                        BankAccountAPIOracleData = bankAccountAPIOracleData,
                        BankBranchAPIOracleData = bankBranchAPIOracleData,
                        SwiftCode = swiftCode
                    };

                    banks.Add(newBank);
                    newBanks.Add(newBank); // Track new banks separately for response
                }
            }

            // Add new banks to the database
            if (banks.Any())
            {
                await _dbContext.Banks.AddRangeAsync(banks);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing banks
            if (existingBanks.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Banks imported successfully.",
                newRecords = newBanks.Count,
                existingRecords = existingBanks.Count,
                newBankNames = newBanks.Select(b => b.BankName).ToList(),
                existingBankNames = existingBanks.Select(b => b.BankName).ToList()
            };

            return response;
        }

        // Export banks to an Excel file
        public async Task<byte[]> ExportBanksToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Banks");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "BankName";
            worksheet.Cells[1, 2].Value = "AR_BankName";
            worksheet.Cells[1, 3].Value = "IsActive";
            worksheet.Cells[1, 4].Value = "IBAN_Prefix";
            worksheet.Cells[1, 5].Value = "BankAPIOracleData";
            worksheet.Cells[1, 6].Value = "BankAccountAPIOracleData";
            worksheet.Cells[1, 7].Value = "BankBranchAPIOracleData";
            worksheet.Cells[1, 8].Value = "SwiftCode";

            // Retrieve the list of banks from the database
            var banks = await _dbContext.Banks.ToListAsync();

            // Write bank data to the worksheet
            for (int i = 0; i < banks.Count; i++)
            {
                var bank = banks[i];

                worksheet.Cells[i + 2, 1].Value = bank.BankName;
                worksheet.Cells[i + 2, 2].Value = bank.AR_BankName;
                worksheet.Cells[i + 2, 3].Value = bank.IsActive;
                worksheet.Cells[i + 2, 4].Value = bank.IBAN_Prefix;
                worksheet.Cells[i + 2, 5].Value = bank.BankAPIOracleData;
                worksheet.Cells[i + 2, 6].Value = bank.BankAccountAPIOracleData;
                worksheet.Cells[i + 2, 7].Value = bank.BankBranchAPIOracleData;
                worksheet.Cells[i + 2, 8].Value = bank.SwiftCode;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}