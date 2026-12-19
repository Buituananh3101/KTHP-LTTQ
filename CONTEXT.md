# CONTEXT — KTHP-LTTQ

## 1. Mục tiêu & Tech stack
- Ứng dụng desktop WinForms (C# / `.NET Framework 4.7.2`) phục vụ bài thi/đồ án KTHP-LTTQ (Quản lý chuyến bay & Thống kê).
- Solution: `KTHP-LTTQ.slnx` | Project: `KTHP-LTTQ/KTHP-LTTQ.csproj` (`OutputType: WinExe`).
- Cơ sở dữ liệu: SQL Server (`localhost\SQLEXPRESS`, `Integrated Security=true`, cấu hình hiện tại trỏ tới `LTTQ_De13_QLChuyenBay`).

## 2. Cấu trúc & File trọng tâm
- `KTHP-LTTQ.slnx`: File solution gốc.
- `KTHP-LTTQ/Program.cs`: Điểm khởi chạy ứng dụng WinForms.
- `KTHP-LTTQ/frmQuanLyChuyenBay.cs` (+ `.Designer.cs`): Form quản lý chuyến bay.
- `KTHP-LTTQ/frmThongKe.cs` (+ `.Designer.cs`): Form thống kê/báo cáo.
- `KTHP-LTTQ/Classes/DataProcessing.cs`: Lớp kết nối và thao tác SQL Server (`strConnect`, `ReadData`, ...).
- `KTHP-LTTQ/Classes/BaoCao.cs`: Lớp xử lý báo cáo.
- `de5.pdf`: Tài liệu đề tham khảo ở thư mục gốc.

## 3. Quy ước bắt buộc
- Build/Run: Mở `KTHP-LTTQ.slnx` bằng Visual Studio hoặc build bằng MSBuild (`msbuild KTHP-LTTQ.slnx /p:Configuration=Debug`).
- Kết nối CSDL: Chuỗi kết nối đặt trong `KTHP-LTTQ/Classes/DataProcessing.cs` (`strConnect`); khi đổi máy cần kiểm tra lại SQL Server instance (`localhost\SQLEXPRESS`) và tên database.
- Tránh commit các thư mục build/IDE tạm (`bin/`, `obj/`, `.vs/` đã được `.gitignore` loại trừ).

## 4. Đã hoàn thành gần đây
- Đã có sẵn khung project WinForms `.NET Framework 4.7.2` với `frmQuanLyChuyenBay`, `frmThongKe`, `DataProcessing.cs`, `BaoCao.cs`.
- Thiết lập hệ thống quản lý context trên Git (`GEMINI.md`, `CONTEXT.md`, `CHANGELOG.md`).

## 5. Đang làm dở / Lỗi cần xử lý
- Chưa xác nhận đề áp dụng chính thức: trong gốc repo có `de5.pdf`, nhưng `KTHP-LTTQ/Classes/DataProcessing.cs` đang ghi `Database=LTTQ_De13_QLChuyenBay`.

## 6. Bước tiếp theo (Next steps)
1. Xác nhận yêu cầu đề đang làm (`de5.pdf` hay `De13_QLChuyenBay`) và kiểm tra kết nối SQL Server trên máy hiện tại.
2. Rà soát chức năng còn thiếu/cần chỉnh trong `frmQuanLyChuyenBay.cs` và `frmThongKe.cs`.
3. Cập nhật `CONTEXT.md` sau khi hoàn thành kiểm tra/tính năng tiếp theo.

## 7. Tài liệu tham chiếu (`docs/`)
- Chưa có file tách riêng trong `docs/`.
- Tài liệu gốc: `de5.pdf`.
