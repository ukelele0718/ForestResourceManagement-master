# ForestResourceManagement

> Ứng dụng **quản lý tài nguyên rừng** chạy trên desktop Windows, dùng để quản trị dữ liệu hành chính (huyện/xã), tài khoản người dùng, nhóm quyền, hệ thống hướng dẫn nghiệp vụ và nhật ký hoạt động.
>
> Dự án được xây dựng bằng **.NET 8 Windows Forms** + **Entity Framework Core 9** + **SQL Server**.

---

## Mục lục

1. [Tổng quan](#1-tổng-quan)
2. [Tính năng](#2-tính-năng)
3. [Công nghệ sử dụng](#3-công-nghệ-sử-dụng)
4. [Yêu cầu hệ thống](#4-yêu-cầu-hệ-thống)
5. [Cấu trúc thư mục](#5-cấu-trúc-thư-mục)
6. [Kiến trúc ứng dụng](#6-kiến-trúc-ứng-dụng)
7. [Mô hình dữ liệu](#7-mô-hình-dữ-liệu)
8. [Giao diện người dùng](#8-giao-diện-người-dùng)
9. [Danh sách nghiệp vụ (Controller API)](#9-danh-sách-nghiệp-vụ-controller-api)
10. [Cách build & chạy](#10-cách-build--chạy)
11. [Cấu hình kết nối CSDL](#11-cấu-hình-kết-nối-csdl)
12. [Thống kê mã nguồn](#12-thống-kê-mã-nguồn)
13. [Các vấn đề đã biết](#13-các-vấn-đề-đã-biết)
14. [Lộ trình phát triển](#14-lộ-trình-phát-triển)
15. [Đóng góp](#15-đóng-góp)
16. [Giấy phép](#16-giấy-phép)

---

## 1. Tổng quan

| Hạng mục | Chi tiết |
|---|---|
| Tên dự án | ForestResourceManagement |
| Mã giải pháp | [ForestResourceManagement.sln](ForestResourceManagement.sln) |
| Loại ứng dụng | Windows Forms Desktop (`WinExe`) |
| Target Framework | `net8.0-windows` |
| Ngôn ngữ | C# 12 (Nullable enabled, ImplicitUsings enabled) |
| Kiểu kiến trúc | 3 lớp: **UI Forms ↔ Controllers ↔ EF Core DbContext ↔ SQL Server** |
| Entry point | [Program.cs](ForestResourceManagement/Program.cs) → [Login.cs](ForestResourceManagement/Login.cs) → [MainUI.cs](ForestResourceManagement/MainUI.cs) |

Dự án mô phỏng hệ thống quản lý nội bộ của một đơn vị kiểm lâm/lâm nghiệp, nơi người dùng đã xác thực có thể tra cứu và cập nhật dữ liệu danh mục (Huyện, Xã), soạn thảo tài liệu hướng dẫn, xem nhật ký và (dự kiến) phân quyền người dùng.

---

## 2. Tính năng

### Đã triển khai
- **Đăng nhập** (form `Login`) — hiện đang bypass xác thực, xem [mục 13](#13-các-vấn-đề-đã-biết).
- **Quản lý Huyện**
  - Hiển thị danh sách (`DataGridView` + `ComboBox`).
  - Tìm kiếm theo tên huyện (không phân biệt hoa/thường).
  - Thêm / Sửa / Xoá (xoá huyện sẽ xoá mọi xã thuộc huyện đó).
- **Quản lý Xã**
  - Hiển thị theo huyện được chọn.
  - Thêm / Sửa / Xoá.
  - Tìm kiếm theo tên xã.
- **Quản lý Hướng dẫn nghiệp vụ** (`InstructionTable`)
  - Hiển thị danh sách trong `ComboBox`, xem nội dung trong `RichTextBox`.
  - Thêm hướng dẫn mới (tiêu đề + nội dung).
  - Xoá hướng dẫn (có xác nhận).
- **Nhật ký hệ thống** (`LogTable`)
  - Tự động ghi log mọi thao tác quan trọng qua `ForestControllerUserAccounts.LogAction`.
  - Hiển thị dạng `DataGridView`, tìm kiếm theo nội dung sự kiện, xem chi tiết khi chọn dòng.
- **Audit/Báo cáo** (sẵn ở backend, chưa có UI)
  - `ReportUserStatistics`, `ReportAccessHistory`, `ReportSystemActivity`, `ReportSummary`.

### Đang để dở / chưa hoàn thiện
- Các tab `tabPage2`, `tabPage3`, `tabPage4`, `tabPage5` — nhãn mặc định, **chưa có nội dung**.
- Tab `UserManager` (`tabPage7`) — chỉ có một `DataGridView2` chưa kết nối dữ liệu.
- Module phân quyền (`RoleGroupTable`, `AccessTable`, `RoleGroupAccess`) — có model + method controller, **chưa có giao diện**.
- `LogsController` — class trống, chưa triển khai.

---

## 3. Công nghệ sử dụng

| Thành phần | Phiên bản | Vai trò |
|---|---|---|
| .NET SDK | 8.0+ (Windows) | Runtime & build |
| Windows Forms | (bundled) | Lớp trình bày |
| Entity Framework Core | 9.0.0 | ORM |
| EF Core SqlServer | 9.0.0 | Provider SQL Server |
| EF Core Design / Tools | 9.0.0 | Scaffold / migration CLI |
| SQL Server | 2019+ (server ngoài) | Kho dữ liệu |

Thông tin chi tiết trong [ForestResourceManagement.csproj](ForestResourceManagement/ForestResourceManagement.csproj).

---

## 4. Yêu cầu hệ thống

- **OS**: Windows 10/11 (không chạy được trên Linux/macOS vì dùng Windows Forms).
- **.NET SDK** 8.0 trở lên. Kiểm tra:
  ```bash
  dotnet --version
  ```
- **SQL Server** (Express, Developer, hoặc bản đầy đủ) có thể truy cập được từ máy chạy client. Chi tiết kết nối ở [mục 11](#11-cấu-hình-kết-nối-csdl).
- **IDE khuyến nghị**: Visual Studio 2022 17.12+ (file solution được tạo bởi VS 17.12.35527.113).

---

## 5. Cấu trúc thư mục

```
ForestResourceManagement-master/
├── .gitattributes                          # chuẩn git cho repo .NET
├── .gitignore                              # 362 dòng — ignore build output
├── README.md                               # file này
├── ForestResourceManagement.sln            # solution (1 project)
└── ForestResourceManagement/
    ├── ForestResourceManagement.csproj     # tham chiếu EF Core, target net8.0-windows
    ├── Program.cs                          # entry point, mở form Login
    ├── Login.cs / Login.Designer.cs        # form đăng nhập
    ├── Login.resx                          # tài nguyên form Login
    ├── MainUI.cs / MainUI.Designer.cs      # form chính (8 tab)
    ├── MainUI.resx                         # tài nguyên form MainUI
    ├── .resx                               # file tài nguyên mồ côi (kỳ lạ)
    ├── Controllers/
    │   ├── ForestControllerUserAccounts.cs # controller CRUD user + log
    │   └── LogsController.cs               # class rỗng — chưa triển khai
    ├── Models/                             # EF Core entities & DbContext
    │   ├── FrdbContext.cs                  # DbContext + mapping fluent
    │   ├── AccessTable.cs                  # quyền (id int)
    │   ├── RoleGroupTable.cs               # nhóm quyền (id guid)
    │   ├── RoleGroupAccess.cs              # bảng nối role ↔ access
    │   ├── UserAccount.cs                  # tài khoản người dùng
    │   ├── LogTable.cs                     # nhật ký
    │   ├── InstructionTable.cs             # hướng dẫn nghiệp vụ
    │   ├── HuyenTable.cs                   # huyện (1 – n xã)
    │   └── XaTable.cs                      # xã
    ├── MixForm/                            # dialog phụ trợ
    │   ├── HuyenForm.cs                    # thêm/sửa Huyện
    │   ├── HuyenForm.resx
    │   └── XaForm.cs                       # thêm/sửa Xã
    └── Properties/
        └── DataSources/                    # descriptor dùng cho Designer
            ├── ForestResourceManagement.Models.FrdbContext.datasource
            └── LogTable.datasource
```

---

## 6. Kiến trúc ứng dụng

```
┌─────────────────────────────────────────────────────────────┐
│                       UI  (Windows Forms)                   │
│  Login ─────► MainUI ─────► HuyenForm / XaForm              │
│                │                                            │
│                ▼                                            │
│   BindingSource ↔ DataGridView / ComboBox / RichTextBox     │
└────────────────┬────────────────────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────────────────────┐
│           Controllers (POCO helpers, không MVC web)         │
│  ForestControllerUserAccounts  — CRUD user/role + LogAction │
│  LogsController                — (chưa triển khai)          │
└────────────────┬────────────────────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────────────────────┐
│              Data Access (EF Core 9)                        │
│  FrdbContext : DbContext                                    │
│   ├── 8 DbSet: Access, RoleGroup, RoleGroupAccess,          │
│   │            UserAccount, Log, Instruction, Huyen, Xa     │
│   └── OnModelCreating → fluent mapping                      │
└────────────────┬────────────────────────────────────────────┘
                 │  (SQL Server provider)
                 ▼
┌─────────────────────────────────────────────────────────────┐
│               SQL Server  (DB tên: FRDB)                    │
└─────────────────────────────────────────────────────────────┘
```

**Ghi chú**
- `MainUI` hiện khởi tạo `FrdbContext` trực tiếp ([MainUI.cs:23](ForestResourceManagement/MainUI.cs#L23)) — không có DI container.
- Mọi thao tác dữ liệu quan trọng được "wrap" qua `LogAction` để ghi vào `LogTable`.

---

## 7. Mô hình dữ liệu

8 entity tương ứng 8 bảng trong CSDL `FRDB`.

### 7.1. Sơ đồ quan hệ

```
AccessTable (1) ──< RoleGroupAccess >── (N) RoleGroupTable
                                                │
                                                │ 1
                                                ▼
                                          UserAccount (N)

HuyenTable (1) ────────────────────────── (N) XaTable

InstructionTable   (độc lập)
LogTable           (độc lập)
```

### 7.2. Mô tả các bảng

| Bảng | Kiểu khoá chính | Các cột chính | Quan hệ |
|---|---|---|---|
| [AccessTable](ForestResourceManagement/Models/AccessTable.cs) | `int AcessId` | `AccessName(64)`, `AccessInfo(text)` | 1 – N với `RoleGroupAccess` |
| [RoleGroupTable](ForestResourceManagement/Models/RoleGroupTable.cs) | `Guid RoleGroupId` | `RoleGroupName(128)`, `AccessId` | 1 – N với `UserAccount` |
| [RoleGroupAccess](ForestResourceManagement/Models/RoleGroupAccess.cs) | *không có PK* (`HasNoKey`) | `RoleGroupAccessId`, `RoleGroupId`, `AccessId` | Nối N – N giữa `RoleGroup` & `Access` |
| [UserAccount](ForestResourceManagement/Models/UserAccount.cs) | `Guid Uid` | `Username(128)`, `Password(256)`, `Email(64)`, `Phone(16)`, `Info(text)`, `IsActive`, `IsForgotPassword`, `RoleGroupId?` | N – 1 với `RoleGroupTable` |
| [LogTable](ForestResourceManagement/Models/LogTable.cs) | `Guid LogId` | `LogIndex`, `LogType(256)`, `LogEvent(text)` | — |
| [InstructionTable](ForestResourceManagement/Models/InstructionTable.cs) | `int InstructionId` | `InstructionName(256)`, `InstructionContent(text)` | — |
| [HuyenTable](ForestResourceManagement/Models/HuyenTable.cs) | `int HuyenId` | `TenHuyen(256)`, `Info(text)` | 1 – N với `XaTable` |
| [XaTable](ForestResourceManagement/Models/XaTable.cs) | `int XaId` | `TenXa(256)`, `Info(text)`, `HuyenId` | N – 1 với `HuyenTable` |

### 7.3. Mapping nổi bật (EF Core Fluent)

Trích từ [FrdbContext.cs](ForestResourceManagement/Models/FrdbContext.cs):

- `AccessTable.AcessId` và `LogTable.LogId` dùng `ValueGeneratedNever()` → **ứng dụng phải tự sinh ID** khi insert (đúng theo cách `LogAction` dùng `Guid.NewGuid()`).
- `RoleGroupAccess` được khai báo `HasNoKey()` — đây là một *keyless entity*, chỉ để query view/join, không thể `Update`/`Delete` qua EF theo PK.
- Xoá huyện trong UI có xoá cascade thủ công qua code (không dùng FK cascade), xem [MainUI.cs:153-159](ForestResourceManagement/MainUI.cs#L153-L159).

---

## 8. Giao diện người dùng

### 8.1. Form `Login`

File: [Login.cs](ForestResourceManagement/Login.cs) / [Login.Designer.cs](ForestResourceManagement/Login.Designer.cs)

Thành phần:
- `tbusername` – nhập tên đăng nhập
- `tbpassword` – nhập mật khẩu (mask `●`)
- `button1` – Login
- `button2` – Exit

### 8.2. Form `MainUI` — 8 tab

File: [MainUI.cs](ForestResourceManagement/MainUI.cs) / [MainUI.Designer.cs](ForestResourceManagement/MainUI.Designer.cs)

| # | Nhãn tab | Trạng thái | Chức năng |
|---|---|---|---|
| 1 | **Administrative Unit** | ✅ hoạt động | Quản lý Huyện & Xã, tìm kiếm |
| 2 | `tabPage2` | ⛔ trống | (chưa đặt tên, chưa có control) |
| 3 | `tabPage3` | ⛔ trống | — |
| 4 | `tabPage4` | ⛔ trống | — |
| 5 | `tabPage5` | ⛔ trống | — |
| 6 | **Instruction** | ✅ hoạt động | CRUD hướng dẫn nghiệp vụ |
| 7 | **UserManager** | ⚠️ khung trống | Chỉ có `dataGridView2`, chưa bind dữ liệu |
| 8 | **SystemLog** | ✅ hoạt động | Xem / lọc / xem chi tiết log |

### 8.3. Dialog phụ

- [HuyenForm](ForestResourceManagement/MixForm/HuyenForm.cs) — nhập/ sửa tên Huyện; chặn rỗng.
- [XaForm](ForestResourceManagement/MixForm/XaForm.cs) — nhập/ sửa tên Xã; chặn rỗng.

Cả hai đều dùng **pattern constructor nạp chồng**: không truyền entity → chế độ Thêm; truyền entity → chế độ Sửa.

---

## 9. Danh sách nghiệp vụ (Controller API)

File: [ForestControllerUserAccounts.cs](ForestResourceManagement/Controllers/ForestControllerUserAccounts.cs)

| Nhóm | Method | Ý nghĩa |
|---|---|---|
| Logging | `LogAction(username, action)` | Ghi 1 dòng vào `LogTable`, tự sinh `LogId` (Guid) và `LogIndex = Count+1` |
| Access | `GetAccessList(username)` | Lấy danh sách quyền |
| Role | `GetRoleGroups`, `GetRoleGroupDetails`, `AddRoleGroup`, `UpdateRoleGroup`, `DeleteRoleGroup` | CRUD nhóm quyền |
| User | `Login(username, password)` | So khớp chuỗi phẳng — **không hash** |
| User | `GetUserDetails`, `UpdateUserDetails` | Chi tiết & cập nhật tài khoản |
| User | `ReportForgotPassword`, `BanUser` | Đánh dấu cờ trong `UserAccount` |
| User | `AssignRoleGroup(userId, roleGroupId, ...)` | Gán nhóm quyền cho user |
| Report | `GetAccessByRoleGroup` | Quyền hiện có của 1 nhóm |
| Report | `ReportUserStatistics` | Danh sách toàn bộ user |
| Report | `ReportAccessHistory` | Log chứa từ khóa `"Access"` |
| Report | `ReportSystemActivity` | Toàn bộ log |
| Report | `ReportSummary` | Object `{ TotalUsers, TotalRoleGroups, TotalAccessLogs }` |

> **Mọi method** đều gọi `LogAction(...)` sau khi thực hiện để đảm bảo audit trail.

---

## 10. Cách build & chạy

### 10.1. Clone / giải nén
```bash
cd D:/down
# Đã có sẵn thư mục ForestResourceManagement-master
```

### 10.2. Restore & build bằng CLI
```bash
dotnet restore ForestResourceManagement.sln
dotnet build   ForestResourceManagement.sln -c Debug
```

### 10.3. Chạy ứng dụng
```bash
dotnet run --project ForestResourceManagement/ForestResourceManagement.csproj
```
hoặc mở `ForestResourceManagement.sln` trong **Visual Studio 2022** và nhấn **F5**.

### 10.4. Chạy file đã build
Sau khi build thành công, file thực thi nằm ở:
```
ForestResourceManagement/bin/Debug/net8.0-windows/ForestResourceManagement.exe
```

---

## 11. Cấu hình kết nối CSDL

> ⚠️ **Cảnh báo**: connection string hiện được **hard-code** trong mã nguồn ([FrdbContext.cs:36](ForestResourceManagement/Models/FrdbContext.cs#L36)) — chứa cả mật khẩu tài khoản `sa`. Compiler cũng đã hiện `#warning` tại [FrdbContext.cs:35](ForestResourceManagement/Models/FrdbContext.cs#L35).

Chuỗi hiện tại:
```
Server=<host>,<port>;Database=FRDB;user id=sa;password=<mật khẩu>;trust server certificate=true
```

### 11.1. Cách thay đổi tạm thời (dev)
Sửa trực tiếp trong [FrdbContext.cs](ForestResourceManagement/Models/FrdbContext.cs#L36):
```csharp
optionsBuilder.UseSqlServer("Server=localhost;Database=FRDB;Trusted_Connection=True;TrustServerCertificate=True;");
```

### 11.2. Cách chuẩn (nên làm)
1. Thêm `Microsoft.Extensions.Configuration.Json` vào `.csproj`.
2. Tạo `appsettings.json`:
   ```json
   { "ConnectionStrings": { "Frdb": "Server=...;Database=FRDB;..." } }
   ```
3. Đọc từ `Program.cs` và truyền qua `DbContextOptions` vào `FrdbContext` (overload đã sẵn ở [FrdbContext.cs:13](ForestResourceManagement/Models/FrdbContext.cs#L13)).

### 11.3. Sinh CSDL
Repo hiện **không có file migration**. Có hai cách tạo DB:
- **Scaffold ngược** từ DB có sẵn (đúng cách dự án này đã được tạo) — khi đã có `FRDB`:
  ```bash
  dotnet ef dbcontext scaffold "Server=...;Database=FRDB;..." Microsoft.EntityFrameworkCore.SqlServer -o Models -f
  ```
- **Tạo migration xuôi** rồi apply (cần EF Core Tools):
  ```bash
  dotnet tool install --global dotnet-ef
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

---

## 12. Thống kê mã nguồn

> Được cập nhật đến **2026-04-21**. Xem báo cáo đầy đủ ở [PROJECT_STATISTICS.md](PROJECT_STATISTICS.md).

| Hạng mục | Số file | Dòng |
|---|---:|---:|
| Mã C# (`.cs`) | 18 | **1.741** |
| Tài nguyên form (`.resx`) | 4 | 479 |
| Cấu hình (`.csproj`, `.sln`) | 2 | 45 |
| Git meta (`.gitignore`, `.gitattributes`) | 2 | 425 |
| **Tổng** | **27** | **2.690** |

Phân bố C#:
- UI + Designer: **1.170 dòng** (67,2%)
- Models: **292 dòng** (16,8%)
- Controllers: **181 dòng** (10,4%)
- Dialog phụ (`MixForm`): **98 dòng** (5,6%)

Trong đó code auto-generated (`*.Designer.cs`) chiếm **778 / 1.741 ≈ 44,7%**.

---

## 13. Các vấn đề đã biết

### 🔴 An ninh (critical)
1. **Connection string lộ mật khẩu** trong mã nguồn — [FrdbContext.cs:36](ForestResourceManagement/Models/FrdbContext.cs#L36). Chuyển sang `appsettings.json` / User Secrets / biến môi trường.
2. **Mật khẩu lưu plaintext** — [ForestControllerUserAccounts.cs:79](ForestResourceManagement/Controllers/ForestControllerUserAccounts.cs#L79). Cần hash (BCrypt / PBKDF2) + salt.
3. **Login bypass** — [Login.cs:17](ForestResourceManagement/Login.cs#L17) luôn log vào với user `"admin"` bất kể input. Phải gọi `ForestControllerUserAccounts.Login()` và kiểm tra kết quả.

### 🟠 Lỗi biên dịch / runtime khả nghi
4. [MainUI.cs:334](ForestResourceManagement/MainUI.cs#L334) — `MessageBox.Show(...) == DialogResult.Yes)` thiếu `if (` ở đầu dòng. Có thể chặn build hoặc là copy-paste lỗi.
5. [Controllers/LogsController.cs](ForestResourceManagement/Controllers/LogsController.cs) — class `internal` trống, chưa triển khai.
6. `LogAction` tính `LogIndex = Count() + 1` — race condition khi có nhiều client ghi log song song.
7. `UseWindowsForms` + `Nullable enable` + method trả `null` vẫn chưa đồng bộ: nhiều chỗ dùng `string = null!` (bypass nullability check) trong Models.

### 🟡 Chất lượng mã
8. `MainUI` khởi tạo trực tiếp `FrdbContext` — không có DI, khó test.
9. Nhiều handler mang tên tự sinh (`button1_Click`, `button2_Click`, `textBox1_TextChanged`…).
10. Các hàm `LoadXxxList` load toàn bộ bảng — không phân trang, không bộ nhớ đệm.
11. Ghi log xuyên suốt UI — nên chuyển sang `ILogger`/AOP.
12. File `ForestResourceManagement/.resx` (tên file bắt đầu bằng dấu chấm, không gắn với form nào) — có thể là dư thừa.
13. `RoleGroupAccess` được cấu hình `HasNoKey` — cản trở cập nhật entity này qua EF bằng cách thông thường.

### 🟢 Điểm tốt
- Tách `Models` / `Controllers` / `Forms` rõ ràng.
- Dùng EF Core 9 cập nhật nhất, fluent mapping đầy đủ.
- Có audit log xuyên suốt CRUD.
- Dialog Huyện/Xã tái sử dụng constructor pattern cho Thêm/Sửa.

---

## 14. Lộ trình phát triển

Các hạng mục gợi ý tiếp theo, theo thứ tự ưu tiên:

- [ ] **P0** Sửa login: dùng `ForestControllerUserAccounts.Login()`, chặn khi user bị `IsActive = false`.
- [ ] **P0** Chuyển connection string sang file cấu hình, hash mật khẩu.
- [ ] **P0** Sửa lỗi cú pháp ở [MainUI.cs:334](ForestResourceManagement/MainUI.cs#L334).
- [ ] **P1** Hoàn thiện tab **UserManager**: CRUD user, gán `RoleGroup`, ban / mở ban.
- [ ] **P1** Xây UI cho **RoleGroup & Access** (matrix phân quyền).
- [ ] **P1** Gộp mọi `LogAction` vào một decorator / interceptor của EF.
- [ ] **P2** Thêm unit test (xUnit) cho `ForestControllerUserAccounts`.
- [ ] **P2** Dùng DI (`Microsoft.Extensions.DependencyInjection`) để cung cấp `FrdbContext` cho form.
- [ ] **P2** Đặt lại 4 tab trống (`tabPage2..5`) hoặc xóa nếu không dùng.
- [ ] **P3** Đóng gói cài đặt (MSIX / Inno Setup) cho end-user.
- [ ] **P3** Tạo migration EF Core chính thức thay vì scaffold ngược.

---

## 15. Đóng góp

1. Tạo nhánh nhiệm vụ từ `main`:
   ```bash
   git checkout -b feat/<ten-tinh-nang>
   ```
2. Tuân theo cấu trúc thư mục ở [mục 5](#5-cấu-trúc-thư-mục).
3. Thêm / sửa entity **phải** cập nhật `OnModelCreating` trong [FrdbContext.cs](ForestResourceManagement/Models/FrdbContext.cs).
4. Ghi log nghiệp vụ qua `ForestControllerUserAccounts.LogAction(username, action)` để thống nhất audit trail.
5. Tạo Pull Request mô tả rõ thay đổi & cách test tay.

### Quy ước commit (gợi ý)
```
feat: thêm tính năng mới
fix:  sửa lỗi
refactor: tái cấu trúc không đổi hành vi
docs: cập nhật tài liệu
chore: cấu hình / build / công cụ
```

---

## 16. Giấy phép

Chưa chọn giấy phép chính thức. Khi phát hành, cân nhắc **MIT** (nếu muốn open-source) hoặc license nội bộ của đơn vị sử dụng.

---

_Last updated: 2026-04-21_
