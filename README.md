[Türkçe](#tr) · [English](#english)

<a id="tr"></a>

# Görev Yönetim Sistemi

[Canlı demo](https://fatihbykll.github.io/apps/tasks/) · [Uygulama ekranı](https://fatihbykll.github.io/shots/angular.jpg)

Angular ile görev oluştur, düzenle ve Kanban panosunda taşı. Kayıtlar bu tarayıcıda kalır. .NET sunucusu, dosya yükleme ve ekip senkronizasyonu bu sürümde kapalıdır.

MilSOFT yaz stajımda geliştirdiğim bu uygulama, ekiplerin görevleri dört sütunlu bir Kanban panosunda takip etmesini sağlar. Bir görevin durumu, yorumları ve ekleri aynı kart üzerinden yönetilir.

**ASP.NET Core 10 · Angular 19 · PostgreSQL · Redis · SignalR**

## Uygulamada neler yapılabilir?

- **Planlama** — Görevleri öncelik ve kategoriye göre filtreleyin, kartları sütunlar arasında sürükleyin. Tekrarlayan işleri Hangfire ile zamanlayın.
- **Ekip çalışması** — Görevlere dosya ve yorum ekleyin. SignalR bildirimlerini sayfayı yenilemeden alın.
- **Raporlama** — Görev dağılımını grafiklerde inceleyin, sonuçları Excel veya PDF olarak dışa aktarın.

## Kodda nereden başlamalı?

| Katman | Sorumluluk |
| --- | --- |
| [Angular](Frontend/src/) | Pano, filtreler ve rapor ekranları |
| [API](Backend/TaskManagement.API/) | HTTP uçları, kimlik doğrulama ve bildirim bağlantıları |
| [Application](Backend/TaskManagement.Application/) | Uygulama servisleri ve veri aktarım modelleri |
| [Domain](Backend/TaskManagement.Domain/) | İş alanı modelleri |
| [Infrastructure](Backend/TaskManagement.Infrastructure/) | EF Core, veri erişimi ve arka plan işleri |

Örnek bir istek akışını incelemek için [TasksController](Backend/TaskManagement.API/Controllers/TasksController.cs) içindeki `GetAll` metodundan başlayın. Filtreler `TaskFilterDto` ile servise aktarılır.

## Yerel geliştirme

DTO dönüşümleri [C# uzantı metotları](Backend/TaskManagement.Application/Mappings/DtoExtensions.cs) ile yapılır. Ek lisans veya anahtar gerekmez.

.NET 10 SDK, `dotnet-ef` 10, Node.js 22, npm, PostgreSQL 16 ve Redis gerekir. Önce yerel bir PostgreSQL veritabanı oluşturun ve Redis’i başlatın.

```bash
git clone https://github.com/fatihbykll/TaskManagementSystem.git
cd TaskManagementSystem/Backend
dotnet restore TaskManagement.slnx
```

API projesinin yerel **.NET User Secrets** alanında aşağıdaki ayarları tanımlayın. Değerleri kaynak koduna veya sürüm kontrolündeki yapılandırma dosyalarına eklemeyin.

| Ayar | Beklenen değer |
| --- | --- |
| `ConnectionStrings:PostgresConnection` | Oluşturduğunuz veritabanının bağlantı bilgisi |
| `ConnectionStrings:RedisConnection` | Yerel Redis adresi |
| `JwtSettings:SecretKey` | Geliştirme ortamına özgü, rastgele üretilmiş imzalama anahtarı |

`Backend` dizininde veritabanı şemasını uygulayın ve API’yi başlatın.

```bash
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
dotnet run --project TaskManagement.API --launch-profile http
```

Yeni bir terminalde depo kökünden arayüzü başlatın.

```bash
cd Frontend
npm ci
npm start
```

[Arayüz](http://localhost:4200) · [Swagger](http://localhost:5116/swagger) · [Servis durumu](http://localhost:5116/health)

Yeni hesaplar standart kullanıcı rolüyle açılır. Yönetici yetkisini yalnızca kimliğini doğruladığınız bir hesaba, yetkili veritabanı yönetimi üzerinden verin. Önceden atanmış yönetici rollerini ayrıca gözden geçirin.

## Doğrulama

Depo kökünde aşağıdaki komutlarla arka uç testlerini ve arayüz derlemesini çalıştırabilirsiniz.

```bash
dotnet test Backend/TaskManagement.Tests/TaskManagement.Tests.csproj
npm --prefix Frontend run build
```

Elle kontrol için bir görev oluşturun, kartı başka bir sütuna taşıyın ve sayfayı yenileyin. Kartın son durumunun korunduğunu doğrulayın.

## Dağıtım

[Docker Compose](docker-compose.yml) servisleri ve [dağıtım betiği](deploy.sh) ayrı olarak sunulur. Dağıtımdan önce alan adı, TLS ve ortam değişkenlerini kendi altyapınıza göre gözden geçirin. Yerel `.env` dosyanızı ve erişim bilgilerinizi paylaşmayın.

---

<a id="english"></a>

## Task Management System

[Live demo](https://fatihbykll.github.io/apps/tasks/) · [App screenshot](https://fatihbykll.github.io/shots/angular.jpg)

Create, edit and move tasks on the Angular Kanban board. Tasks stay in this browser. The .NET server, file uploads and team sync are disabled in this edition.

I built this Kanban application during my MilSOFT internship. Teams can assign tasks to categories, move cards, add attachments and comments, and receive live SignalR updates.

### Local development

Install .NET 10, dotnet-ef 10, Node.js 22, PostgreSQL 16 and Redis. Create a dedicated development database. In the API project's .NET User Secrets, set `ConnectionStrings:PostgresConnection`, `ConnectionStrings:RedisConnection` and a randomly generated `JwtSettings:SecretKey`. Keep credentials outside version control.

```sh
cd Backend
dotnet restore TaskManagement.slnx
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
dotnet run --project TaskManagement.API --launch-profile http
```

In a second terminal, run `npm ci` and `npm start` from [Frontend](Frontend/). New accounts receive the standard user role. Assign administrator privileges separately after verifying the account.

### Verification

Use a separate test database. From the repository root, run `dotnet test Backend/TaskManagement.Tests/TaskManagement.Tests.csproj` and `npm --prefix Frontend run build`. Move a card and refresh the board to check persistence. The [DTO mapping code](Backend/TaskManagement.Application/Mappings/DtoExtensions.cs) uses C# extension methods.

[↑ Türkçe](#tr)
