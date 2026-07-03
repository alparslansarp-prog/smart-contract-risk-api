using Microsoft.AspNetCore.Mvc;
using SmartContractAPI.Application.DTOs;
using SmartContractAPI.Application.Services;

namespace SmartContractAPI.Web.Controllers;

[ApiController]
[Route("api/[controller]")] // Erişim adresimiz: /api/companies
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCompany([FromBody] CompanyCreateDto dto)
    {
        var companyId = await _companyService.CreateCompanyAsync(dto);
        
        return Ok(new 
        { 
            Message = "Şirket ve finansal analiz metrikleri başarıyla kaydedildi!", 
            CompanyId = companyId 
        });
    }
}