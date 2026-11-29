using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class DocumentsDto
    {
            public int DocumentId { get; set; } // Corresponds to DocumentId (Primary Key, Auto Increment)
            public decimal? DocID { get; set; } // Corresponds to DocID (Numeric(18, 0))
            public int? UserID { get; set; } // Corresponds to UserID (Bigint)
            public String? FullName { get; set; }
            public string? FileType { get; set; } // Corresponds to FileType (nvarchar(50))
            public string? Photo { get; set; } // Corresponds to Photo (nvarchar(max))
            public string? PhotoFileName { get; set; } // Corresponds to PhotoFileName (nvarchar(150))
            public string? PhotoContentType { get; set; } // Corresponds to PhotoContentType (nvarchar(150))
            public int? PhotoLength { get; set; } // Corresponds to PhotoLength (int)
            public string? FileName { get; set; } // Corresponds to FileName (nvarchar(150))
            public string? Verify { get; set; } // Corresponds to Verify (nvarchar(50))
    }
}
