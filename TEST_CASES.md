# Báo Cáo Kiểm Thử — QuanLyCuaHang

- **Ngày cập nhật:** 21/12/2026
- **Môi trường kiểm thử:** Windows, .NET Framework 4.8 (C# 7.3), SQL Server, Microsoft Visual Studio (MSTest).
- **Cơ sở dữ liệu:** `QuanLyCuaHang` (6 bảng, ràng buộc khóa ngoại qua `database.sql`).
- **Tổng hợp kết quả:** 18/18 Unit Tests `Pass` | 18/18 Manual Test Cases `Pass`.

---

## 1. Automated Unit Tests (`QuanLyCuaHang.Tests` — MSTest)

| Nhóm test | File test | Số lượng | Nội dung kiểm tra chính | Trạng thái |
| :--- | :--- | :---: | :--- | :--- |
| Tính toán hóa đơn & tồn kho | `InvoiceCalculatorTests.cs` | 11 | Thành tiền (0%, 10%, 100%), đơn giá bằng `0` (hàng tặng/khuyến mãi), chặn SL ≤ 0, đơn giá âm, giảm giá ngoài 0–100%, trừ kho hợp lệ/hết sạch/vượt tồn | Pass |
| Kiểm tra dữ liệu đầu vào | `InputValidatorTests.cs` | 7 | `TryParse` số không âm/dương, biên giảm giá 0–100%, SĐT rỗng/mặt nạ `(  )    -`, thứ tự `TuNgay <= DenNgay` (gồm giao mốc năm `2026-12-31` → `2027-01-01`) | Pass |

---

## 2. Manual & Functional Test Cases

| Mã TC | Màn hình | Loại test | Kịch bản & dữ liệu kiểm thử | Kết quả mong đợi | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| TC-01 | `DangNhap` | Negative | Để trống ô nhập hoặc nhập sai mật khẩu rồi bấm Đăng Nhập | Hiện cảnh báo lỗi, giữ nguyên tại form đăng nhập | Pass |
| TC-02 | `DangNhap` | Positive | Đăng nhập tài khoản mặc định `admin` / `123456` | Đăng nhập thành công, ẩn form đăng nhập và mở `Trang Chủ` | Pass |
| TC-03 | `TrangChu` | UI / Navigation | Mở mục `Thông Tin` ở cả nút và menu; bấm mở `Nhân Viên` 2 lần liên tiếp | Cả 2 chỗ `Thông Tin` hoạt động; `frmNhanVien` chỉ mở 1 cửa sổ duy nhất | Pass |
| TC-04 | `TrangChu` / `DangNhap` | Lifecycle | Bấm `Đăng Xuất` (và menu `Thoát`), sau đó đăng nhập lại rồi bấm dấu `X` trên `Trang Chủ` | Đăng xuất quay về `FrmDangNhap` gốc đã xóa mật khẩu; bấm `X` thoát hẳn tiến trình | Pass |
| TC-05 | `HangHoa`, `KhachHang`, `NhanVien` | Security | Thêm và sửa bản ghi chứa dấu nháy đơn `'` (VD: `Áo thun 'S'`, `Khách 'VIP'`) | Lưu và cập nhật bình thường nhờ `SqlParameter`, giữ nguyên dấu `'`, không lỗi SQL | Pass |
| TC-06 | `HangHoa` | Negative | Nhập `SoLuong = abc`, `GiaNhap = -5`, `GiaBan = -1` khi thêm/sửa | Hiện cảnh báo đúng tên trường (`Số lượng` / `Giá nhập` / `Giá bán`), không crash | Pass |
| TC-07 | `KhachHang`, `NhanVien` | Boundary | Để trống/chỉ chừa mặt nạ SĐT; nhập `KhachHang.MaKhachHang` > 10 ký tự (bấm `Thêm`) hoặc `NhanVien.DienThoai` > 15 ký tự (chọn dòng rồi bấm `Sửa`) | Chặn lưu bằng thông báo rõ ràng, không gây lỗi cắt chuỗi từ SQL Server; ô khóa chính tự khóa sau khi lưu thành công | Pass |
| TC-08 | `HoaDon` | Positive / Negative | Chọn nhân viên ở `cboMaNV`; lưu trùng một `MaHang` trong cùng hóa đơn | Tự điền đúng `TenNhanVien`; chặn thêm trùng mặt hàng đã có trong hóa đơn | Pass |
| TC-09 | `HoaDon` | Boundary | Dán `abc` / `-5` vào `txtSoLuong`; nhập `SoLuong = 0`; nhập `GiamGia = 101` rồi bấm Lưu | Phím chữ/âm bị chặn bởi `KeyPress`; giá trị dán/biên lỗi bị chặn ở `btnLuu_Click` | Pass |
| TC-10 | `HoaDon` | Data Integrity | Thêm mặt hàng `TEST_SP2` (tồn `5`) với SL `10` | Báo thiếu tồn kho; `SqlTransaction` không tạo dòng lỗi, tồn kho vẫn là `5` | Pass |
| TC-11 | `HoaDon` | Positive / Transaction | Lập hóa đơn gồm `TEST_SP1` (SL 2, giảm 10%) và `TEST_SP2` (SL 3, giảm 0%) | `TongTien = 330,000`; trong DB `TEST_SP1` còn `8`, `TEST_SP2` còn `2` | Pass |
| TC-12 | `HoaDon` / `HangHoa` | Data Integrity | Sửa `HangHoa.GiaBan` của `TEST_SP1` lên `120,000` rồi mở lại hóa đơn cũ | Đơn giá trên hóa đơn cũ vẫn giữ nguyên `100,000` (lấy từ `ChiTietHD.DonGia`) | Pass |
| TC-13 | `HangHoa`, `KhachHang`, `NhanVien` | Negative / FK | Thử xóa `TEST_SP1`, `TEST_KH1`, `TEST_NV1` khi đang được tham chiếu bởi hóa đơn | Bắt mã lỗi khóa ngoại SQL `547`, hiện thông báo chặn xóa thân thiện, không crash | Pass |
| TC-14 | `HoaDon` | Positive / Transaction | Xóa hóa đơn test ở TC-11 | Xóa cả `ChiTietHD` và `HoaDon`; hoàn tồn kho `TEST_SP1` về `10`, `TEST_SP2` về `5` | Pass |
| TC-15 | `HoaDon` | Boundary / Negative | Mở hóa đơn `HDB_EMPTY_TEST` (0 dòng trong `ChiTietHD`) rồi bấm `In Hóa Đơn` | Hiện cảnh báo hóa đơn chưa có mặt hàng để xuất Excel, không lỗi COM/chỉ số | Pass |
| TC-16 | `HoaDon` | Positive / Privacy | Xuất hóa đơn có mặt hàng ra Excel (trên máy có cài Microsoft Excel) | Hiển thị đầy đủ mặt hàng, tổng tiền và thông tin mẫu (`Cửa Hàng Mẫu` / `0900 000 000`); đóng cửa sổ Excel thì tắt tiến trình | Pass |
| TC-17 | `ThongKe` | Boundary | Lọc `TuNgay > DenNgay`; lọc `TuNgay = DenNgay = hôm nay` | Chặn chọn ngược ngày; lọc cùng ngày khớp hoàn toàn `SUM(ThanhTien)` trong SSMS | Pass |
| TC-18 | `ThongKe` | Resource / Positive | Bấm `Xuất Excel` rồi chọn `Cancel`; sau đó xuất file `.xlsx` thật và theo dõi Task Manager (Details) | Bấm `Cancel` không sinh `EXCEL.EXE`; xuất xong file không dư dòng trống cuối và tiến trình `EXCEL.EXE` tự tắt sau 1–2 giây mà không cần đóng ứng dụng | Pass |

---

## 3. Lỗi phát hiện & đã xử lý trong quá trình kiểm thử

| Mã lỗi | Khu vực | Mô tả lỗi | Hướng xử lý |
| :--- | :--- | :--- | :--- |
| BUG-01 | `ThongKe.cs` (TC-18) | Sau khi xuất Excel thành công, tiến trình `EXCEL.EXE` vẫn treo ngầm tới khi tắt hẳn ứng dụng do còn đối tượng COM trung gian (*two-dot rule*) | Tách hàm `ExportToExcel`, ghi dữ liệu một lần bằng mảng `object[,]`, hứng và gọi `Marshal.FinalReleaseComObject` cho từng đối tượng COM trong `finally`, chạy `GC.Collect()` + `GC.WaitForPendingFinalizers()` sau khi thoát hàm |
| BUG-02 | `TrangChu.cs` / `DangNhap.cs` (TC-04) | `btnLogout_Click` nằm trong `Designer.cs`, chỉ `Hide()` form cũ và không gọi `Functions.Logout()`, gây chồng form ẩn và treo tiến trình khi đóng bằng dấu `X` | Chuyển sự kiện sang code-behind, gom chung `DangXuat()`, dùng cờ `IsLogout` với `ShowDialog()` và gọi `Application.Exit()` khi đóng `Trang Chủ` |
| BUG-03 | `HoaDon.cs` (TC-08) | `cboMaNV` nạp sai cột hiển thị (`"TenKhachHang"` thay vì `"MaNhanVien"`) | Sửa lại tham số `DisplayMember`/`ValueMember` về `"MaNhanVien"` |
| BUG-04 | `TrangChu.Designer.cs` | Tham chiếu thừa ảnh nền `Screenshot 2025-04-16 174725.png` trên `menuStrip1` và hàm trùng `mnuVaiNet_Click_1` | Reset `BackgroundImage` về `(none)`, xóa tài nguyên ảnh, dọn hàm trùng và `contextMenuStrip1` không dùng |

---

## 4. Hạn chế đã ghi nhận & hướng cải tiến (Backlog)

- **Kiểm tra SĐT (`InputValidator.HasPhoneDigits`):** Hiện chỉ xác nhận chuỗi có ít nhất 1 chữ số (dữ liệu rác như `"abc1"` vẫn lọt qua). Hướng sửa: kiểm tra chặt định dạng (chỉ cho phép số/khoảng trắng, độ dài 9–11 chữ số) hoặc dùng Regex chuẩn.
- **Kiểm thử tích hợp tầng DB & đồng thời:** Logic rollback `SqlTransaction` khi lỗi giữa chừng và tình huống nhiều người cùng xuất 1 mặt hàng hiện mới kiểm thử thủ công ở môi trường 1 người dùng. Hướng mở rộng: bổ sung Integration Test chạy trên DB test tách biệt (`QuanLyCuaHang_Test`).
- **Kiểu dữ liệu tiền tệ/số lượng (`database.sql`):** Chuyển từ `float` sang `decimal(18, 2)` để tránh sai số dấu phẩy động.
- **Bảo mật mật khẩu:** Áp dụng băm mật khẩu bằng **BCrypt** (mở rộng cột `Users.MatKhau` lên tối thiểu `nvarchar(100)`).
- **Xuất Excel không phụ thuộc Office:** Thay `Microsoft.Office.Interop.Excel` bằng thư viện độc lập (như **ClosedXML**) để chạy được trên máy trạm không cài Microsoft Excel.
- **Dọn mã dư trong `Functions.cs`:** Hợp nhất hàm trùng `GetDataToTableWithParams` và hoàn thiện/loại bỏ hàm trống `Logout()`.