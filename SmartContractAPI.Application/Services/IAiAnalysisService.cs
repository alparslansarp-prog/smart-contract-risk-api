namespace SmartContractAPI.Application.Services;

public interface IAiAnalysisService
{
    // Yüklenen dokümanın metnini alıp yapay zekaya analiz ettirecek metodumuz
    Task<string> AnalyzeDocumentAsync(string documentContent);
}