using SmartContractAPI.Application.Repositories;
using SmartContractAPI.Core.Entities;
using SmartContractAPI.Infrastructure.Data;

namespace SmartContractAPI.Infrastructure.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly AppDbContext _context;

    public CompanyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Company company)
    {
        _context.Companies.Add(company);
        await _context.SaveChangesAsync();
    }
}