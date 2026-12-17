# Indie to Empire

Game tycoon điều hành studio làm game, pixel art isometric, cho iOS và Android.
Kế hoạch đầy đủ: bản gốc là Claude Doc "Kế hoạch tổng thể – Game Studio Tycoon" trên claude.ai; bản sao cho agent đọc nằm ở `docs/plan.md`.

## Trong repo này có gì

| Đường dẫn | Nội dung |
| --- | --- |
| `CLAUDE.md` | Hướng dẫn chung mọi agent đều đọc (tiếng Anh để tốn ít token) |
| `.claude/agents/` | 8 agent: producer, game-designer, sim-programmer, client-programmer, content-writer, economy-balancer, qa-reviewer, release |
| `.claude/settings.json` | Đặt Sonnet làm model mặc định để tiết kiệm lượt dùng của gói Pro |
| `docs/backlog.md` | Danh sách việc, bắt đầu từ Milestone 0 |
| `docs/art/style-guide.md` | Style guide hình ảnh bản nháp, chờ bạn duyệt |
| `docs/design/_template.md` | Mẫu spec cho từng hệ thống |
| `tools/` | Script chạy test và lọc log, in kết quả ngắn gọn |

## Bắt đầu

1. Giải nén vào một thư mục, ví dụ `~/Projects/indie-to-empire`.
2. Làm task **P0-01** trong `docs/backlog.md`: cài Git, Unity Hub + Unity 6 LTS (kèm Android Build Support), .NET SDK 8 và Claude Code.
   Cách cài Claude Code: https://code.claude.com/docs/en/overview
3. Mở terminal ở thư mục repo, chạy `claude`, đăng nhập bằng tài khoản Claude Pro của bạn.
   Nếu máy có biến môi trường `ANTHROPIC_API_KEY`, hãy xóa nó, nếu không Claude Code sẽ tính tiền theo API thay vì dùng gói Pro.
4. Trên macOS/Linux, cho phép chạy script: `chmod +x tools/*.sh`. Trên Windows, chạy script bằng Git Bash.

## Một vòng làm việc

1. `Use the producer agent: what's next?` → producer chọn task và đưa sẵn câu lệnh cho agent phụ trách.
2. Dán câu lệnh đó, ví dụ `Use the sim-programmer agent to do task P0-02.`
3. Xong thì `Use the qa-reviewer agent to review task P0-02.`
4. Bạn tự kiểm tra (mở Unity, chạy trên điện thoại), rồi commit.
5. Gõ `/clear` trước khi sang task mới.

## Tiết kiệm lượt dùng của gói Pro

- Mỗi task một phiên, xong là `/clear`.
- Chỉ gọi `game-designer` (chạy Opus) khi cần quyết định thiết kế lớn.
- Gõ `/usage` để xem phần nào tốn nhiều nhất.
- Khi hết lượt trong khung 5 giờ, chuyển sang việc của bạn: chơi thử, gom ảnh tham khảo, duyệt spec.


## Chạy test lõi mô phỏng

Cần .NET 8 SDK (ví dụ `brew install --cask dotnet-sdk`), rồi chạy `tools/test-sim.sh`. Chạy mô phỏng hàng loạt để cân bằng: `tools/balance.sh`.

Phần Unity (thư mục `game/`) đã được gỡ khỏi repo ngày 2026-12-17; lõi mô phỏng vẫn là một Unity package dùng lại được khi quay lại làm client.
