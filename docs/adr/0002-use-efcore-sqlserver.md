# ADR-0002 — Dùng EF Core 9 + SQL Server

- **Ngày**: 2026-04-21
- **Trạng thái**: Accepted

## Context

Dữ liệu gồm danh mục hành chính (huyện/xã), người dùng, nhóm quyền, hướng dẫn, nhật ký. Tổng kích thước ước ~ vài nghìn đến vài chục nghìn bản ghi. Đơn vị sử dụng đã có hạ tầng SQL Server.

## Decision

Dùng **Entity Framework Core 9.0** làm ORM, **Microsoft SQL Server** làm kho dữ liệu. Mapping **Fluent** trong `OnModelCreating` thay vì Data Annotations để giữ model sạch.

## Consequences

### Tích cực
- LINQ type-safe, refactor dễ.
- Có migration tool (`dotnet ef`).
- Tích hợp sẵn với DI container.
- Hỗ trợ interceptor (audit, soft delete).

### Tiêu cực / Trade-off
- EF Core cần cẩn thận với N+1 và client-side evaluation.
- `ValueGeneratedNever()` trên một số PK yêu cầu code phải tự sinh ID.
- SQL Server bản Developer/Express free, bản Enterprise cho prod cần license (đơn vị có sẵn).

## Alternatives considered

- **Dapper**: nhanh hơn nhưng không có migration, mapping thủ công.
- **PostgreSQL**: free hoàn toàn, nhưng đơn vị đã chuẩn hoá SQL Server.
- **SQLite**: quá nhẹ cho use-case multi-user tương lai.
