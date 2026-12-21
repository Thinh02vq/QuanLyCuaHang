# 🛒 Quản Lý Cửa Hàng (Store Management System)

Ứng dụng desktop quản lý cửa hàng xây dựng bằng **C# WinForms (.NET Framework 4.8)** và **SQL Server**, hỗ trợ quản lý bán hàng, hàng hóa, nhân viên, khách hàng và báo cáo doanh thu.

## Về project này
* **Giai đoạn phát triển ban đầu:** 2022 – 2023 (đồ án học tập về C# WinForms & SQL Server).
* **Cập nhật gần nhất (12/2026):** Cấu trúc lại mã nguồn, gia cố bảo mật/toàn vẹn dữ liệu, xử lý lỗi vòng đời form và rò rỉ tiến trình Excel COM, bổ sung bộ Unit Test (MSTest) cùng báo cáo kiểm thử thủ công.

## Các tính năng chính
* **Xác thực người dùng:** Đăng nhập, đăng xuất và quản lý vòng đời cửa sổ ứng dụng.
* **Quản lý Bán hàng (`HoaDon`):** Lập hóa đơn, tự động tính thành tiền/chiết khấu, trừ tồn kho khi lưu và hoàn kho khi xóa; giữ nguyên đơn giá lịch sử (`ChiTietHD.DonGia`).
* **Quản lý Hàng hóa (`HangHoa`):** Thêm, sửa, xóa và theo dõi số lượng tồn kho, giá nhập, giá bán.
* **Quản lý Nhân viên & Khách hàng (`NhanVien`, `KhachHang`):** Lưu trữ, cập nhật và kiểm soát ràng buộc dữ liệu.
* **Thống kê & Xuất báo cáo (`ThongKe`):** Lọc doanh thu theo khoảng thời gian; hỗ trợ xuất hóa đơn và báo cáo doanh thu ra file Excel (`.xlsx`).

## Điểm nổi bật về kỹ thuật
* **Phòng chống SQL Injection:** Toàn bộ truy vấn sử dụng `SqlParameter` thay vì nối chuỗi.
* **Toàn vẹn dữ liệu:** Bọc `SqlTransaction` (kết hợp `UPDLOCK, ROWLOCK`) khi lưu/xóa hóa đơn để đồng bộ tồn kho; bắt mã lỗi khóa ngoại SQL (`547`) khi xóa bản ghi đang được tham chiếu.
* **Tách logic nghiệp vụ:** Đưa logic tính tiền, tồn kho và validate dữ liệu ra các lớp thuần (`InvoiceCalculator.cs`, `InputValidator.cs`) để kiểm thử độc lập.
* **Quản lý tài nguyên & giao diện:** Giải phóng triệt để đối tượng COM Excel (`Marshal.FinalReleaseComObject` + ghi mảng 2 chiều `object[,]`) tránh kẹt tiến trình `EXCEL.EXE`; xử lý cờ `IsLogout` và chặn mở trùng form con.

## Công nghệ sử dụng
* **Ngôn ngữ & nền tảng:** C# (.NET Framework 4.8)
* **Giao diện:** WinForms
* **Truy cập dữ liệu:** ADO.NET (`System.Data.SqlClient`)
* **Cơ sở dữ liệu:** SQL Server
* **Xuất file:** Microsoft Excel Interop
* **Kiểm thử:** MSTest (`QuanLyCuaHang.Tests`)

## Cấu trúc thư mục chính
```text
QuanLyCuaHang/
├── QuanLyCuaHang/
│   ├── Class/
│   │   ├── Functions.cs          # Kết nối SQL, helper & transaction
│   │   ├── InvoiceCalculator.cs  # Tính thành tiền, chiết khấu & tồn kho
│   │   └── InputValidator.cs     # Kiểm tra dữ liệu đầu vào
│   ├── ...                       # Các form (DangNhap, TrangChu, HangHoa, KhachHang, NhanVien, HoaDon, ThongKe)
│   └── App.config                # Chuỗi kết nối SQL Server
├── QuanLyCuaHang.Tests/          # Unit Tests (MSTest)
├── images/                       # Ảnh chụp giao diện demo
├── database.sql                  # Script khởi tạo CSDL & dữ liệu mẫu
└── TEST_CASES.md                 # Báo cáo kết quả kiểm thử
```

## Yêu cầu môi trường
* Hệ điều hành Windows.
* Visual Studio có cài workload **.NET desktop development** (.NET Framework 4.8).
* SQL Server & SQL Server Management Studio (SSMS).
* **Microsoft Excel** (cần thiết để chạy chức năng xuất hóa đơn/báo cáo qua Interop).

## Hướng dẫn cài đặt

### 1. Tải mã nguồn (Khuyến khích dùng `git clone`)
Sử dụng `git clone` để tránh lỗi Windows chặn file tải về (*Mark of the Web*):
```bash
git clone https://github.com/Thinh02vq/QuanLyCuaHang.git
```

> **Lưu ý nếu tải bằng file ZIP:** Trước khi giải nén, chuột phải vào **file `.zip`** vừa tải → **Properties** → tab **General** → tích chọn **Unblock** → **Apply** → **OK**, sau đó mới giải nén và mở `.sln` bằng Visual Studio (tránh lỗi `MSB3821`).

### 2. Khởi tạo cơ sở dữ liệu
1. Mở **SQL Server Management Studio (SSMS)**.
2. Mở file `database.sql` trong thư mục gốc của project.
3. Nhấn **Execute (`F5`)** để khởi tạo database `QuanLyCuaHang`, các bảng và dữ liệu mẫu.
4. Mở file `QuanLyCuaHang/App.config`, thay `YOUR_SERVER_NAME` trong `connectionStrings` bằng tên SQL Server trên máy của bạn.

### 3. Chạy ứng dụng
Mở file `QuanLyCuaHang.sln` bằng Visual Studio và nhấn **`F5`** để chạy.
* **Tài khoản demo mặc định:** `admin` / `123456`

## Kiểm thử (Testing)
* **Unit Tests (`QuanLyCuaHang.Tests` — MSTest):** **16 test case** (hoặc **18** nếu đã thêm 2 ca biên mở rộng) bao phủ logic tính thành tiền, chiết khấu, kiểm soát tồn kho (`InvoiceCalculatorTests.cs`) và validate dữ liệu đầu vào/biên (`InputValidatorTests.cs`).
  * *Cách chạy:* Trong Visual Studio, mở **Test → Test Explorer** (`Ctrl + E, T`) → **Run All Tests**.
* **Manual & Functional Test Cases ([`TEST_CASES.md`](TEST_CASES.md)):** **18 kịch bản** kiểm thử chức năng, bảo mật (SQL Injection), khóa ngoại, transaction, rò rỉ tiến trình `EXCEL.EXE` và vòng đời form (đã kiểm thử và đạt `Pass`).

## Hướng cải tiến tiếp theo
* Áp dụng băm mật khẩu bằng **BCrypt** (mở rộng cột `Users.MatKhau`).
* Chuyển kiểu cột tiền tệ/số lượng từ `float` sang `decimal(18, 2)` trong `database.sql`.
* Thay `Microsoft.Office.Interop.Excel` bằng thư viện độc lập (như **ClosedXML**) để xuất `.xlsx` không phụ thuộc Microsoft Office.
* Siết chặt định dạng kiểm tra số điện thoại trong `InputValidator` và bổ sung Integration Test cho tầng CSDL (chạy trên DB test riêng).
* Cải thiện giao diện (UI/UX).

## - Một số giao diện demo:
### Demo Giao Diện: Tài khoản và mật khẩu mặc định cho tài khoản admin là: TK:`admin`, MK:`123456` (để dễ dàng đăng nhập và kiểm tra tính năng).

![Giao diện đăng nhập](images/login.png)


![Giao diện chính](images/trangchu.png)

![Giao diện nhân viên](images/nhanvien.png)

![Giao diện khách hàng](images/khachhang.png)

![Giao diện hoá đơn](images/hoadon.png)

![Giao diện thống kê](images/thongke.png)

---

### Lời kết
Cảm ơn bạn đã dành thời gian ghé thăm và tìm hiểu về project này! 
Nếu bạn có bất kỳ góp ý nào để project hoàn thiện hơn, đừng ngần ngại chia sẻ với tôi nhé. 
*Chúc bạn một ngày làm việc và học tập hiệu quả!*
