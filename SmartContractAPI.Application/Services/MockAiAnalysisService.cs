namespace SmartContractAPI.Application.Services;

public class MockAiAnalysisService : IAiAnalysisService
{
    public async Task<string> AnalyzeDocumentAsync(string documentContent)
    {
        // Yapay zekanın "düşünme" süresini simüle ediyoruz (2 saniye bekleme)
        await Task.Delay(2000);

        string lowerContent = documentContent.ToLower();

        // Metnin içeriğine göre farklı analiz raporları döndürüyoruz
        if (lowerContent.Contains("iflas") || lowerContent.Contains("risk"))
        {
            return "AI ANALİZ RAPORU: DİKKAT! Bu dokümanda yüksek finansal risk ve iflas kelimeleri tespit edilmiştir. Şirketin Altman Z-Skoru ile çapraz kontrol yapılması şiddetle önerilir.";
        }
        else if (lowerContent.Contains("sürdürülebilirlik") || lowerContent.Contains("esg") || lowerContent.Contains("yeşil"))
        {
            return "AI ANALİZ RAPORU: Bu metin çevresel duyarlılık ve sürdürülebilirlik konularına odaklanmaktadır. Şirketin ESG Performans Skorunu olumlu yönde etkileyecek taahhütler içermektedir.";
        }
        else if (lowerContent.Contains("hakediş") || lowerContent.Contains("inşaat"))
        {
            return "AI ANALİZ RAPORU: Bu bir inşaat hakediş veya taşeron sözleşmesidir. Ödeme planları ve cezai şartlar standart yasal prosedürlere uygundur, majör bir risk tespit edilmemiştir.";
        }
        
        return "AI ANALİZ RAPORU: Doküman başarıyla tarandı. Belirgin bir finansal anomali veya hukuki risk unsuru bulunmamaktadır. Standart şirket evrakı olarak arşivlenebilir.";
    }
}