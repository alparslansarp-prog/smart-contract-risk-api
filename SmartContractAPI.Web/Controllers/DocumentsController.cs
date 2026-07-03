using Microsoft.AspNetCore.Mvc;
using SmartContractAPI.Application.DTOs;
using SmartContractAPI.Application.Services;

namespace SmartContractAPI.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost]
    public async Task<IActionResult> UploadDocument([FromBody] DocumentUploadDto dto)
    {
        // Değişken adını 'result' olarak güncellediğimiz kritik satır
        var result = await _documentService.UploadAndAnalyzeDocumentAsync(dto);
        
        return Ok(new 
        { 
            Message = "Doküman AI tarafından analiz edildi.", 
            DocumentId = result.DocumentId,
            AiReport = result.AiReport 
        });
    }
}