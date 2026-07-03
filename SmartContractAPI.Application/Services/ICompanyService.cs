using SmartContractAPI.Application.DTOs;

namespace SmartContractAPI.Application.Services;

public interface ICompanyService
{
    // Asenkron bir kayıt işlemi yapacağımızı belirtiyoruz
    Task<Guid> CreateCompanyAsync(CompanyCreateDto dto);
}