# TalkingApp MVP

TalkingApp MVP, mikro servis mimarisi üzerine kurulu bir konuşma uygulamasıdır. Kullanıcıların gerçek zamanlı mesajlaşma, kimlik doğrulama, ödeme işlemleri ve daha fazlasını gerçekleştirebileceği modern bir platform sağlar.

## Özellikler

- **Gerçek Zamanlı Mesajlaşma**: SignalR ile anlık mesajlaşma
- **Kimlik Doğrulama**: JWT tabanlı güvenli giriş sistemi
- **Ödeme Entegrasyonu**: Iyzico ile güvenli ödeme işlemleri
- **Mikro Servis Mimarisi**: Ölçeklenebilir ve modüler yapı
- **Admin Paneli**: Yönetim ve raporlama özellikleri
- **Responsive UI**: React ve Tailwind CSS ile modern arayüz

## Teknoloji Stack

### Backend
- **ASP.NET Core**: Web API ve mikro servisler
- **Entity Framework Core**: ORM
- **MSSQL**: Veritabanı
- **Redis**: Önbellekleme
- **RabbitMQ**: Mesaj kuyruğu
- **Hangfire**: Arka plan işleri
- **SignalR**: Gerçek zamanlı iletişim

### Frontend
- **React 19**: Kullanıcı arayüzü
- **TypeScript**: Tip güvenliği
- **Vite**: Build tool
- **Redux Toolkit**: State yönetimi
- **Tailwind CSS**: Stil
- **React Router**: Yönlendirme

## Gereksinimler

- .NET 8.0 veya üzeri
- Node.js 18+ ve npm
- MSSQL Server
- Redis (opsiyonel)
- RabbitMQ (opsiyonel)

## Kurulum

### Backend Kurulumu

1. Repository'yi klonlayın:
   ```bash
   git clone <repository-url>
   cd TalkingAppMVP/TalkingAppMvp.APP
   ```

2. MSSQL veritabanını oluşturun ve bağlantı dizesini `TalkingApp.API/appsettings.json` dosyasında güncelleyin.

3. Gerekli paketleri yükleyin:
   ```bash
   dotnet restore
   ```

4. Veritabanı migrasyonlarını çalıştırın:
   ```bash
   dotnet ef database update
   ```

### Frontend Kurulumu

1. UI klasörüne gidin:
   ```bash
   cd ../TalkingAppMvp.UI
   ```

2. Bağımlılıkları yükleyin:
   ```bash
   npm install
   ```

## Çalıştırma

### Backend'i Başlatma

API projesini çalıştırın:
```bash
cd TalkingAppMvp.APP/TalkingApp.API
dotnet run
```

Swagger dokümantasyonuna erişmek için: `https://localhost:5001/swagger`

### Frontend'i Başlatma

```bash
cd TalkingAppMvp.UI
npm run dev
```

Uygulama `http://localhost:5173` adresinde çalışacaktır.

## Mikro Servisler

- **IdentityService**: Kullanıcı kimlik doğrulama ve yönetimi
- **MessageService**: Mesajlaşma işlevselliği
- **PaymentService**: Ödeme işlemleri
- **OrderService**: Sipariş yönetimi
- **NotificationService**: Bildirimler
- **ReportService**: Raporlama
- **SubscriberService**: Abonelik yönetimi
- **AnalyticService**: Analitik ve istatistikler

## Yapılandırma

`appsettings.json` dosyasında aşağıdaki ayarları yapılandırın:

- **CORS**: İzin verilen origin'ler
- **Auth**: JWT ayarları
- **MsSql**: Veritabanı bağlantısı
- **Redis**: Önbellek bağlantısı
- **RabbitMq**: Mesaj kuyruğu ayarları
- **Iyzico**: Ödeme API ayarları
- **Smtp**: E-posta ayarları

## Testler

Testleri çalıştırmak için:
```bash
dotnet test
```

## Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Push edin (`git push origin feature/AmazingFeature`)
5. Pull Request açın

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.</content>
<filePath>README.md