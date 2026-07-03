namespace SmartContractAPI.Core.Entities;

public class FinancialHealthScore
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public int Year { get; set; }
    
    // Finansal Dayanıklılık ve Performans Metrikleri
    public decimal AltmanZScore { get; set; } 
    public decimal SpringateScore { get; set; }
    public decimal EsgPerformanceScore { get; set; } 
    
    public string ResilienceStatus { get; set; } = string.Empty; // Örn: Güçlü, Riskli, İflas Riski

    public Company? Company { get; set; }
}