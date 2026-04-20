# Đóng góp cho ForestResourceManagement

Cảm ơn bạn đã quan tâm. Trước khi gửi PR, xin đọc các mục dưới đây.

## Quy trình

1. **Fork** repo, tạo nhánh mới:
   ```bash
   git checkout -b feat/<ten-ngan-gon>
   ```
2. **Code** — tuân theo [.editorconfig](.editorconfig).
3. **Format** trước khi commit:
   ```bash
   dotnet format ForestResourceManagement.sln
   ```
4. **Test**:
   ```bash
   dotnet build ForestResourceManagement.sln
   dotnet test  ForestResourceManagement.sln
   ```
5. **Commit** theo convention:
   - `feat:` thêm tính năng
   - `fix:` sửa lỗi
   - `refactor:` tái cấu trúc không đổi hành vi
   - `test:` thêm/sửa test
   - `docs:` thay đổi tài liệu
   - `chore:` cấu hình, build, công cụ
6. **Mở PR** vào `main`, điền đầy đủ template.

## Checklist trước khi merge

- [ ] Build pass, test pass trên CI.
- [ ] Không có string hard-code mật khẩu / API key / connection string.
- [ ] Không log thông tin nhạy cảm (password, token).
- [ ] Feature mới có test (unit hoặc integration).
- [ ] Cập nhật `CHANGELOG.md` (mục `[Unreleased]`).
- [ ] Cập nhật README nếu thêm dependency hoặc thay đổi cách build/chạy.

## Kiến trúc

Xem:
- [README](README.md) — tổng quan nhanh.
- `plan/` (local-only) — định hướng refactor chi tiết.
- `docs/adr/` — Architecture Decision Records.

## Giới hạn refactor

- Một PR nên **≤ 400 dòng diff** (không tính Designer/migration/test).
- Refactor lớn cắt thành nhiều PR nhỏ, mỗi PR đứng được một mình.
- Không sửa `*.Designer.cs` nếu chưa chắc — để đồng bộ với Designer trong Visual Studio.

## Code of conduct

Hãy cư xử tôn trọng và xây dựng. Không tấn công cá nhân, không spam, không nội dung không liên quan.

## Liên hệ

- Báo lỗi **không nhạy cảm**: mở GitHub Issue.
- Lỗ hổng bảo mật: xem [SECURITY.md](SECURITY.md).
