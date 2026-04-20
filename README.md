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
| Kiểu kiến trúc | **Layered**: UI Forms ↔ Services (DI) ↔ EF Core DbContext ↔ SQL Server |
| DI container | `Microsoft.Extensions.Hosting` (xem [AppHost.cs](ForestResourceManagement/Infrastructure/AppHost.cs)) |
| Logging | Serilog (console + file daily rotating) |
| Entry point | [Program.cs](ForestResourceManagement/Program.cs) → [Login.cs](ForestResourceManagement/Login.cs) → [MainUI.cs](ForestResourceManagement/MainUI.cs) |
| Test | `dotnet test` — **18/18 pass** ([tests/](tests/)) |
| CI | GitHub Actions ([.github/workflows/ci.yml](.github/workflows/ci.yml)) |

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
├── .editorconfig                           # quy ước format C#
├── Directory.Build.props                   # thuộc tính chung cho mọi project
├── .gitattributes / .gitignore
├── README.md / CHANGELOG.md / CONTRIBUTING.md / LICENSE / SECURITY.md
├── PROJECT_STATISTICS.md
├── ForestResourceManagement.sln            # solution (2 project)
├── .github/
│   ├── workflows/
│   │   ├── ci.yml                          # build + test + coverage
│   │   └── release.yml                     # publish win-x64 single-file khi tag v*
│   ├── ISSUE_TEMPLATE/
│   │   ├── bug_report.md
│   │   └── feature_request.md
│   ├── pull_request_template.md
│   └── dependabot.yml
├── docs/
│   └── adr/                                # Architecture Decision Records
│       ├── 0000-template.md
│       ├── 0001-use-winforms.md
│       ├── 0002-use-efcore-sqlserver.md
│       ├── 0003-bcrypt-for-passwords.md
│       ├── 0004-di-with-hosting.md
│       └── 0005-serilog-for-logging.md
├── ForestResourceManagement/               # project chính
│   ├── ForestResourceManagement.csproj
│   ├── appsettings.json                    # connection string + logging + security opts
│   ├── appsettings.Development.json        # override cho dev (gitignored)
│   ├── Program.cs                          # AppHost.Build() + Application.Run(Login)
│   ├── Login.cs / Login.Designer.cs        # form đăng nhập (xác thực qua IUserService)
│   ├── MainUI.cs / MainUI.Designer.cs      # form chính — dùng DI
│   ├── Infrastructure/
│   │   ├── AppHost.cs                      # DI container bootstrap
│   │   ├── Logging/
│   │   │   ├── IAuditLogger.cs
│   │   │   └── DbAuditLogger.cs            # ghi vào LogTable + Serilog
│   │   └── PasswordHashing/
│   │       ├── IPasswordHasher.cs
│   │       └── BcryptPasswordHasher.cs
│   ├── Options/
│   │   └── SecurityOptions.cs              # bcrypt work factor, lockout settings
│   ├── Services/                           # tầng nghiệp vụ
│   │   ├── IUserService.cs + UserService.cs
│   │   ├── IHuyenService.cs + HuyenService.cs
│   │   ├── IXaService.cs + XaService.cs
│   │   ├── IInstructionService.cs + InstructionService.cs
│   │   └── ILogQueryService.cs + LogQueryService.cs
│   ├── Models/                             # EF Core entities & DbContext
│   │   ├── FrdbContext.cs                  # DbContext (connection string qua DI)
│   │   └── (8 entity: Access, RoleGroup, RoleGroupAccess, User, Log, Instruction, Huyen, Xa)
│   ├── MixForm/
│   │   ├── HuyenForm.cs / HuyenForm.resx
│   │   └── XaForm.cs
│   └── Properties/DataSources/
└── tests/
    └── ForestResourceManagement.UnitTests/
        ├── ForestResourceManagement.UnitTests.csproj
        ├── Helpers/TestDbFactory.cs
        ├── Infrastructure/BcryptPasswordHasherTests.cs   (5 tests)
        └── Services/
            ├── UserServiceTests.cs                       (10 tests)
            └── HuyenServiceTests.cs                      (3 tests)
