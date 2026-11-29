using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RedeemPartnersRepository : IRedeemPartnersInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RedeemPartnersRepository> _logger;

        public RedeemPartnersRepository(ApplicationDBContext dbContext, ILogger<RedeemPartnersRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<RedeemPartners?> GetRedeemPartnerByIdAsync(long id)
        {
            return await _dbContext.RedeemPartners
                .Include(rp => rp.City) // Including City for CityName if needed
                .Include(rp => rp.Zones) // Including Zone if needed
                .FirstOrDefaultAsync(rp => rp.ConvID == id);
        }

        public async Task<IEnumerable<RedeemPartners>> GetAllRedeemPartnersAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RedeemPartnersSortOption? sortOption = null)
        {
            var query = _dbContext.RedeemPartners
                .Include(rp => rp.City)  // Include City for CityName
                .Include(rp => rp.Zones)  // Include Zone for ZoneName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rp =>
                                    rp.PartnerName.Contains(searchTerm) ||
                                    rp.AR_PartnerName.Contains(searchTerm) ||
                                    rp.Points.Contains(searchTerm) ||
                                    rp.Amount.Contains(searchTerm) ||
                                    rp.City != null && rp.City.CityName != null && rp.City.CityName.Contains(searchTerm) ||
                                    rp.Zones.ZoneName.Contains(searchTerm) ||
                                    rp.IsEnabled.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rp =>
                                    rp.PartnerName.Contains(filterCriteria) ||
                                    rp.AR_PartnerName.Contains(filterCriteria) ||
                                    rp.Points.Contains(filterCriteria) ||
                                    rp.Amount.Contains(filterCriteria) ||
                                    rp.City != null && rp.City.CityName != null && rp.City.CityName.Contains(filterCriteria) ||
                                    rp.Zones.ZoneName.Contains(filterCriteria) ||
                                    rp.IsEnabled.ToString().Contains(filterCriteria));
            }

            // Apply sorting based on RedeemPartnersSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RedeemPartnersSortOption.PartnerNameAsc => query.OrderBy(rp => rp.PartnerName),
                    RedeemPartnersSortOption.PartnerNameDesc => query.OrderByDescending(rp => rp.PartnerName),
                    RedeemPartnersSortOption.AR_PartnerNameAsc => query.OrderBy(rp => rp.AR_PartnerName),
                    RedeemPartnersSortOption.AR_PartnerNameDesc => query.OrderByDescending(rp => rp.AR_PartnerName),
                    RedeemPartnersSortOption.PointsAsc => query.OrderBy(rp => rp.Points),
                    RedeemPartnersSortOption.PointsDesc => query.OrderByDescending(rp => rp.Points),
                    RedeemPartnersSortOption.AmountAsc => query.OrderBy(rp => rp.Amount),
                    RedeemPartnersSortOption.AmountDesc => query.OrderByDescending(rp => rp.Amount),
                    RedeemPartnersSortOption.ExpiryDateAsc => query.OrderBy(rp => rp.ExpiryDate),
                    RedeemPartnersSortOption.ExpiryDateDesc => query.OrderByDescending(rp => rp.ExpiryDate),
                  
                    RedeemPartnersSortOption.IsEnabledAsc => query.OrderBy(rp => rp.IsEnabled),
                    RedeemPartnersSortOption.IsEnabledDesc => query.OrderByDescending(rp => rp.IsEnabled),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<RedeemPartners>> GetRedeemPartnersAsync()
        {
            return await _dbContext.RedeemPartners
                .Include(rp => rp.City)  // Including City for CityName
                .Include(rp => rp.Zones)  // Including Zone for ZoneName
                .ToListAsync();
        }

        public async Task<int> GetTotalRedeemPartnerCountAsync(string? searchTerm, string? filterCriteria)
        {
            var query = _dbContext.RedeemPartners
                .Include(rp => rp.City)  // Include City for CityName
                .Include(rp => rp.Zones)  // Include Zone for ZoneName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rp =>
                                    rp.PartnerName.Contains(searchTerm) ||
                                    rp.AR_PartnerName.Contains(searchTerm) ||
                                    rp.Points.Contains(searchTerm) ||
                                    rp.Amount.Contains(searchTerm) ||
                                    rp.City != null && rp.City.CityName != null && rp.City.CityName.Contains(searchTerm) ||
                                    rp.Zones.ZoneName.Contains(searchTerm) ||
                                    rp.IsEnabled.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rp =>
                                    rp.PartnerName.Contains(filterCriteria) ||
                                    rp.AR_PartnerName.Contains(filterCriteria) ||
                                    rp.Points.Contains(filterCriteria) ||
                                    rp.Amount.Contains(filterCriteria) ||
                                    rp.City != null && rp.City.CityName != null && rp.City.CityName.Contains(filterCriteria) ||
                                    rp.Zones.ZoneName.Contains(filterCriteria) ||
                                    rp.IsEnabled.ToString().Contains(filterCriteria));
            }
            
            return await query.CountAsync();
        }

        public async Task<bool> CheckRedeemPartnerExistsAsync(int cityId, int zoneId, string? redeemtype)
        {
       
            return await _dbContext.RedeemPartners
                .AnyAsync(c => c.CityID == cityId && c.ZoneID == zoneId && c.RedeemType == redeemtype);
        }


        public async Task<RedeemPartners> CreateRedeemPartnerAsync(RedeemPartners redeemPartner)
        {
            // Validate if ExpiryDate is not null and falls within a valid range
            if (redeemPartner.ExpiryDate.HasValue && redeemPartner.ExpiryDate.Value < DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(nameof(redeemPartner.ExpiryDate), "The expiry date cannot be in the past.");
            }

            _dbContext.RedeemPartners.Add(redeemPartner);
            await _dbContext.SaveChangesAsync();

            return redeemPartner;
        }

        public async Task UpdateRedeemPartnerAsync(RedeemPartners redeemPartner)
        {
            var existingPartner = await _dbContext.RedeemPartners.FindAsync(redeemPartner.ConvID);
            if (existingPartner == null)
            {
                throw new KeyNotFoundException("RedeemPartner not found.");
            }

            // Update fields
            existingPartner.PartnerName = redeemPartner.PartnerName;
            existingPartner.AR_PartnerName = redeemPartner.AR_PartnerName;
            existingPartner.Points = redeemPartner.Points;
            existingPartner.Amount = redeemPartner.Amount;
            existingPartner.ExpiryDate = redeemPartner.ExpiryDate;
            existingPartner.IsEnabled = redeemPartner.IsEnabled;
            existingPartner.CityID = existingPartner.CityID;
            existingPartner.ZoneID = existingPartner.ZoneID;
            existingPartner.Photo = redeemPartner.Photo;
            existingPartner.PhotoFileName = redeemPartner.PhotoFileName;
            existingPartner.PhotoContentType = redeemPartner.PhotoContentType;
            existingPartner.PhotoLength = redeemPartner.PhotoLength;

            _dbContext.RedeemPartners.Update(existingPartner);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteRedeemPartnerAsync(long id)
        {
            var redeemPartner = await _dbContext.RedeemPartners.FindAsync(id);
            if (redeemPartner == null)
            {
                throw new KeyNotFoundException("RedeemPartner not found.");
            }

            _dbContext.RedeemPartners.Remove(redeemPartner);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportRedeemPartnersFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var redeemPartners = new List<RedeemPartners>();
            var existingRedeemPartners = new List<RedeemPartners>();
            var newRedeemPartners = new List<RedeemPartners>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "")
                {
                    continue; // Skip empty rows
                }

                var partnerName = worksheet.Cells[row, 1].Text;
                var arPartnerName = worksheet.Cells[row, 2].Text;
                var points = worksheet.Cells[row, 3].Text;
                var amount = worksheet.Cells[row, 4].Text;
                var expiryDate = DateTime.TryParse(worksheet.Cells[row, 5].Text, out var expDate) ? expDate : (DateTime?)null;
                var isEnabled = bool.TryParse(worksheet.Cells[row, 6].Text, out var isEnabledVal) ? (isEnabledVal ? 1 : 0) : (int?)null;
                var cityID = int.TryParse(worksheet.Cells[row, 7].Text, out var cityIDVal) ? cityIDVal : 0;
                var zoneID = int.TryParse(worksheet.Cells[row, 8].Text, out var zoneIDVal) ? zoneIDVal : 0;
               

                var existingPartner = await _dbContext.RedeemPartners
                    .FirstOrDefaultAsync(rp => rp.PartnerName == partnerName);

                if (existingPartner != null)
                {
                    existingPartner.PartnerName = partnerName;
                    existingPartner.AR_PartnerName = arPartnerName;
                    existingPartner.Points = points;
                    existingPartner.Amount = amount;
                    existingPartner.ExpiryDate = expiryDate;
                    existingPartner.IsEnabled = isEnabled;
                    existingPartner.CityID = cityID;
                    existingPartner.ZoneID = zoneID;

                    existingRedeemPartners.Add(existingPartner);
                }
                else
                {
                    var newPartner = new RedeemPartners
                    {
                        PartnerName = partnerName,
                        AR_PartnerName = arPartnerName,
                        Points = points,
                        Amount = amount,
                        ExpiryDate = expiryDate,
                        IsEnabled = isEnabled,
                        CityID = cityID,
                        ZoneID = zoneID
                    };

                    redeemPartners.Add(newPartner);
                    newRedeemPartners.Add(newPartner);
                }
            }

            if (redeemPartners.Any())
            {
                await _dbContext.RedeemPartners.AddRangeAsync(redeemPartners);
                await _dbContext.SaveChangesAsync();
            }

            if (existingRedeemPartners.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "RedeemPartners imported successfully.",
                newRecords = newRedeemPartners.Count,
                existingRecords = existingRedeemPartners.Count,
                newPartnerNames = newRedeemPartners.Select(rp => rp.PartnerName).ToList(),
                existingPartnerNames = existingRedeemPartners.Select(rp => rp.PartnerName).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportRedeemPartnersToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RedeemPartners");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "PartnerName";
            worksheet.Cells[1, 2].Value = "Arabic PartnerName";
            worksheet.Cells[1, 3].Value = "Points";
            worksheet.Cells[1, 4].Value = "Amount";
            worksheet.Cells[1, 5].Value = "ExpiryDate";
            worksheet.Cells[1, 6].Value = "IsEnabled";
            worksheet.Cells[1, 7].Value = "City";  // Adding City header
            worksheet.Cells[1, 8].Value = "Zone";  // Adding Zone header


            var redeemPartners = await _dbContext.RedeemPartners.ToListAsync();

            for (int i = 0; i < redeemPartners.Count; i++)
            {
                var rp = redeemPartners[i];

                worksheet.Cells[i + 2, 1].Value = rp.PartnerName;
                worksheet.Cells[i + 2, 2].Value = rp.AR_PartnerName;
                worksheet.Cells[i + 2, 3].Value = rp.Points;
                worksheet.Cells[i + 2, 4].Value = rp.Amount;
                worksheet.Cells[i + 2, 5].Value = rp.ExpiryDate?.ToString("yyyy-MM-dd");
                worksheet.Cells[i + 2, 6].Value = rp.IsEnabled;
                worksheet.Cells[i + 2, 7].Value = rp.City?.CityName;  // Assuming City has CityName
                worksheet.Cells[i + 2, 8].Value = rp.Zones?.ZoneName;  // Assuming Zone has ZoneName
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
