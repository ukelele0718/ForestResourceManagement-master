# Thống kê dự án — ForestResourceManagement

> Báo cáo tự động về tình trạng mã nguồn, được tạo ngày **2026-04-21**.
> Phạm vi quét: toàn bộ thư mục `d:\down\ForestResourceManagement-master`.

---

## 1. Tổng quan dự án

| Thuộc tính | Giá trị |
|---|---|
| Tên solution | `ForestResourceManagement.sln` |
| Loại ứng dụng | **Windows Forms Desktop App** (`WinExe`) |
| Target Framework | `net8.0-windows` |
| Ngôn ngữ chính | C# (Nullable enabled, ImplicitUsings enabled) |
| ORM / Data Access | Entity Framework Core **9.0.0** + SQL Server provider |
| Kiến trúc thư mục | `Controllers/`, `Models/`, `MixForm/`, Forms gốc + `Program.cs` |
| Có Git | Không (không có `.git/`, chỉ có `.gitignore` / `.gitattributes`) |
| README | Rỗng (0 dòng) |

---

## 2. Tổng dòng code toàn dự án

| Nhóm file | Số file | Tổng số dòng |
|---|---:|---:|
| Mã nguồn C# (`.cs`) | 18 | **1.741** |
| Tài nguyên Form (`.resx`) | 4 | 479 |
| Cấu hình project (`.csproj`, `.sln`) | 2 | 45 |
| Git metadata (`.gitignore`, `.gitattributes`) | 2 | 425 |
| Tài liệu (`README.md`) | 1 | 0 |
| **Tổng cộng** | **27** | **2.690** |

> Chỉ xét các file văn bản; các file nhị phân và `DataSources/*.datasource` (2 file XML nhỏ) không đưa vào đếm dòng.

---

## 3. Thống kê chi tiết mã C# theo tầng

### 3.1. Phân bố theo thư mục / tầng

| Tầng / Thư mục | Số file | Dòng code | Tỷ lệ |
|---|---:|---:|---:|
| UI gốc (Forms + Designer + `Program.cs`) | 5 | 1.170 | **67,2%** |
| `Controllers/` | 2 | 181 | 10,4% |
| `Models/` (EF Core) | 9 | 292 | 16,8% |
| `MixForm/` (dialog phụ) | 2 | 98 | 5,6% |
| **Tổng** | **18** | **1.741** | 100% |

### 3.2. Mã do người viết vs mã auto-generated

| Loại | Dòng | Tỷ lệ |
|---|---:|---:|
| Designer (auto-generated, `*.Designer.cs`) | 778 | **44,7%** |
| Mã do lập trình viên viết | 963 | 55,3% |

> Gần một nửa mã C# là do Windows Forms Designer sinh ra — đây là đặc trưng bình thường của ứng dụng WinForms, **không phản ánh khối lượng công sức thực sự**.

---

## 4. Bảng chi tiết từng file `.cs`

| # | File | Dòng | Loại | Ghi chú |
|--:|---|--:|---|---|
| 1 | [MainUI.Designer.cs](ForestResourceManagement/MainUI.Designer.cs) | **653** | Auto-gen | UI chính — nhiều control nhất |
| 2 | [MainUI.cs](ForestResourceManagement/MainUI.cs) | **352** | Logic | Toàn bộ hành vi Huyện/Xã/Log/Instruction |
| 3 | [Controllers/ForestControllerUserAccounts.cs](ForestResourceManagement/Controllers/ForestControllerUserAccounts.cs) | 169 | Logic | Quản lý user, role group, logging, báo cáo |
| 4 | [Models/FrdbContext.cs](ForestResourceManagement/Models/FrdbContext.cs) | 160 | Data | `DbContext` + fluent mapping (8 entity) |
| 5 | [Login.Designer.cs](ForestResourceManagement/Login.Designer.cs) | 125 | Auto-gen | Designer cho form Login |
| 6 | [MixForm/HuyenForm.cs](ForestResourceManagement/MixForm/HuyenForm.cs) | 51 | Logic | Dialog thêm/sửa Huyện |
| 7 | [MixForm/XaForm.cs](ForestResourceManagement/MixForm/XaForm.cs) | 47 | Logic | Dialog thêm/sửa Xã |
| 8 | [Models/UserAccount.cs](ForestResourceManagement/Models/UserAccount.cs) | 27 | Data | Entity người dùng |
| 9 | [Login.cs](ForestResourceManagement/Login.cs) | 24 | Logic | Xử lý sự kiện đăng nhập |
| 10 | [Models/RoleGroupAccess.cs](ForestResourceManagement/Models/RoleGroupAccess.cs) | 17 | Data | Bảng nối role ↔ access |
| 11 | [Models/XaTable.cs](ForestResourceManagement/Models/XaTable.cs) | 17 | Data | Entity Xã |
| 12 | [Program.cs](ForestResourceManagement/Program.cs) | 16 | Logic | Entry point |
| 13 | [Models/HuyenTable.cs](ForestResourceManagement/Models/HuyenTable.cs) | 15 | Data | Entity Huyện |
| 14 | [Models/LogTable.cs](ForestResourceManagement/Models/LogTable.cs) | 15 | Data | Entity Log |
| 15 | [Models/RoleGroupTable.cs](ForestResourceManagement/Models/RoleGroupTable.cs) | 15 | Data | Entity nhóm quyền |
| 16 | [Models/AccessTable.cs](ForestResourceManagement/Models/AccessTable.cs) | 13 | Data | Entity quyền truy cập |
| 17 | [Models/InstructionTable.cs](ForestResourceManagement/Models/InstructionTable.cs) | 13 | Data | Entity hướng dẫn |
| 18 | [Controllers/LogsController.cs](ForestResourceManagement/Controllers/LogsController.cs) | 12 | Trống | **Class rỗng — chưa triển khai** |

