using SmartContractAPI.Application.DTOs;
using SmartContractAPI.Core.Entities;
using SmartContractAPI.Application.Repositories;

namespace SmartContractAPI.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _repository;

    // Artık SQL'i değil, kendi arayüzümüzü (Repository) çağırıyoruz
    public CompanyService(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateCompanyAsync(CompanyCreateDto dto)
    {
        var company = new Company
        {
            Name = dto.Name,
            TaxNumber = dto.TaxNumber,
            Industry = dto.Industry
        };

        string resilienceStatus = dto.AltmanZScore > 2.9m ? "Güçlü Dayanıklılık" : "Riskli Bölge";

        var financialScore = new FinancialHealthScore
        {
            Year = DateTime.UtcNow.Year,
            AltmanZScore = dto.AltmanZScore,
            SpringateScore = dto.SpringateScore,
            EsgPerformanceScore = dto.EsgPerformanceScore,
            ResilienceStatus = resilienceStatus
        };

        company.FinancialScores.Add(financialScore);

        // Kayıt işlemini Repository'ye devrettik
        await _repository.AddAsync(company);

        return company.Id;
    }
}