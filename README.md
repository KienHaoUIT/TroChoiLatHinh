# 🐾 Animal Memory Game (Trò Chơi Lật Hình)

Trò chơi lật thẻ ghi nhớ động vật phát triển bằng **WPF (.NET 10)** theo kiến trúc **MVVM**, đồng bộ dữ liệu trực tuyến qua **Supabase (PostgreSQL)**.

- **Nền tảng:** Windows Desktop — WPF (`net10.0-windows`)
- **Kiến trúc:** MVVM thuần (tự cài đặt `INotifyPropertyChanged`, `ICommand`, không dùng thư viện UI ngoài)
- **Cơ sở dữ liệu:** Supabase (PostgreSQL) thông qua `Npgsql 9.0.3` (`async/await` toàn bộ)

---

## 1. Tính năng chính

### 🎮 Ba chế độ chơi
- **Chơi đơn:** 5 kích thước bàn (`2×2`, `3×3`, `4×4`, `5×5`, `6×6`), hỗ trợ **Tạm dừng** và **Gợi ý** (tối đa 3 lần/ván, `-50` điểm/lần).
- **Time Attack (Đếm ngược):** chạy đua với đồng hồ, không gợi ý, không tạm dừng, giới hạn số lượt sai (`2×2`: 4 • `3×3`: 10 • `4×4`: 20 • `5×5`: 35 • `6×6`: 50). Từ bàn `4×4` trở lên, cứ ghép đúng 12 lá sẽ kích hoạt **Troll tráo ngẫu nhiên 4 thẻ đang úp**.
  - **👑 Time Attack `6×6` (Trùm cuối):** nút lửa cháy & Intro mở màn, thời gian `02:10`, tự ẩn cặp thẻ đã ghép, chỉ cộng giờ khi đạt Combo (`+2.5s`), lộ mặt sai `0.5s`, sai 2 lần liên tiếp `-1s`, sai 4 lần liên tiếp bị tráo phạt 2 thẻ.
- **Đấu 1 vs 1 Online:** tạo phòng hoặc nhập mã phòng 6 ký tự trên Supabase, hai người chơi giải chung một bố cục bàn (`seed`), theo dõi tiến độ đối thủ theo thời gian thực và hỗ trợ **Tái đấu** ngay trong phòng.

### ✨ Cơ chế hỗ trợ & hiệu ứng
- **Show sớm đầu ván:** mở nhanh mặt thẻ trước khi tính giờ (`3×3`: `0.5s`, `4×4`: `1s`, `5×5`: `1.5s`, `6×6`: `2s`; riêng Time Attack `6×6`: `1.5s`). Có thể bật/tắt trong Cài đặt.
- **Combo liên tiếp:** ghép đúng từ 2 cặp liên tiếp trở lên được cộng điểm thưởng (`+20` đến `+100` điểm/cặp) và cộng thêm thời gian trong Time Attack.
- **Giao diện Sáng / Tối & Hoạt ảnh XAML:** lật thẻ 3D, rung khi sai, pháo giấy chiến thắng, đổi theme tức thì qua `DynamicResource`.

### 📊 Quản lý dữ liệu & Cài đặt
- **Lịch sử chơi:** xem 50 ván gần nhất, tìm kiếm theo tên, lọc theo kích thước bàn, sửa tên hoặc xóa bản ghi.
- **Bảng xếp hạng:** Top 10 điểm cao nhất cho từng kích thước bàn (huy chương 🥇 🥈 🥉).
- **Thống kê:** tổng số ván, điểm cao nhất, điểm/thời gian trung bình và biểu đồ cột theo từng chế độ.
- **Cài đặt:** chỉnh âm lượng nhạc nền & hiệu ứng, bật/tắt chuyển động, bật/tắt Show sớm, chuyển chế độ Sáng/Tối (lưu tại `%LOCALAPPDATA%\TroChoiLatHinh\caidat.json`).

---

## 2. Công thức tính điểm

```text
Điểm = Max(0, 1000 - 10 × Số lượt lật - 2 × Số giây chơi - 50 × Số gợi ý + Thưởng Combo + Thưởng Time Attack)
```

- **Thưởng Combo:** ghép đúng liên tiếp lần thứ `k` (`k ≥ 2`) cộng `Min((k - 1) × 20, 100)` điểm.
- **Thưởng Time Attack (khi thắng):** `+5 × Số giây còn dư` (nếu hết giờ hoặc hết lượt sai sẽ không lưu điểm).

---

## 3. Cấu trúc thư mục

```text
TroChoiLatHinh/
├─ App.xaml / MainWindow.xaml   # Khởi động ứng dụng & điều hướng 8 màn hình
├─ appsettings.json             # Chuỗi kết nối Supabase (ưu tiên appsettings.local.json nếu có)
├─ CoSoDuLieu/CoSoDuLieu.sql    # Script tạo bảng ket_qua_choi & phong_dau trên Supabase
├─ MoHinh/                      # Model: LaBai, KetQuaChoi, HangXepHang, ThongKeCheDo, PhongDau, CaiDatTroChoi
├─ DuLieu/                      # Truy cập PostgreSQL: KetNoiDuLieu, KhoKetQua, KhoPhongDau
├─ DichVu/                      # Nghiệp vụ thuần: TaoBanChoi (Fisher-Yates), TinhDiem, TaiAnhDongVat
├─ Lenh/                        # ICommand: LenhCoBan, LenhBatDongBo
├─ GiaoDien/                    # Đổi theme Sáng/Tối (QuanLyGiaoDien) & hiệu ứng PhaoGiay
├─ ViewModel/                   # TroChoiViewModel (chia partial class theo từng nhóm chức năng)
├─ View/                        # 8 UserControl: TrangChu, TroChoi, KetQua, DauOnline, LichSu, BangXepHang, ThongKe, CaiDat
└─ TaiNguyen/                   # MauGiaoDien.xaml (Style/Template), 18 ảnh động vật & âm thanh MP3/WAV
```

---

## 4. Cài đặt và chạy dự án

### Yêu cầu
- **Hệ điều hành:** Windows 10 / 11
- **SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/download) (hỗ trợ Windows Desktop / WPF)
- **IDE:** Visual Studio 2022+ (workload *.NET desktop development*) hoặc chạy qua CLI

### Bước 1 — Cơ sở dữ liệu (Supabase)
Dự án đã cấu hình sẵn kết nối trong `appsettings.json`. Nếu muốn dùng project Supabase riêng:
1. Mở **Supabase SQL Editor** và chạy toàn bộ nội dung file `CoSoDuLieu/CoSoDuLieu.sql`.
2. Tạo file `appsettings.local.json` ở thư mục gốc dự án (file này đã nằm trong `.gitignore`):
   ```json
   {
     "ConnectionStrings": {
       "AnimalMemoryDB": "Host=...;Port=5432;Database=postgres;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
     }
   }
   ```

### Bước 2 — Build & Chạy
- **Visual Studio:** mở `TroChoiLatHinh.sln` (hoặc `TroChoiLatHinh.slnx`) → nhấn **F5**.
- **Dòng lệnh (PowerShell):**
  ```powershell
  dotnet restore .\TroChoiLatHinh.csproj
  dotnet run --project .\TroChoiLatHinh.csproj
  ```
