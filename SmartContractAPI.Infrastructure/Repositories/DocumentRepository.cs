using SmartContractAPI.Application.Repositories;
using SmartContractAPI.Core.Entities;
using SmartContractAPI.Infrastructure.Data;

namespace SmartContractAPI.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(B2bDocument document)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync();
    }
}