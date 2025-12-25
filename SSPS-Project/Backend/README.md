# SSPS Backend API

Backend API cho hệ thống Student Smart Printing Service (SSPS) được xây dựng bằng **ASP.NET Core 8.0**.

## 📁 Cấu trúc Project

```
SSPS.API/
├── Controllers/          # API Controllers
│   ├── AuthController.cs       # Xác thực (Login/Logout)
│   ├── StudentController.cs    # Chức năng sinh viên
│   └── SPSOController.cs       # Chức năng SPSO
│
├── Models/              # Data Models
│   ├── Entities/        # Database Entities
│   │   ├── User.cs              # Người dùng
│   │   ├── Printer.cs           # Máy in
│   │   ├── PrintJob.cs          # Công việc in
│   │   ├── PagePurchase.cs      # Giao dịch mua trang
│   │   ├── SystemConfig.cs      # Cấu hình hệ thống
│   │   ├── PageAllocation.cs    # Cấp phát trang
│   │   ├── SystemReport.cs      # Báo cáo
│   │   └── ActivityLog.cs       # Nhật ký
│   └── DTOs/            # Data Transfer Objects
│       └── DTOs.cs              # Tất cả DTOs
│
├── Services/            # Business Logic
│   ├── Interfaces.cs            # Service Interfaces
│   └── AuthService.cs           # Auth Service Implementation
│
├── Data/                # Database Context
│   └── ApplicationDbContext.cs  # EF Core DbContext
│
├── Program.cs           # Entry point & Configuration
├── appsettings.json     # Configuration
└── SSPS.API.csproj      # Project file
```

## 🚀 Cài đặt và Chạy

### Yêu cầu
- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** hoặc **SQL Server Express**
- **Visual Studio 2022** hoặc **VS Code** (optional)

### Bước 1: Restore Dependencies
```bash
cd Backend/SSPS.API
dotnet restore
```

### Bước 2: Cấu hình Database
Mở `appsettings.json` và cập nhật connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SSPS_DB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Bước 3: Tạo Database
```bash
# Cài đặt EF Core tools (nếu chưa có)
dotnet tool install --global dotnet-ef

# Tạo migration
dotnet ef migrations add InitialCreate

# Tạo database
dotnet ef database update
```

### Bước 4: Chạy API
```bash
dotnet run
```

API sẽ chạy tại: `https://localhost:7000` (hoặc port khác được hiển thị trong console)

### Bước 5: Truy cập Swagger UI
Mở browser và truy cập: `https://localhost:7000`

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - Đăng nhập
- `POST /api/auth/logout` - Đăng xuất
- `GET /api/auth/me` - Lấy thông tin user hiện tại

### Student APIs
- `POST /api/student/print/upload` - Upload tài liệu
- `GET /api/student/printers` - Lấy danh sách máy in
- `POST /api/student/print/submit` - Gửi yêu cầu in
- `GET /api/student/print/history` - Xem lịch sử in
- `GET /api/student/print/history/{id}` - Chi tiết công việc in
- `GET /api/student/pages/balance` - Xem số dư trang
- `POST /api/student/pages/purchase` - Mua trang in
- `GET /api/student/pages/transactions` - Lịch sử mua trang
- `GET /api/student/reports/summary` - Báo cáo sử dụng

### SPSO APIs
- `GET /api/spso/printers` - Lấy tất cả máy in
- `POST /api/spso/printers` - Thêm máy in mới
- `PUT /api/spso/printers/{id}` - Cập nhật máy in
- `PATCH /api/spso/printers/{id}/status` - Bật/Tắt máy in
- `DELETE /api/spso/printers/{id}` - Xóa máy in
- `GET /api/spso/config` - Lấy cấu hình hệ thống
- `PUT /api/spso/config/{key}` - Cập nhật cấu hình
- `GET /api/spso/logs` - Xem nhật ký
- `GET /api/spso/reports` - Xem báo cáo hệ thống
- `GET /api/spso/reports/{id}` - Chi tiết báo cáo

## 🗄️ Database Schema

### Tables
- **Users** - Người dùng (Student/SPSO)
- **Printers** - Máy in
- **PrintJobs** - Công việc in
- **PagePurchases** - Giao dịch mua trang
- **SystemConfigs** - Cấu hình hệ thống
- **PageAllocations** - Lịch sử cấp phát trang
- **SystemReports** - Báo cáo hệ thống
- **ActivityLogs** - Nhật ký hoạt động

### Seed Data
Khi chạy migration, hệ thống sẽ tự động tạo:
- 1 tài khoản SPSO: `SPSO001` / `123456`
- 1 tài khoản Student demo: `2211234` / `123456`
- 3 máy in demo (PR001, PR002, PR003)
- Cấu hình hệ thống mặc định

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."  // Database connection
  },
  "Frontend": {
    "Url": "http://localhost:3000"  // Frontend URL cho CORS
  },
  "Jwt": {
    "Key": "...",           // Secret key cho JWT
    "Issuer": "SSPS.API",
    "Audience": "SSPS.Client",
    "ExpiryInMinutes": 60
  },
  "FileUpload": {
    "MaxFileSizeMB": 50,
    "AllowedExtensions": [".pdf", ".doc", ".docx", ".ppt", ".pptx"],
    "UploadPath": "uploads"
  }
}
```

## 🔐 Authentication

Hiện tại sử dụng demo authentication với:
- **Username**: StudentId (SPSO001 hoặc 2211234)
- **Password**: `123456`

**TODO**: Cần tích hợp với HCMUT_SSO thực tế trong production.

## 📦 NuGet Packages

- `Microsoft.EntityFrameworkCore` - ORM
- `Microsoft.EntityFrameworkCore.SqlServer` - SQL Server provider
- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT authentication
- `FluentValidation.AspNetCore` - Input validation
- `Hangfire.AspNetCore` - Background jobs
- `Swashbuckle.AspNetCore` - Swagger/OpenAPI

## 🔨 Development

### Thêm Migration mới
```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

### Xóa Database
```bash
dotnet ef database drop
```

### Build Project
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

## 📝 TODO

### High Priority
- [ ] Implement JWT token generation và validation
- [ ] Tích hợp HCMUT_SSO authentication
- [ ] Implement các Service còn lại (PrintService, PageService, etc.)
- [ ] Tích hợp SIUPay payment gateway
- [ ] Implement file upload và storage

### Medium Priority
- [ ] Add input validation với FluentValidation
- [ ] Implement Background Services (Hangfire jobs)
- [ ] Add comprehensive logging
- [ ] Add error handling middleware
- [ ] Add rate limiting

### Low Priority
- [ ] Add unit tests
- [ ] Add integration tests
- [ ] Add API documentation
- [ ] Performance optimization
- [ ] Add caching (Redis)

## 🐛 Troubleshooting

### Lỗi kết nối Database
- Kiểm tra SQL Server đã chạy chưa
- Kiểm tra connection string trong appsettings.json
- Thử chạy `dotnet ef database update` lại

### Lỗi Migration
- Xóa folder `Migrations` và tạo lại: `dotnet ef migrations add InitialCreate`
- Hoặc xóa database: `dotnet ef database drop` rồi update lại

### Port đã được sử dụng
- Thay đổi port trong `Properties/launchSettings.json`

## 📞 Support

Nếu gặp vấn đề, vui lòng tạo issue hoặc liên hệ team development.
