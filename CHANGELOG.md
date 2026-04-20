# Changelog

Tất cả thay đổi đáng kể của dự án được ghi lại tại đây.
Tuân theo [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) và [Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

### Added
- DI container `AppHost` dựa trên `Microsoft.Extensions.Hosting`.
- Serilog + file sink (daily rotating) — log ở `logs/frm-*.log`.
- `appsettings.json` + `appsettings.Development.json` + hỗ trợ User Secrets.
- Service layer: `IUserService`, `IHuyenService`, `IXaService`, `IInstructionService`, `ILogQueryService`, `IAuditLogger`.
- `BcryptPasswordHasher` (BCrypt.Net-Next, work factor 12).
- Test project `ForestResourceManagement.UnitTests` (xUnit + FluentAssertions + NSubstitute + EF InMemory) — **18 test pass**.
- `.editorconfig`, `Directory.Build.props`, LICENSE (MIT), CHANGELOG, CONTRIBUTING, SECURITY.
- `.github/workflows/ci.yml` (build + test + coverage) & `release.yml` (publish win-x64 single-file khi tag `v*`).
- `.github/dependabot.yml` cho NuGet + GitHub Actions.
- PR + Issue templates.
- ADR khung cơ bản trong `docs/adr/`.

### Changed
- **BREAKING**: `Login` nay xác thực thật qua `IUserService.Login` (BCrypt verify) thay vì hard-code `"admin"`.
- **BREAKING**: `MainUI` nhận service qua DI, không còn `new FrdbContext()` trực tiếp.
- Search huyện/xã/log chuyển sang query server-side (`EF.Functions.Like`), tránh kéo toàn bộ bảng về client.
- Validate input: tên Huyện/Xã/Instruction không được rỗng; password ≥ 8 ký tự.

### Fixed
- Lỗi cú pháp `MessageBox.Show(...) == DialogResult.Yes)` thiếu `if (` ở [MainUI.cs](ForestResourceManagement/MainUI.cs) (bug B1).
- `LogAction` race condition một phần: `LogIndex` nay dùng `Max()+1` (vẫn cần migration để chuyển sang IDENTITY — xem plan/03-database.md).

### Removed
- Connection string + mật khẩu `sa` hard-code trong `FrdbContext.OnConfiguring` (bug B2).
- Login bypass (bug B4).
- File `Controllers/LogsController.cs` trống (bug B9).
- File mồ côi `ForestResourceManagement/.resx` (bug B10).
- `Controllers/ForestControllerUserAccounts.cs` — thay bằng `Services/UserService.cs` (bug B11 + architecture).

### Security
- Mật khẩu người dùng hash bằng **BCrypt** thay vì plaintext (bug B5).
- Connection string đọc từ `appsettings.json` + User Secrets, không còn trong source (bug B2, B3).
- `appsettings.Development.json` được nghi trong `.gitignore` (sẽ bổ sung nếu cần — hiện file chỉ chứa local default).

## [0.1.0] — 2026-04-21

### Added
- Bản chụp ban đầu của prototype: WinForms + EF Core 9, 8 entity, MainUI 8 tab.
- README + PROJECT_STATISTICS chi tiết.
