# Hướng Dẫn Chạy Dự Án SSPS (Student Smart Printing Service)

Tài liệu này hướng dẫn bạn cách thiết lập cơ sở dữ liệu và chạy cả Backend (API) và Frontend (Web).

---

## 1. Thiết Lập Cơ Sở Dữ Liệu (SQL Server)

Dự án sử dụng **SQL Server (LocalDB hoặc Express)**.

### Bước 1: Kiểm tra chuỗi kết nối (Connection String)
Mở file `Backend/SSPS.API/appsettings.json` và kiểm tra mục `ConnectionStrings`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=SSPS_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
> [!NOTE]
> Nếu bạn sử dụng bản SQL Server khác (ví dụ: LocalDB), hãy đổi `Server=.\\SQLEXPRESS` thành `Server=(localdb)\\mssqllocaldb`.

### Bước 2: Tạo Cơ sở dữ liệu và Chèn dữ liệu mẫu (Seeding)
Mở terminal tại thư mục gốc của dự án hoặc thư mục `Backend/SSPS.API` và chạy lệnh sau:
```powershell
dotnet ef database update --project Backend/SSPS.API
```
Lệnh này sẽ:
- Tạo database `SSPS_DB`.
- Tạo tất cả các bảng cần thiết.
- Chèn dữ liệu mẫu (Tài khoản Admin, Sinh viên, Máy in, Cấu hình hệ thống).

---

## 2. Chạy Backend (API)

1. Mở terminal tại thư mục: `Backend/SSPS.API`
2. Chạy lệnh:
   ```powershell
   dotnet run
   ```
3. Sau khi chạy, bạn có thể truy cập Swagger để xem các API tại: `https://localhost:7000/index.html`

---

## 3. Chạy Frontend (Web)

1. Kiểm tra cấu hình API URL trong `Frontend/SSPS.Web/wwwroot/appsettings.json`:
   ```json
   {
     "ApiBaseUrl": "https://localhost:7000"
   }
   ```
2. Mở terminal mới tại thư mục: `Frontend/SSPS.Web`
3. Chạy lệnh:
   ```powershell
   dotnet run
   ```
4. Truy cập ứng dụng tại địa chỉ hiển thị trên terminal (thường là `https://localhost:5001`).

---

## 4. Tài Khoản Đăng Nhập Mặc Định

Dữ liệu mẫu đã chuẩn bị sẵn các tài khoản sau:

| Vai trò | MSSV (Username) | Mật khẩu |
| :--- | :--- | :--- |
| **Quản trị (SPSO)** | `SPSO001` | `123456` |
| **Sinh viên** | `2211234` | `123456` |

---

## 5. Xử Lý Lỗi Thường Gặp

### Lỗi 401 Unauthorized (Không thể tải dữ liệu)
Nếu bạn thấy thông báo lỗi **401 (Unauthorized)** sau khi đăng nhập:
1. **Lý do**: Thường do Token JWT đã hết hạn hoặc dữ liệu Database vừa được làm mới khiến Token cũ không còn hiệu lực.
2. **Cách sửa**: 
   - Hãy nhấn **Đăng xuất (Logout)**.
   - Sau đó nhấn **Đăng nhập (Login)** lại để nhận Token mới.
   - Nếu vẫn bị lỗi, hãy đảm bảo rằng Backend đã được chạy thành công.

### Lỗi SQL Server Connection
Nếu lệnh `database update` thất bại:
- Đảm bảo SQL Server Service (SQLEXPRESS) đang chạy trong Windows Services.
- Đảm bảo tài khoản Windows hiện tại có quyền tạo Database.
