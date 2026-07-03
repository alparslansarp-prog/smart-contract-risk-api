namespace SmartContractAPI.Application.DTOs;

public class DocumentUploadDto
{
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty; // Örn: Faaliyet Raporu, Sözleşme
    public string Content { get; set; } = string.Empty; // AI burayı okuyacak
}