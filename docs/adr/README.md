# Architecture Decision Records

Các quyết định kiến trúc quan trọng của dự án. Tuân theo định dạng [MADR](https://adr.github.io/madr/) rút gọn.

| ID | Tiêu đề | Trạng thái |
|---|---|---|
| [0000](0000-template.md) | Template | n/a |
| [0001](0001-use-winforms.md) | Dùng Windows Forms làm UI | Accepted |
| [0002](0002-use-efcore-sqlserver.md) | Dùng EF Core 9 + SQL Server | Accepted |
| [0003](0003-bcrypt-for-passwords.md) | BCrypt cho hash mật khẩu | Accepted |
| [0004](0004-di-with-hosting.md) | DI container bằng Microsoft.Extensions.Hosting | Accepted |
| [0005](0005-serilog-for-logging.md) | Serilog cho logging & audit | Accepted |

## Cách thêm ADR mới

1. Copy `0000-template.md` → số tăng dần.
2. Điền `Context`, `Decision`, `Consequences`, `Alternatives considered`.
3. Mở PR cùng với code thay đổi.
4. Sau khi merge, không xoá/sửa nội dung ADR cũ — nếu đổi quyết định, tạo ADR mới và đánh dấu cái cũ là `Superseded by ADR-XXXX`.
