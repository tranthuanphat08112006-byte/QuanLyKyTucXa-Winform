# Ghi nhận Kiến trúc & Đánh giá Tối ưu Hệ thống (`QuanLyKyTucXa`)

Tài liệu tổng hợp kết quả kiểm tra lớp `UserSession` trong tầng `DTO`, rà soát code dư thừa (dead code) và đánh giá các điểm có thể tối ưu về hiệu năng, tài nguyên và kiến trúc trên toàn bộ solution `QuanLyKyTucXa`.

---

## Phần 1: Ghi nhận kiến trúc 3 tầng — `UserSession` trong `QuanLyKyTucXa.DTO`

### 1. Kết luận kiểm tra phụ thuộc giữa các tầng
| Tầng | Dùng lệnh của tầng khác trong `UserSession.cs`? | Số chỗ gọi `UserSession` |
|---|---|---|
| `QuanLyKyTucXa.DAL` | **Không** — không có `SqlConnection`/`SqlCommand` hay truy vấn DB trong `UserSession.cs` | **0** |
| `QuanLyKyTucXa.BLL` | **Có** — `UserSession.cs` đang chứa logic thuộc tầng `BLL` | **19** (`TaiKhoanBLL`, `VaiTroBLL`, `ThongKeBLL`) |
| `QuanLyKyTucXa.GUI` | Không trực tiếp, nhưng `GUI` đang gọi các hàm nghiệp vụ/phiên từ `DTO` | **37** (`frmDangNhap`, `frmDoiMatKhau`, `MainForm`, các `UC*`) |

### 2. Chi tiết 3 nhóm logic `BLL` đang nằm trong `QuanLyKyTucXa.DTO\UserSession.cs`
Theo mô hình 3 tầng chuẩn, `DTO` chỉ nên chứa các class mô tả dữ liệu thuần túy, không giữ trạng thái toàn cục (global state) và không chứa quy tắc nghiệp vụ. Hiện tại `QuanLyKyTucXa.DTO\UserSession.cs` đang gánh 3 nhóm logic của `BLL`:

1. **Hard-code quy tắc vai trò (Role Business Rule)** (`UserSession.cs`, dòng 18–22):
   - Thuộc tính `IsAdmin` và `IsNhanVien` tự so sánh chuỗi `"Admin"`, `"NhanVien"` ngay trong `DTO`.
2. **Logic phân quyền / Authorization** (`UserSession.cs`, dòng 48–92):
   - `GetPermission(string maModule)` tự áp dụng quy tắc nghiệp vụ: nếu là `"Admin"` thì cấp toàn quyền `(true, true, true, true)` mà không cần tra ma trận phân quyền.
   - Các hàm `CanView`, `CanAdd`, `CanEdit`, `CanDelete` thực hiện kiểm tra quyền nghiệp vụ trực tiếp trong `DTO`.
3. **Quản lý vòng đời phiên đăng nhập (Session State)** (`UserSession.cs`, dòng 11–46 và 94–98):
   - Giữ trạng thái tĩnh `_permissions` (`Dictionary<string, PhanQuyenDTO>`) và `CurrentUser`.
   - Chứa các thao tác thay đổi trạng thái phiên `Login(...)`, `UpdatePermissions(...)`, `Logout()`.
   - Hệ quả: tầng `GUI` đang gọi thẳng `UserSession.Login(user, permissions)` (`frmDangNhap.cs:89`) và `UserSession.Logout()` (`MainForm.cs:324`) từ tầng `DTO`.

### 3. Đề xuất chuẩn hóa
- Chuyển `UserSession` từ `QuanLyKyTucXa.DTO` sang `QuanLyKyTucXa.BLL` (không gây circular dependency vì `GUI` đã tham chiếu `BLL`, còn `DAL` hoàn toàn không dùng `UserSession`).
- Cập nhật lại `using`/namespace ở `BLL` và `GUI` tương ứng để tầng `DTO` chỉ còn các class dữ liệu thuần túy.

---

## Phần 2: Code dư thừa / Không còn sử dụng (Dead Code)

