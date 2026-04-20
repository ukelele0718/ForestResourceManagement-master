# Security Policy

## Phiên bản được hỗ trợ

| Phiên bản | Trạng thái |
|---|---|
| `main` (dev) | ✅ hỗ trợ |
| Tag cuối cùng | ✅ hỗ trợ |
| Các phiên bản cũ hơn | ❌ không vá |

## Báo cáo lỗ hổng

**Không mở GitHub Issue công khai cho lỗ hổng bảo mật.**

Thay vào đó, vui lòng:
- Gửi email đến người bảo trì (xem profile trên GitHub), hoặc
- Dùng [GitHub private vulnerability reporting](https://docs.github.com/en/code-security/security-advisories/guidance-on-reporting-and-writing/privately-reporting-a-security-vulnerability)
  tại tab **Security** của repo.

Khi báo cáo, nên gồm:
- Mô tả lỗ hổng
- Phiên bản bị ảnh hưởng
- Các bước tái hiện
- Ảnh hưởng tiềm tàng
- Gợi ý khắc phục (nếu có)

Chúng tôi cam kết **phản hồi trong 7 ngày làm việc**. Sau khi vá, sẽ ghi nhận người báo (nếu bạn đồng ý).

## Phạm vi

Được tính là lỗ hổng:
- Rò rỉ credential / thông tin cá nhân.
- SQL injection, authentication bypass, privilege escalation.
- Lưu trữ mật khẩu không an toàn.
- Log dữ liệu nhạy cảm.

Không được tính (ít nhất cho phiên bản desktop nội bộ):
- DoS qua input lớn (local desktop, user control máy mình).
- Social engineering.