---

## 5. Các đánh giá định tính (phát hiện khi quét)

### 5.1. Vấn đề bảo mật nghiêm trọng
- **Connection string hard-code** trong [FrdbContext.cs:36](ForestResourceManagement/Models/FrdbContext.cs#L36) — chứa địa chỉ server, username `sa`, mật khẩu dạng rõ. Trình biên dịch đã cảnh báo `#warning` ngay tại [FrdbContext.cs:35](ForestResourceManagement/Models/FrdbContext.cs#L35). **Cần chuyển ra `appsettings.json`/User Secrets/biến môi trường.**
- **Lưu mật khẩu dạng plaintext**: trong [ForestControllerUserAccounts.cs:79](ForestResourceManagement/Controllers/ForestControllerUserAccounts.cs#L79) so sánh `Password` trực tiếp. Không hash/salt.
- **Login không kiểm tra credentials**: [Login.cs:17](ForestResourceManagement/Login.cs#L17) luôn đăng nhập với `"admin"` cứng bất kể người dùng nhập gì.

### 5.2. Lỗi biên dịch / logic tiềm ẩn
- [MainUI.cs:334](ForestResourceManagement/MainUI.cs#L334): `MessageBox.Show(...) == DialogResult.Yes)` thiếu `if (` ở đầu — **code này dường như không biên dịch được** hoặc đã bị cắt xén.
- [Controllers/LogsController.cs](ForestResourceManagement/Controllers/LogsController.cs): class rỗng, không dùng đến.
- `LogAction` tạo `LogIndex = Count()+1` ([ForestControllerUserAccounts.cs:24](ForestResourceManagement/Controllers/ForestControllerUserAccounts.cs#L24)) — có race condition nếu đa luồng.

### 5.3. Chất lượng mã
- Nhiều handler đặt tên tự sinh: `button1_Click`, `button2_Click`, `textBox1_TextChanged`… — khó đọc.
- `MainUI` trực tiếp khởi tạo `FrdbContext` ([MainUI.cs:23](ForestResourceManagement/MainUI.cs#L23)) — không có DI, khó test.
- Hàng chục lần `LoadXxxList` gọi lại toàn bộ dữ liệu (không phân trang).
- Gọi `LogAction(...)` rải rác trong UI — trộn lẫn UI với logging.

### 5.4. Điểm tốt
- Tách biệt khá rõ: `Models/` ↔ `Controllers/` ↔ Forms.
- Dùng EF Core 9 mới nhất, có mapping fluent đầy đủ.
- Có cơ chế audit log (`LogTable`) xuyên suốt các thao tác CRUD.
- Dialog Huyện/Xã dùng chung pattern (constructor `null` = thêm, truyền entity = sửa).

---

## 6. Mức độ hoàn thiện (ước lượng)

| Module | Mức độ hoàn thiện | Ghi chú |
|---|---|---|
| Quản lý Huyện | ~90% | CRUD đầy đủ, có search |
| Quản lý Xã | ~85% | CRUD đầy đủ, thiếu search |
| Quản lý Hướng dẫn (Instruction) | ~70% | Có thêm/xoá, lỗi cú pháp ở hàm xoá |
| Nhật ký hệ thống (Log) | ~80% | Hiển thị + lọc, ghi log tự động |
| **Đăng nhập / Xác thực** | **~10%** | Bypass hoàn toàn — chưa dùng DB |
| **Phân quyền (Role / Access)** | **~30%** | Có model + controller, **chưa có UI** |
| Báo cáo (Report*) | ~40% | Có hàm backend, chưa có UI gọi |

---

## 7. Tóm tắt

- Dự án **quy mô nhỏ**: ~1.700 dòng C#, trong đó ~960 dòng là logic thực sự.
- **Hơn 2/3 mã C# tập trung ở UI chính** (`MainUI`) — dấu hiệu cần refactor tách logic.
- **Hai vấn đề phải xử lý ngay**: connection string lộ mật khẩu DB + login bypass.
- **Một lỗi cú pháp** tại [MainUI.cs:334](ForestResourceManagement/MainUI.cs#L334) có thể chặn build.
- Dự án ở trạng thái **prototype/học tập**, chưa sẵn sàng production.

---

*File này được tạo tự động — chạy lại để cập nhật số liệu sau khi sửa code.*
