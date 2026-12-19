# Quy tắc vận hành Context (GEMINI.md)

## 1. Khi bắt đầu phiên làm việc mới
- Khi bắt đầu phiên mới hoặc khi người dùng nói **"tiếp tục"**, **LUÔN đọc `CONTEXT.md` trước tiên**.
- Chỉ đọc các file trong `docs/` hoặc `CHANGELOG.md` khi nhiệm vụ hiện tại liên quan trực tiếp đến phần đó.

## 2. Khi cập nhật Context
Khi người dùng yêu cầu **"lưu context"** hoặc khi kết thúc một tính năng lớn, cập nhật `CONTEXT.md` theo các nguyên tắc sau:
- Giữ `CONTEXT.md` **dưới 150 dòng**.
- Chỉ lưu **TRẠNG THÁI HIỆN TẠI & QUYẾT ĐỊNH (Snapshot)**, không viết nhật ký dài dòng.
- **Không dán code dài** vào `CONTEXT.md`; chỉ ghi đường dẫn file/hàm liên quan.
- Đẩy các mục **"Đã hoàn thành"** cũ sang `CHANGELOG.md` để `CONTEXT.md` luôn gọn nhẹ.
- Nếu một chủ đề (như DB schema, API spec, kiến trúc) dài **quá 30 dòng**, tách ra file riêng trong `docs/` và chỉ để link tham chiếu trong `CONTEXT.md`.
