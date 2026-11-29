using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DocumentsController> _logger;
        private readonly IMapper _mapper;

        public DocumentsController(IUnitOfWork unitOfWork, ILogger<DocumentsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("GetDocumentsPagination")]
        public async Task<ActionResult<IEnumerable<DocumentsDto>>> GetDocumentsPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            DocumentsSortOption? sortOption = null)
        {
            _logger.LogInformation($"Fetching Documents with pagination, search, and sorting options.");
            var documets = await _unitOfWork.DocumentsServices.GetDocumentsPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.DocumentsServices.GetDocumentsCountAsync(searchTerm,filterCriteria);
            //if (totalCount == 0)
            //{
            //    _logger.LogWarning($"No Documents found.");
            //    return NotFound("No Documents found.");
            //}
            var documentsDto = _mapper.Map<IEnumerable<DocumentsDto>>(documets);
            return Ok(
                new
                {
                    Page,
                    PageSize,
                    TotalRecords = totalCount,
                    Data = documentsDto
                });
        }

        [HttpGet("GetDocumentsById")]
        public async Task<ActionResult<DocumentsDto>> GetDocumentsByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching Document with ID: {id}");
            var document = await _unitOfWork.DocumentsServices.GetDocumentsByIdAsync(id);
            if (document == null)
            {
                _logger.LogWarning($"Document with ID: {id} not found.");
                return NotFound($"Document with ID: {id} not found.");
            }
            var documentDto = _mapper.Map<DocumentsDto>(document);

                //if (document.Photo != null && document.Photo.Length > 0)
                //{
                //    documentDto.Photo = Convert.ToBase64String(Convert.FromBase64String(document.Photo));
                //}
            return Ok(documentDto);
        }
    }
}
