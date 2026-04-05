# Project Summary: Hệ Thống Quản Lý Công Nợ (ASP.NET Core MVC)

## 1. Tổng Quan Kiến Trúc (Architectural Overview)
Dự án được xây dựng trên nền tảng **ASP.NET Core MVC** (Target Framework: .NET 10.0), áp dụng mô hình kiến trúc Layered đơn giản nhưng có tùy biến mạnh thông qua một thư viện kết nối trung gian (`VPConnectDB`). 

Dưới góc nhìn của một Senior .NET Developer, dự án này là sự kết hợp giữa tư duy lập trình truyền thống (Direct Data Access) và các tính năng hiện đại của Web Framework.

### Các thành phần chính:
- **Presentation Layer**: Sử dụng ASP.NET Core MVC, Razor Views, Bootstrap 5, và ApexCharts cho báo cáo.
- **Data Access Layer (DAL)**: 
    - Sử dụng thư viện đóng gói `VPConnectDB.dll`.
    - Truy cập dữ liệu qua ADO.NET (`Microsoft.Data.SqlClient`) kết hợp với các Function/Stored Procedures trong SQL Server.
- **Configuration & State Management**: 
    - Quản lý cấu hình qua lớp Static `HeThong.cs`.
    - Lưu trữ thông tin kết nối trong Windows Registry (một cách tiếp cận đặc thù thường thấy trong các giải pháp chuyển đổi từ Desktop sang Web).
    - Sử dụng `Session` để quản lý trạng thái người dùng.

---

## 2. Chi Tiết Kỹ Thuật (Technical Stack)
- **Framework**: .NET 10.0 (Core)
- **Database**: SQL Server (CSDL: `KTCongNo`)
- **Library**: 
    - `Microsoft.Data.SqlClient`: Giao tiếp SQL chính.
    - `VPConnectDB`: Framework tùy chỉnh để mapping dữ liệu tự động giữa Model và Table.
    - `Blazor-ApexCharts`: Hiển thị biểu đồ báo cáo.
    - `System.Text.Json`: Xử lý dữ liệu JSON.

---

## 3. Phân Tích Luồng Xử Lý (Logic Flow)

### 3.1. Khởi tạo hệ thống (App Startup)
Trong `Program.cs`, hệ thống thực hiện:
1. Đọc thông tin SQL từ `HeThong.cs`.
2. Ghi cấu hình vào Registry thông qua `VPConnectDB`.
3. Kiểm tra kết nối SQL ngay khi khởi động. Nếu lỗi, điều hướng sang trang `LoiKetNoi`.

### 3.2. Quản lý dữ liệu (Data Management)
Hầu hết các Controller đều kế thừa từ `BaseController`. 
- **BaseController**: Thực hiện gán các danh sách dùng chung (DMTK, DMNCC, DMHH...) vào `ViewBag` trước mỗi Action bằng `OnActionExecutionAsync`. Điều này giúp các Form luôn có sẵn dữ liệu cho DropdownList.
- **Feature Controllers**: (Ví dụ: `HoaDonMuaHangController`)
    - Sử dụng `VPConnectDB.Csharps.LoadData.GetDataFromDB` để lấy dữ liệu.
    - Sử dụng `VPConnectDB.Csharps.LoadData.SaveDataToDB` để thực hiện các thao tác CRUD (Add/Edit/Delete).
    - Tận dụng `SqlTransaction` để đảm bảo tính toàn vẹn dữ liệu khi lưu cả Master và Detail đồng thời.

---

## 4. Hệ Thống Dữ Liệu (Database Schema)
Dựa trên mã nguồn, hệ thống quản lý các bảng chính:
- **Danh mục**: `DMTK` (Tài khoản), `DMNCC` (Nhà cung cấp), `DMHH` (Hàng hóa), `DMKho`, `NganHang`.
- **Nghiệp vụ (Master-Detail)**: 
    - `HoaDonMuaHang` - `CTHoaDonMuaHang`
    - `PhieuNhap` - `CTPhieuNX`
    - `PhieuThu`, `PhieuChi`, `GiayBaoNo`, `GiayBaoCo`.
- **Báo cáo**: Kết xuất dữ liệu qua các Function như `f_Relation()` để lấy metadata quan hệ giữa các bảng.

---

## 5. Đánh Giá Chuyên Môn (Senior Review)

### Ưu điểm:
- **Tính nhất quán**: Cách xử lý dữ liệu (GetData/SaveData) rất đồng bộ trên toàn bộ dự án.
- **Tốc độ thực thi**: Sử dụng ADO.NET trực tiếp (qua Wrapper) giúp hiệu năng truy vấn cao hơn so với các ORM nặng nề như EF Core trong một số kịch bản nghiệp vụ phức tạp.
- **Tính thực tiễn**: Giải quyết tốt bài toán Master-Detail trong kế toán (lưu hóa đơn và chi tiết hóa đơn trong một transaction).

### Điểm cần lưu ý/Cải tiến:
- **Tight Coupling**: Controller đang nắm giữ quá nhiều logic truy cập dữ liệu. Nên tách ra `Service Layer` hoặc `Repository Pattern` để dễ viết Unit Test.
- **Static State Management**: Lớp `HeThong` sử dụng các thuộc tính static `P_ThamSo`, `P_ThongBao`. Trong môi trường Web (đa luồng), việc dùng static để lưu trạng thái xử lý có thể dẫn đến xung đột dữ liệu giữa các người dùng khác nhau (Race Condition).
- **Registry Dependency**: Việc sử dụng Windows Registry hạn chế khả năng triển khai dự án trên Linux/Docker. Nên chuyển hoàn toàn sang `appsettings.json` hoặc Environment Variables.
- **Dependency Injection**: Dự án chưa tận dụng tối đa DI của .NET Core cho các Business Logic.

---
**Người thực hiện: Antigravity AI (Senior .NET Arch)**
