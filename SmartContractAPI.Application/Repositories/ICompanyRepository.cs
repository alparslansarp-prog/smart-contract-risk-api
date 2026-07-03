using SmartContractAPI.Core.Entities;

namespace SmartContractAPI.Application.Repositories;

public interface ICompanyRepository
{
    Task AddAsync(Company company);
}