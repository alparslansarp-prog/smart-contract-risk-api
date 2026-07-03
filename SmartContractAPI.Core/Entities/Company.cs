namespace SmartContractAPI.Core.Entities;

public class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty; // Örn: İnşaat, Lojistik
    
    // Şirketin sisteme yüklediği dokümanlar ve finansal skorları
    public ICollection<B2bDocument> Documents { get; set; } = new List<B2bDocument>();
    public ICollection<FinancialHealthScore> FinancialScores { get; set; } = new List<FinancialHealthScore>();
}
