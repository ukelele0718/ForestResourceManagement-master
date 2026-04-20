# ADR-0001 — Dùng Windows Forms làm tầng UI

- **Ngày**: 2026-04-21
- **Trạng thái**: Accepted

## Context

Ứng dụng phục vụ một đơn vị kiểm lâm/lâm nghiệp cấp huyện chạy trên máy Windows nội bộ, người dùng đã quen với giao diện desktop. Yêu cầu:
- Triển khai đơn giản (file `.exe` hoặc installer nhỏ).
- Không cần mobile hoặc browser.
- Tái sử dụng kỹ năng .NET/C# sẵn có.

## Decision

Dùng **Windows Forms** trên .NET 8 với `UseWindowsForms=true`. Designer sinh UI, logic dùng DI.

## Consequences

### Tích cực
- Dễ học, tài liệu nhiều.
- Build ra EXE chạy ngay, không cần hosting.
- Tích hợp tốt với `DataGridView`, `BindingSource`.

### Tiêu cực / Trade-off
- Khó test UI tự động (phải dùng FlaUI).
- Không chạy được trên Linux/macOS.
- Designer file (`*.Designer.cs`) dễ hỏng khi edit tay.
- UI cổ điển, khó theme hiện đại.

## Alternatives considered

- **WPF**: đẹp hơn, nhưng học phí cao hơn, team chưa quen.
- **MAUI**: đa nền tảng nhưng còn non, không cần mobile.
- **Avalonia**: đa nền tảng, đẹp, nhưng ecosystem nhỏ.
- **Blazor Hybrid**: phức tạp cho prototype.
