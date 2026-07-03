using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// AppDbContext'i ve SQL Server'ı servislere ekliyoruz
builder.Services.AddDbContext<SmartContractAPI.Infrastructure.Data.AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Application katmanındaki servislerimizi API'ye tanıtıyoruz
builder.Services.AddScoped<SmartContractAPI.Application.Services.ICompanyService, SmartContractAPI.Application.Services.CompanyService>();    
// Repository Pattern Kaydı
builder.Services.AddScoped<SmartContractAPI.Application.Repositories.ICompanyRepository, SmartContractAPI.Infrastructure.Repositories.CompanyRepository>();

// AI ve Doküman servislerinin sisteme tanıtılması
builder.Services.AddScoped<SmartContractAPI.Application.Services.IAiAnalysisService, SmartContractAPI.Application.Services.MockAiAnalysisService>();
builder.Services.AddScoped<SmartContractAPI.Application.Repositories.IDocumentRepository, SmartContractAPI.Infrastructure.Repositories.DocumentRepository>();
builder.Services.AddScoped<SmartContractAPI.Application.Services.IDocumentService, SmartContractAPI.Application.Services.DocumentService>();
// Controller yapısını sisteme ekliyoruz (BUNU YENİ EKLEDİK)
builder.Services.AddControllers();
// Frontend'den gelecek isteklere izin veren CORS politikası
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => 
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// OpenAPI Desteği
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
// CORS politikasını aktifleştiriyoruz
app.UseCors("AllowAll");

// Gelen istekleri Controller sınıflarına yönlendiriyoruz (BUNU YENİ EKLEDİK)
app.MapControllers();

app.Run();