using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.ChatBot;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Notification_HistoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<Notification_HistoryController> _logger;
        private readonly IMapper _mapper;

        public Notification_HistoryController(IUnitOfWork unitOfWork,ILogger<Notification_HistoryController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("GetNotification_Histories")]
        public async Task<ActionResult<IEnumerable<Notification_HistoryDto>>> GetNotification_HistoriesAsync()
        {
            _logger.LogInformation($"Fetching Notification_History all data");
            var notification_History = await _unitOfWork.Notification_HistoryServices.GetNotification_HistoriesAsync();
            if (notification_History == null)
            {
                _logger.LogWarning($"No data found");
                return NotFound(new {message= "No data found" });
            }
            var notification_HistoryDto = _mapper.Map<IEnumerable<Notification_HistoryDto>>(notification_History);
            return Ok(notification_HistoryDto);
        }

        [HttpGet("GetNotification_HistoriesPagination")]
        public async Task<ActionResult<IEnumerable<Notification_HistoryDto>>> GetNotification_HistoriesPaginationAsync(
            int Page=1,
            int PageSize=10,
            string? searchTerm = null,
            string? filterCriteria = null,
            Notification_HistorySortOption? SortOption = null //,
            //String? ReqSubType = null
            )
        {
            _logger.LogInformation("Fetching Notification_History with pagination, search, and sort options.");
            var notification_Histories = await _unitOfWork.Notification_HistoryServices.GetNotification_HistoriesPaginationAsync(Page, PageSize, searchTerm, filterCriteria, SortOption);
            var totalCount = await _unitOfWork.Notification_HistoryServices.GetNotification_HistoryCountAsync(searchTerm, filterCriteria);


            var notification_HistoryDto = _mapper.Map<IEnumerable<Notification_HistoryDto>>(notification_Histories);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,
                data = notification_HistoryDto
            });
        }


        [HttpGet("GetNotification_HistoryByNotificatoinId")]
        public async Task<ActionResult<Notification_HistoryDto>> GetNotification_HistoryByNotificatoinIdAsync(long Id)
        {
            _logger.LogInformation($"Fetching Notification_History data by notification id {Id}");
            var notification_History = await _unitOfWork.Notification_HistoryServices.GetNotification_HistoryByNotificatoinIdAsync(Id);
            if (notification_History == null)
            {
                _logger.LogWarning($"No data found for id {Id}");
                return NotFound(new { message = "No data found" });
            }
            var notification_HistoryDto = _mapper.Map<Notification_HistoryDto>(notification_History);
            return Ok(notification_HistoryDto);
        }

        [HttpGet("GetNotification_HistoryByUserId")]
        public async Task<ActionResult<Notification_HistoryDto>> GetNotification_HistoryByUserIdAsync(int Id)
        {
            _logger.LogInformation($"Fetching Notification_History data by User id {Id}");
            var notification_History = await _unitOfWork.Notification_HistoryServices.GetNotification_HistoryByUserIdAsync(Id);
            if (notification_History == null)
            {
                _logger.LogWarning($"No data found for id {Id}");
                return NotFound(new { message = "No data found" });
            }
            var notification_HistoryDto = _mapper.Map<Notification_HistoryDto>(notification_History);
            return Ok(notification_HistoryDto);
        }

        [HttpGet("ExportNotification_HistoryToExcel/export")]
        public async Task<IActionResult> GetNotification_HistoryCountAsync()
        {
            _logger.LogInformation("Exporting Notification_History to Excel file.");
            var fileContent = await _unitOfWork.Notification_HistoryServices.ExportNotification_HistoryToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Notification_History.xlsx");
        }
    }
}
