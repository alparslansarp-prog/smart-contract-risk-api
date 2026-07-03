namespace SmartContractAPI.Core.Entities;

public class B2bDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty; // Sözleşme, Hakediş, Fatura vb.
    public string Content { get; set; } = string.Empty; // AI buradaki metni analiz edecek
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    public bool IsAnalyzedByAi { get; set; } = false;

    public Company? Company { get; set; }
}
