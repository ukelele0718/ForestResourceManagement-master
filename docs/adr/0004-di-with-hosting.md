# ADR-0004 — DI container bằng Microsoft.Extensions.Hosting

- **Ngày**: 2026-04-21
- **Trạng thái**: Accepted

## Context

Bản prototype khởi tạo `FrdbContext` trực tiếp trong `MainUI`, không test được và giữ kết nối DB cả đời form. Cần tách dependency & quản lý lifetime.

## Decision

Dùng `Microsoft.Extensions.Hosting` — pattern chuẩn của .NET 8 — qua một lớp static `AppHost`:
- `AppHost.Build()` ở `Program.Main()` khởi tạo host + `IServiceProvider`.
- Form resolve dependency qua constructor injection.
- Mỗi vòng đời form (ví dụ `MainUI`) chạy trong **một scope** riêng, dispose khi form đóng.
- `IServiceScopeFactory` dùng để tạo scope khi cần (ví dụ sau khi login thành công).

## Consequences

### Tích cực
- Bắt chước pattern ASP.NET Core — nhiều dev đã quen.
- Cấu hình (`IConfiguration`), logging (`ILogger<T>`), options (`IOptions<T>`) sẵn có.
- Test thay implement dễ dàng.
- Scope đảm bảo `DbContext` không sống quá lâu.

### Tiêu cực / Trade-off
- Bootstrap thêm 1 class (`AppHost`).
- Form được resolve qua `IServiceProvider` thay vì `new`.
- Dialog đơn giản (`HuyenForm`, `XaForm`) vẫn dùng `new` — chưa đồng nhất 100%.

## Alternatives considered

- **Autofac / Lamar**: mạnh hơn nhưng là dependency thứ 3.
- **Poor-man DI** (`static` factory): đơn giản nhưng mất lợi thế `IConfiguration` + `ILogger` tích hợp.
