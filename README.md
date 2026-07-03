# 🏢 Kurumsal B2B Finans & Yapay Zeka Risk Analiz Sistemi

Bu proje, şirketlerin finansal dayanıklılık metriklerini (Altman Z-Skoru, Springate) ve ESG (Çevresel, Sosyal, Yönetişim) performanslarını takip ederken; kurumsal sözleşmeleri ve hakediş belgelerini Yapay Zeka (AI) destekli bir altyapıyla analiz eden uçtan uca bir sistemdir.

Özellikle taşeron yönetimi, kurumsal yönetişim ve risk analizi süreçlerinde muhasebe ve finans departmanlarının karar alma mekanizmalarını dijitalleştirmek amacıyla tasarlanmıştır.

## 🚀 Projenin Temel Özellikleri

- **Temiz Mimari (Clean Architecture):** Bağımlılıkların (Dependency) içten dışa doğru ilerlediği, sürdürülebilir ve test edilebilir katmanlı yapı.
- **Finansal Metrik Görselleştirme:** Şirketlerin Altman Z-Skoru ve ESG metriklerinin Chart.js kullanılarak dinamik grafiklerle raporlanması.
- **Yapay Zeka Entegrasyonu:** Sözleşme içeriklerinin, sürdürülebilirlik raporlarının ve B2B dokümanların SOLID prensiplerine uygun "AI Ajans Mimarisi" ile taranıp risk (örn: iflas riski) veya pozitif uyum durumlarının raporlanması.
- **Güvenli Veri Akışı:** Repository Pattern ve DTO (Data Transfer Object) kullanımı ile veritabanı izolasyonu.

## 🛠️ Kullanılan Teknolojiler

- **Backend:** C# / .NET 8 Web API
- **Mimari:** Clean Architecture, Repository Pattern, Dependency Injection
- **Veritabanı:** Entity Framework Core (Code-First)
- **Frontend:** HTML5, CSS (Bootstrap 5), Vanilla JavaScript
- **Veri Görselleştirme:** Chart.js
- **API Güvenliği:** CORS Politikası Yönetimi

## ⚙️ Nasıl Çalıştırılır?

1. Projeyi bilgisayarınıza klonlayın.
2. Terminal üzerinden `SmartContractAPI.Web` dizinine gidin.
3. `dotnet run` komutu ile backend sunucusunu başlatın.
4. `SmartContractAPI.Frontend` klasöründeki `index.html` dosyasını tarayıcınızda açarak arayüze erişin.

---
*Bu sistem, modern yazılım mimarileri ile derinlemesine nicel veri analizi ve sektörel finansal vizyonun nasıl bir araya getirilebileceğini göstermek amacıyla geliştirilicek olan uygulamlar için bir ön çalışmadır.*