# ADR-0003 — BCrypt cho hash mật khẩu

- **Ngày**: 2026-04-21
- **Trạng thái**: Accepted

## Context

Bản prototype lưu mật khẩu **plaintext** — là rủi ro nghiêm trọng. Cần thuật toán hash chịu được brute force hiện đại và không cần self-implement.

## Decision

Dùng **BCrypt.Net-Next 4.0.x** qua interface `IPasswordHasher` với `BcryptPasswordHasher` làm implementation. Work factor mặc định = 12 (cấu hình qua `Security:BcryptWorkFactor` trong `appsettings.json`).

## Consequences

### Tích cực
- Salt tự động, không cần DB column riêng.
- Có thể tăng work factor tương lai để theo kịp phần cứng nhanh hơn.
- Verify ngược thông qua embedded salt + cost.
- Thuộc top 3 tiêu chuẩn công nghiệp cùng Argon2, scrypt.

### Tiêu cực / Trade-off
- Hash length cố định 60 char — `Password` cột cần `nvarchar(256)` (OK).
- Dùng thêm 1 package NuGet.
- Work factor cao (> 12) sẽ ảnh hưởng throughput login.

## Alternatives considered

- **Argon2** (winner PHC): hiện đại nhất, nhưng package `.NET` kém trưởng thành.
- **PBKDF2** (`Rfc2898DeriveBytes` trong BCL): không cần NuGet, nhưng GPU-optimizable, kém bcrypt về tính kháng brute force.
- **SHA-256 + salt** tự viết: không đủ chậm, dễ sai.
