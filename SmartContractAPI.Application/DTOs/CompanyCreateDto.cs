namespace SmartContractAPI.Application.DTOs;

public class CompanyCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    
    // Finansal Dayanıklılık Verileri
    public decimal AltmanZScore { get; set; }
    public decimal SpringateScore { get; set; }
    public decimal EsgPerformanceScore { get; set; }
}