| Hạng mục | Vị trí trong mã nguồn | Hiện trạng & Đánh giá |
|---|---|---|
| **Gói NuGet `ReaLTaiizor` (`3.8.2.1`)** | `QuanLyKyTucXa.GUI\packages.config`, `QuanLyKyTucXa.GUI\QuanLyKyTucXa.GUI.csproj:38-40` | **0 file `.cs`** trong toàn bộ solution tham chiếu hoặc sử dụng control từ gói này. Gỡ bỏ giúp giảm dung lượng build và bớt phụ thuộc thừa. |
| **Cụm Sao lưu / Phục hồi CSDL** | `TaiKhoanBLL.cs:357-387` (`BackupDatabase`, `RestoreDatabase`), `TaiKhoanDAL.cs:373-482`, `UIHelper.cs:478-504` (`CreateBackupIcon`) | Tổng cộng ~165 dòng ở `BLL`, `DAL`, `GUI` nhưng toàn bộ giao diện hiện tại **không có bất kỳ nút/form nào gọi tới**. *(Chỉ giữ nếu có kế hoạch khôi phục tính năng này lên UI.)* |
| **`TaiKhoanBLL.Register(...)`** | `QuanLyKyTucXa.BLL\TaiKhoanBLL.cs:54-107` | **Không được gọi** ở bất kỳ đâu (chức năng tạo tài khoản hiện đi qua `AddTaiKhoan`). Tiềm ẩn rủi ro bảo mật: mặc định `vaiTro = "Admin"`, không gọi `ValidatePasswordStrength` và không kiểm tra quyền. Nên xóa bỏ. |
| **Các Event Handler rỗng** | `MainForm.cs:354-361` (`pnlContainer_Paint`, `pnlMenu_Paint`, `pnlContainer_Paint_1`), `UCSinhVien.cs:229-231` (`button1_Click`), `UCThongKe.cs:286` (`pnlTopNav_Paint`) | Sinh ra do thao tác click nhầm trên WinForms Designer. Khi xóa cần gỡ luôn dòng đăng ký event tương ứng trong file `.Designer.cs`. |

---

## Phần 3: Đánh giá tối ưu hiệu năng, tài nguyên & chất lượng mã nguồn

### 1. [Ưu tiên Cao] Rò rỉ tài nguyên GDI (`Font`, `Region`, `GraphicsPath`)
- **Khởi tạo `new Font(...)` trong sự kiện `CellFormatting`**:
  - Sự kiện `CellFormatting` chạy liên tục mỗi khi `DataGridView` vẽ lại ô, cuộn trang hoặc rê chuột. Việc tạo mới `Font` mỗi lần vẽ làm tăng cấp phát bộ nhớ và tiêu tốn GDI handles.
  - Các vị trí gặp lỗi:
    - `UCDichVuTaiChinh.cs:722, 743`
    - `UCHopDong.cs:366`
    - `UCPhong.cs:336`
    - `UCSinhVien.cs:261, 275`
  - **Giải pháp**: Tạo 1 `static readonly Font` dùng chung (ví dụ `BoldCellFont`) hoặc kế thừa từ `UIHelper` thay vì `new Font(...)` bên trong `CellFormatting`.
- **Chưa giải phóng `Region` và `GraphicsPath` trong `QuanLyKyTucXa.GUI\UIHelper.cs`**:
  - Dòng 130 (`ModernMenuButton.UpdateRegion`): gán `this.Region = new Region(path)` mỗi lần resize mà không `Dispose()` `Region` cũ trước khi thay thế.
  - Dòng 410 (`CreateUserAvatarIcon`), dòng 435 (`CreateAccountIcon`), dòng 516 (`CreateEyeIcon`): khởi tạo `new GraphicsPath()` nhưng chưa bọc trong khối `using (...)`.

### 2. [Ưu tiên Trung bình] Truy vấn SQL Server trên từng phím gõ (`TextChanged`)
- **Vị trí**: `UCSinhVien.cs:233`, `UCPhong.cs:307`, `UCHopDong.cs:319`, `UCTaiKhoan.cs:476`.
- **Vấn đề**: Mỗi lần người dùng gõ hoặc xóa 1 ký tự trong ô tìm kiếm đều gọi thẳng câu lệnh SQL mới và rebind toàn bộ `DataGridView`.
- **Giải pháp**: Thêm `Timer` debounce khoảng `250–300ms` trước khi gọi BLL/DAL, hoặc lọc trực tiếp trên `DataView.RowFilter` nếu dữ liệu đã tải sẵn.

