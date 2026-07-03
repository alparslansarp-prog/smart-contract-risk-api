using SmartContractAPI.Core.Entities;

namespace SmartContractAPI.Application.Repositories;

public interface IDocumentRepository
{
    Task AddAsync(B2bDocument document);
}