```

---

## 6. Kiến trúc ứng dụng

```
┌─────────────────────────────────────────────────────────────┐
│                       UI (Windows Forms)                    │
│  Login ─────► MainUI ─────► HuyenForm / XaForm              │
│    │                                                        │
│    │  ⇒ DI ctor injection qua IServiceScope                 │
│    ▼                                                        │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│                 Services (nghiệp vụ, POCO)                  │
│  IUserService / IHuyenService / IXaService /                │
│  IInstructionService / ILogQueryService / IAuditLogger      │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│    Infrastructure (BCrypt hashing, Serilog, DbAuditLogger)  │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│              Data Access (EF Core 9)                        │
│  FrdbContext : DbContext  — options qua DI                  │
│  8 entity + fluent mapping                                  │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│               SQL Server (DB tên: FRDB)                     │
└─────────────────────────────────────────────────────────────┘
```

**Ghi chú**
- `Program.cs` khởi tạo [AppHost](ForestResourceManagement/Infrastructure/AppHost.cs), resolve [Login](ForestResourceManagement/Login.cs) từ một scope.
- Khi login thành công, scope mới được tạo cho [MainUI](ForestResourceManagement/MainUI.cs); `DbContext` có vòng đời đúng theo scope đó.
- Audit trail đi qua `IAuditLogger` → ghi vào `LogTable` **và** Serilog.
- Kết nối DB đọc từ `appsettings.json` hoặc User Secrets, **không còn hard-code**.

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

## 9. Service API

Service layer ở [Services/](ForestResourceManagement/Services). Mọi form chỉ phụ thuộc vào interface.

### `IUserService` — [UserService.cs](ForestResourceManagement/Services/UserService.cs)
| Method | Ý nghĩa |
|---|---|
| `Login(username, password)` | Xác thực bằng BCrypt, kiểm tra `IsActive`, log kết quả |
| `GetByUsername`, `List` | Đọc dữ liệu user |
| `Create(user, plainPassword)` | Tạo user mới, hash password, sinh Guid |
| `Update(user)` | Cập nhật thông tin user |
| `SetActive(uid, active)` | Ban / unban |
| `ChangePassword(uid, newPlainPassword)` | Đổi mật khẩu (validate ≥ 8 ký tự) |
| `AssignRoleGroup(uid, roleGroupId?)` | Gán nhóm quyền |

### `IHuyenService` — [HuyenService.cs](ForestResourceManagement/Services/HuyenService.cs)
`List`, `Search(term)`, `Create(name, info, actingUser)`, `Update`, `Delete` (cascade Xã).

### `IXaService` — [XaService.cs](ForestResourceManagement/Services/XaService.cs)
`ListByHuyen(huyenId)`, `Search(huyenId, term)`, `Create(huyenId, name, info, actingUser)`, `Update`, `Delete`.

### `IInstructionService` — [InstructionService.cs](ForestResourceManagement/Services/InstructionService.cs)
`List`, `Get(id)`, `Create`, `Delete`.

### `ILogQueryService` — [LogQueryService.cs](ForestResourceManagement/Services/LogQueryService.cs)
`Recent(take=500)`, `Search(term, take=500)` — server-side `EF.Functions.Like`.

### `IAuditLogger` — [DbAuditLogger.cs](ForestResourceManagement/Infrastructure/Logging/DbAuditLogger.cs)
Tất cả service gọi `_audit.Log(username, action, detail?)` → ghi `LogTable` + mirror sang Serilog.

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

### 10.4. Chạy test
```bash
dotnet test ForestResourceManagement.sln
```
Kết quả mong đợi: **18/18 pass**.

### 10.5. Chạy file đã build
Sau khi build thành công, file thực thi nằm ở:
```
ForestResourceManagement/bin/Debug/net8.0-windows/ForestResourceManagement.exe
```

### 10.6. Publish bản phát hành (self-contained single-file)
```bash
dotnet publish ForestResourceManagement/ForestResourceManagement.csproj \
  -c Release -r win-x64 --self-contained true \
  /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```
Kết quả ở `ForestResourceManagement/bin/Release/net8.0-windows/win-x64/publish/`.

---

## 11. Cấu hình kết nối CSDL

Connection string đọc từ **`appsettings.json`** (section `ConnectionStrings:Frdb`) qua DI. Không còn hard-code trong `FrdbContext`.

### 11.1. Thay đổi cho dev
Sửa [appsettings.Development.json](ForestResourceManagement/appsettings.Development.json) (file đã được `.gitignore`):
```json
{
  "ConnectionStrings": {
    "Frdb": "Server=localhost;Database=FRDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 11.2. Prod — dùng User Secrets hoặc biến môi trường
```bash
dotnet user-secrets set "ConnectionStrings:Frdb" "Server=...;..." \
  --project ForestResourceManagement/ForestResourceManagement.csproj
```
Hoặc biến môi trường:
```
ConnectionStrings__Frdb=Server=...;Database=FRDB;Encrypt=True;...
```
(Thứ tự ưu tiên: env > user-secrets > `appsettings.{Env}.json` > `appsettings.json`.)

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

### ✅ Đã fix (bản hiện tại)
- Connection string + mật khẩu DB đã chuyển ra `appsettings.json` + User Secrets.
- Mật khẩu user hash bằng **BCrypt** (work factor 12, cấu hình được).
- Login bypass đã được gỡ — xác thực thật qua `IUserService.Login`.
- Lỗi cú pháp tại `MainUI.cs:334` đã sửa.
- `LogsController.cs` trống & file `.resx` mồ côi đã xoá.
- `FrdbContext` được inject qua DI — không còn `new FrdbContext()` trong UI.
- Search huyện/xã/log server-side qua `EF.Functions.Like`.
- Input validation: tên/password không rỗng, password ≥ 8 ký tự.

### 🟠 Còn tồn đọng (xem `plan/` cho chi tiết)
- `LogIndex = Max+1` vẫn race-prone → cần migration chuyển sang IDENTITY.
- `RoleGroupAccess` đang `HasNoKey()` → không CRUD được qua EF theo PK.
- Tab `UserManager`, `tabPage2..5` chưa có nội dung thực sự (skeleton).
- Chưa có migration chính thức — DB đang được scaffold ngược.
- Control của form còn tên mặc định (`button1/2/3`, `textBox1-4`) — rủi ro khi đổi tên do Designer bind.
- Chưa có module "RoleGroup matrix UI" để phân quyền thật sự.
- Chưa có session timeout / account lockout sau N lần sai.

### 🟢 Điểm tốt
- Layered architecture (UI → Services → Infrastructure → EF) rõ ràng.
- DI đầy đủ, test được từng tầng.
- Audit log qua interface — dễ swap implementation.
- CI chạy build + test + coverage mỗi PR.
- LICENSE, CHANGELOG, CONTRIBUTING, SECURITY, ADR đầy đủ.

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

Phát hành theo **[MIT License](LICENSE)** — cho phép dùng, sửa đổi, phân phối, dùng thương mại, miễn là giữ attribution.

---

_Last updated: 2026-04-21 (sau refactor round 1: DI + BCrypt + tests + CI)._