### 3. [Ưu tiên Trung bình] Khởi tạo `EnsureSchema()` rải rác & phụ thuộc chéo giữa các DAL
- **Vị trí**:
  - `SinhVienDAL.cs:17` gọi `new PhongDAL()`, `ThongKeDAL.cs:26-27` gọi `new PhongDAL()` và `new HoaDonDAL()` trong constructor chỉ để kích hoạt `EnsureSchema()`.
  - `TaiKhoanDAL.cs:17-21`: đặt `_schemaEnsured = true` **bên ngoài** khối `try/catch` của `EnsureSchema()`, nên nếu lần chạy đầu gặp lỗi kết nối hoặc lỗi DDL bị nuốt trong `catch`, các lần gọi sau vẫn bỏ qua `EnsureSchema()`.
- **Giải pháp**: Tập trung toàn bộ kiểm tra/khởi tạo schema (nếu vẫn giữ auto-migration) vào một lớp chuyên trách chạy duy nhất 1 lần khi khởi động ứng dụng, thay vì lồng ghép trong constructor của các DAL.

### 4. [Ưu tiên Thấp] Ngoại lệ, chuỗi kết nối dự phòng & Target Framework
- **Mất `InnerException` và stack trace gốc**: `DatabaseHelper.cs:56, 82, 108` đang viết `throw new Exception("...: " + ex.Message);` mà không truyền `ex` vào tham số thứ 2 (`new Exception("...", ex)`).
- **Lệch chuỗi kết nối dự phòng**: `DatabaseHelper.cs:25, 30` dùng `Data Source=ADMIN;...` trong khi `QuanLyKyTucXa.GUI\App.config:8` đang cấu hình `(localdb)\MSSQLLocalDB`.
- **Lệch Target Framework**: `QuanLyKyTucXa.DTO`, `QuanLyKyTucXa.DAL`, `QuanLyKyTucXa.BLL` đang nhắm `.NET Framework 4.7.2` (`v4.7.2`), còn `QuanLyKyTucXa.GUI` nhắm `.NET Framework 4.8` (`v4.8`). Nên đồng bộ toàn bộ lên `v4.8`.

---

## Phần 4: Lộ trình thực hiện đề xuất

### Gói 1 — Dọn dẹp an toàn (Ít rủi ro)
- [x] Gỡ gói NuGet `ReaLTaiizor` khỏi `packages.config` và `QuanLyKyTucXa.GUI.csproj`.
- [x] Xóa `TaiKhoanBLL.Register(...)`.
- [x] Xóa các event handler rỗng ở `MainForm`, `UCSinhVien`, `UCThongKe` (kèm xóa đăng ký event trong `.Designer.cs`).
- [ ] Sửa rò rỉ GDI: tái sử dụng `Font` tĩnh trong `CellFormatting` ở 4 UC; bọc `using` cho `GraphicsPath` và `Dispose()` `Region` cũ trong `UIHelper.cs`.
- [ ] Truyền `ex` làm `InnerException` trong `DatabaseHelper.cs`.

### Gói 2 — Chuẩn hóa kiến trúc & Tối ưu
- [x] Chuyển `UserSession` từ `QuanLyKyTucXa.DTO` sang `QuanLyKyTucXa.BLL` và cập nhật namespace ở `BLL` + `GUI`.
- [x] Quyết định giữ hoặc xóa cụm `BackupDatabase` / `RestoreDatabase` / `CreateBackupIcon` (đã xóa).
- [ ] Thêm `Timer` debounce (250–300ms) cho các ô tìm kiếm `TextChanged` ở `UCSinhVien`, `UCPhong`, `UCHopDong`, `UCTaiKhoan`.
- [ ] Gom `EnsureSchema()` về một điểm khởi tạo tập trung và sửa cờ `_schemaEnsured` trong `TaiKhoanDAL`.
- [ ] Đồng bộ `TargetFrameworkVersion` về `v4.8` cho cả `DTO`, `DAL`, `BLL`.
