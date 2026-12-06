# HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY PHẦN MỀM QUẢN LÝ MAY MẶC (QL_MAYMAC)

---

## I. YÊU CẦU HỆ THỐNG

1. Hệ điều hành: Windows 10/11 (64-bit)
2. Visual Studio 2022 (bản Community trở lên)
   - Cài đặt kèm 2 Workload:
       + ASP.NET and web development
       + .NET desktop development
3. .NET 8 SDK (nếu Visual Studio chưa có sẵn, tải tại:
   https://dotnet.microsoft.com/download/dotnet/8.0)
4. SQL Server 2019 trở lên (Express/Developer đều được)
5. SQL Server Management Studio (SSMS) để thao tác với Database
6. (Tuỳ chọn) IIS Express hoặc Kestrel mặc định đi kèm Visual Studio để chạy Backend

---

## II. CÀI ĐẶT SQL SERVER VÀ PHỤC HỒI DATABASE

1. Cài đặt SQL Server:
   - Chạy file cài đặt SQL Server, chọn chế độ "Basic" hoặc "Custom".
   - Ghi nhớ tên Instance (mặc định thường là: MSSQLSERVER hoặc SQLEXPRESS).
   - Bật chế độ xác thực "SQL Server and Windows Authentication mode"
     (khuyến nghị) để dễ cấu hình chuỗi kết nối.

2. Cài đặt SQL Server Management Studio (SSMS):
   - Tải và cài đặt theo hướng dẫn mặc định.

3. Phục hồi (Restore) Database:
   - Mở SSMS, kết nối vào Server vừa cài (ví dụ: .\SQLEXPRESS).
   - Chuột phải vào "Databases" -> "Restore Database..."
   - Chọn file backup (.bak) đi kèm trong thư mục "Database" của solution
     (nếu có), hoặc chạy file script .sql đính kèm bằng cách:
       + Mở file .sql bằng SSMS
       + Nhấn Execute (F5) để tạo lại toàn bộ Database, bảng, và dữ liệu mẫu.
   - Đặt tên Database đúng như cấu hình trong file appsettings.json của
     Backend (xem mục III bên dưới), ví dụ: QL_MAYMAC.

---

## III. CẤU HÌNH CHUỖI KẾT NỐI (CONNECTION STRING) CHO BACKEND

1. Mở solution (.sln) bằng Visual Studio 2022.
2. Trong project "WebApp_QLMAYMAC-1", mở file "appsettings.json".
3. Sửa lại đoạn "ConnectionStrings" cho khớp với SQL Server vừa cài, ví dụ:

```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=.\\SQLEXPRESS;Database=QL_MAYMAC;
       User Id=sa;Password=<MatKhauCuaBan>;TrustServerCertificate=True;"
   }
```

   Lưu ý:
   - Nếu dùng Windows Authentication, thay đoạn User Id/Password bằng:
     "Trusted_Connection=True;"
   - Tên Server thay theo đúng Instance bạn đã cài (vd: localhost,
     .\SQLEXPRESS, hoặc tên máy\SQLEXPRESS).

---

## IV. CHẠY BACKEND (WebApp_QLMAYMAC-1)

1. Trong Visual Studio, chuột phải vào project "WebApp_QLMAYMAC-1"
   -> chọn "Set as Startup Project".
2. Nhấn F5 (hoặc bấm nút Start có biểu tượng mũi tên xanh) để build và
   chạy Backend.
3. Sau khi chạy thành công, trình duyệt sẽ tự mở giao diện Swagger tại
   địa chỉ dạng: https://localhost:7016/swagger
   (Cổng có thể khác tuỳ cấu hình, xem trong file
   "Properties/launchSettings.json" của project Backend).
4. GIỮ CHO BACKEND CHẠY (không tắt cửa sổ Console) trong suốt quá trình
   sử dụng phần mềm, vì Frontend (WPF) sẽ gọi API từ địa chỉ này.

---

## V. CẤU HÌNH ĐỊA CHỈ API CHO FRONTEND (WpfApp_QLMAYMAC-1)

1. Mở file cấu hình địa chỉ API trong project "WpfApp_QLMAYMAC-1"
   (thường nằm trong "Services/ApiClient.cs" hoặc file cấu hình tương tự).
2. Kiểm tra và đảm bảo BaseAddress trỏ đúng tới địa chỉ Backend đang chạy
   ở bước IV, ví dụ: https://localhost:7016/
3. Nếu chạy Backend và Frontend trên cùng 1 máy thì thường KHÔNG cần
   chỉnh sửa gì thêm (giữ nguyên localhost).
4. Nếu chạy trên 2 máy khác nhau (Backend 1 máy, Frontend 1 máy), thay
   "localhost" bằng địa chỉ IP thực của máy chạy Backend, ví dụ:
   https://192.168.1.10:7016/
   và đảm bảo Firewall của máy Backend cho phép truy cập cổng đó.

---

## VI. CHẠY FRONTEND (WpfApp_QLMAYMAC-1)

1. Trong Visual Studio, chuột phải vào project "WpfApp_QLMAYMAC-1"
   -> chọn "Set as Startup Project".
   (Lưu ý: Backend ở bước IV phải đang chạy trước khi mở Frontend).
2. Nhấn F5 để build và chạy ứng dụng WPF.
3. Màn hình đăng nhập sẽ hiện ra. Đăng nhập bằng tài khoản có sẵn trong
   Database (được tạo từ bước phục hồi Database ở mục II), ví dụ:
       Tài khoản: (mã nhân viên, ví dụ NV001)
       Mật khẩu:  (mật khẩu chung 123456)

---

## VII. CHẠY ĐỒNG THỜI CẢ BACKEND VÀ FRONTEND (KHUYẾN NGHỊ)

Cách 1 - Dùng Multiple Startup Projects trong Visual Studio:
   1. Chuột phải vào Solution -> "Configure Startup Projects..."
   2. Chọn "Multiple startup projects".
   3. Đặt Action = "Start" cho cả 2 project:
        - WebApp_QLMAYMAC-1  (Backend)
        - WpfApp_QLMAYMAC-1  (Frontend)
   4. Đảm bảo thứ tự Backend nằm phía trên (chạy trước Frontend).
   5. Nhấn OK, sau đó nhấn F5 -> cả 2 ứng dụng sẽ tự khởi động cùng lúc.

Cách 2 - Chạy thủ công từng project (như mục IV và VI ở trên).

---

## VIII. XỬ LÝ LỖI THƯỜNG GẶP

1. Lỗi không kết nối được Database:
   - Kiểm tra lại chuỗi kết nối trong "appsettings.json".
   - Kiểm tra SQL Server đã bật chế độ TCP/IP (SQL Server Configuration
     Manager -> SQL Server Network Configuration -> Protocols).
   - Kiểm tra dịch vụ SQL Server đang chạy (Services.msc).

2. Lỗi Frontend không gọi được API (Connection refused):
   - Đảm bảo Backend đang chạy và không bị tắt.
   - Kiểm tra đúng cổng (port) và địa chỉ BaseAddress trong Frontend.
   - Nếu dùng HTTPS tự ký (self-signed certificate) mà bị lỗi chứng chỉ,
     có thể cần chạy lệnh sau trong Command Prompt (một lần duy nhất):
     ```bash
     dotnet dev-certs https --trust
     ```

3. Lỗi thiếu SDK/Runtime:
   - Cài đặt .NET 8 SDK theo đường link ở mục I.3.

4. Lỗi restore NuGet package khi mở solution:
   - Chuột phải vào Solution -> "Restore NuGet Packages".
   - Đảm bảo máy có kết nối Internet trong lần đầu mở project.

---

**HẾT HƯỚNG DẪN - LIÊN HỆ NGƯỜI THỰC HIỆN NẾU CẦN HỖ TRỢ THÊM**
