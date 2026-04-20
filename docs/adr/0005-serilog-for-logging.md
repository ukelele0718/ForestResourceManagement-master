# ADR-0005 — Serilog cho logging & audit

- **Ngày**: 2026-04-21
- **Trạng thái**: Accepted

## Context

Bản prototype có `LogAction()` gọi xen kẽ khắp UI → chèn DB insert vào mọi CRUD. Việc này trộn lẫn audit trail với error log, không tuân theo pattern logging chuẩn.

## Decision

Dùng **Serilog** cấu hình từ `appsettings.json`, với hai sink:
- **Console**: dev.
- **File** (daily rolling): `logs/frm-*.log`, giữ 14 ngày.

Tách biệt:
- **`ILogger<T>`** (standard .NET logging abstraction) dùng cho log kỹ thuật (exception, flow, warning).
- **`IAuditLogger`** (interface riêng của app) dùng cho audit trail — ghi vào `LogTable` + mirror ra Serilog. Implementation `DbAuditLogger`.

## Consequences

### Tích cực
- Dev & prod đều có log xem được.
- Log được enrich structured, dễ query sau này.
- Audit trail vẫn nằm trong DB (giữ tương thích với UI "System Log" hiện có).
- Dễ thêm sink mới (Seq, Elasticsearch) mà không phải đổi code.

### Tiêu cực / Trade-off
- Thêm 4 package Serilog.
- `IAuditLogger` + `ILogger<T>` là hai API — developer phải chọn đúng.
- `LogIndex = Max+1` vẫn race-prone đến khi migration chuyển sang IDENTITY.

## Alternatives considered

- **NLog**: cũng tốt, nhưng Serilog structured logging mạnh hơn.
- **`ILogger<T>` thuần**: không có file sink mặc định cho WinForms desktop.
- **Ghi vào DB duy nhất** (giống bản prototype): khó debug lỗi, không log được giai đoạn trước khi DB sẵn sàng.
