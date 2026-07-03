using SmartContractAPI.Application.DTOs;
using SmartContractAPI.Application.Repositories;
using SmartContractAPI.Core.Entities;

namespace SmartContractAPI.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _repository;
    private readonly IAiAnalysisService _aiService;

    public DocumentService(IDocumentRepository repository, IAiAnalysisService aiService)
    {
        _repository = repository;
        _aiService = aiService;
    }

    // İŞTE BURASI DÜZELDİ: Dönüş tipi Interface ile birebir aynı yapıldı
    public async Task<(Guid DocumentId, string AiReport)> UploadAndAnalyzeDocumentAsync(DocumentUploadDto dto)
    {
        // 1. Yapay Zekaya okut ve analizi al
        string aiAnalysisResult = await _aiService.AnalyzeDocumentAsync(dto.Content);

        // 2. Yeni doküman oluştur
        var document = new B2bDocument
        {
            CompanyId = dto.CompanyId,
            Title = dto.Title,
            DocumentType = dto.DocumentType,
            Content = dto.Content + "\n\n--- " + aiAnalysisResult,
            IsAnalyzedByAi = true
        };

        // 3. Veritabanına kaydet
        await _repository.AddAsync(document);

        // 4. Hem ID'yi hem de analizi dönüyoruz
        return (document.Id, aiAnalysisResult);
    }
}