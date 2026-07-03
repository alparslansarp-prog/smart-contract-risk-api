using SmartContractAPI.Application.DTOs;

namespace SmartContractAPI.Application.Services;

public interface IDocumentService
{
    // Geriye hem Doküman ID'sini hem de AI Raporunu dönecek
    Task<(Guid DocumentId, string AiReport)> UploadAndAnalyzeDocumentAsync(DocumentUploadDto dto);
}
