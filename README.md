# 🐾 Animal Memory Game — Trò Chơi Lật Hình Động Vật

Đồ án môn **Lập Trình Trực Quan (LTTQ)** — ứng dụng trò chơi lật thẻ ghi nhớ trên Windows được xây dựng bằng **WPF (.NET 10)** theo kiến trúc **MVVM thuần**, kết nối cơ sở dữ liệu đám mây **Supabase (PostgreSQL)** để lưu trữ thành tích và thi đấu **1 vs 1 trực tuyến**.

| Thành phần | Công nghệ / Thiết kế |
|---|---|
| **Nền tảng & Giao diện** | Windows Desktop — **WPF** (`net10.0-windows`), XAML `ControlTemplate` & `Storyboard` tự viết |
| **Kiến trúc phần mềm** | **MVVM thuần** (`INotifyPropertyChanged`, `ICommand`), không phụ thuộc thư viện UI/MVVM bên ngoài |
| **Cơ sở dữ liệu** | **Supabase (PostgreSQL)** — truy cập bất đồng bộ 100% (`async/await`) qua gói `Npgsql 9.0.3` |
| **Quy mô giao diện** | **8 màn hình** (`UserControl`), hỗ trợ đổi giao diện **Sáng / Tối** tức thì qua `DynamicResource` |

---

## 1. Tính năng nổi bật

### 🎮 Ba chế độ chơi
1. **Chơi đơn (Classic):**
   - 5 kích thước bàn: `2×2` (2 cặp), `3×3` (4 cặp + 1 ô trang trí giữa bàn), `4×4` (8 cặp), `5×5` (12 cặp + 1 ô trang trí), `6×6` (18 cặp).
   - Hỗ trợ **Tạm dừng** (che bàn, dừng `Stopwatch` chính xác tới từng mili-giây) và **Gợi ý** (mở 1 cặp chưa ghép trong `1.2s`, tối đa 3 lần/ván, `-50` điểm/lần).
2. **Time Attack (Chạy đua thời gian):**
   - Đếm ngược thời gian (`2×2`: `12s` • `3×3`: `25s` • `4×4`: `50s` • `5×5`: `85s` • `6×6`: `02:20`), ghép đúng được cộng thêm giây; không gợi ý, không tạm dừng.
   - Giới hạn số lượt sai tối đa (`2×2`: `4` • `3×3`: `10` • `4×4`: `20` • `5×5`: `35` • `6×6`: `50` lần) — hết giờ hoặc hết lượt sai đều thua ngay.
   - **Cơ chế Troll (`4×4` trở lên):** cứ mỗi **12 lá ghép đúng** (6 cặp), hệ thống tự chọn 4 thẻ đang úp, tráo đổi vị trí cho nhau và phát sáng viền tím cảnh báo trong `4s`.
   - **👑 Chế độ `6×6` Trùm cuối:** hiệu ứng lửa cháy quanh nút Time Attack ở trang chủ + Intro mở màn kịch tính; cặp thẻ đã ghép tự mờ biến mất khỏi bàn; lộ mặt sai chỉ `0.5s`; chỉ cộng giờ khi đạt **Combo (`+2.5s`)**; sai 2 lần liên tiếp bị phạt `-1s`, sai 4 lần liên tiếp bị tráo phạt 2 thẻ.
3. **Đấu 1 vs 1 Online:**
   - Tạo phòng (sinh mã 6 chữ số) hoặc nhập mã phòng để vào **phòng chờ** qua Supabase.
   - **Đồng bộ Sẵn sàng 2 chiều:** cả Chủ phòng và Đối thủ đều phải bấm **Sẵn sàng** (`san_sang_1`, `san_sang_2`), sau đó hệ thống đếm ngược đồng bộ `2s` theo mốc thời gian máy chủ (`bat_dau_luc`) để hai máy mở bàn bài cùng một lúc.
   - **Thắng / Thua tức thì (First-to-Finish):** hai máy dùng chung `seed_ban` nên bố cục thẻ giống hệt nhau; ai ghép xong toàn bộ cặp trước sẽ thắng ngay lập tức, bên còn lại tự dừng bàn chơi và chuyển thẳng sang màn hình **DEFEAT** (kèm huy hiệu `VICTORY` / `DEFEAT` / `DRAW` nền trong suốt và 3 âm thanh riêng).
   - **Heartbeat chống treo phòng & Tái đấu 2 chiều:** tự xử thua nếu mất kết nối quá `25s`; hỗ trợ **Tái đấu** xác nhận từ cả hai phía và lưu lịch sử lượt cũ vào bảng `luot_dau_online`.

### ✨ Cơ chế phụ trợ & Quản lý dữ liệu
- **Show sớm đầu ván:** mở toàn bộ thẻ đầu ván trước khi đồng hồ chạy (`3×3`: `0.5s` • `4×4`: `1s` • `5×5`: `1.5s` • `6×6`: `2s`; riêng Time Attack `6×6`: `1.5s`). Có thể bật/tắt trong Cài đặt.
- **Combo liên tiếp:** ghép đúng từ 2 cặp liên tiếp trở lên nhận thưởng `+20` → `+100` điểm/cặp kèm thông báo hiệu ứng bật nảy.
- **Lịch sử • Bảng xếp hạng • Thống kê • Cài đặt:** tra cứu/lọc/sửa/xóa 50 ván gần nhất, bảng vàng Top 10 tách riêng theo **Classic / Time Attack** và kích thước bàn (🥇🥈🥉), biểu đồ cột tự dựng bằng XAML và lưu cấu hình cá nhân ra JSON.

---

## 2. Công thức tính điểm

```text
Điểm = Max(0, 1000 − 10 × Số lượt lật − 2 × Số giây chơi − 50 × Số gợi ý + Thưởng Combo + Thưởng Time Attack)
```

- **Thưởng Combo:** ở cặp đúng liên tiếp thứ `k` (`k ≥ 2`), cộng `Min((k − 1) × 20, 100)` điểm.
- **Thưởng Time Attack (chỉ khi thắng):** cộng `5 × Số giây còn dư` (thua Time Attack điểm bằng `0` và không lưu lên bảng xếp hạng).

---

## 3. Kiến trúc MVVM & Luồng phụ thuộc

```mermaid
flowchart TD
    View["View (8 UserControl XAML) - Chỉ Binding và Command"] --> VM["ViewModel (TroChoiViewModel) - Trạng thái, Đồng hồ, Điều hướng"]
    VM --> DV["DichVu - Chia bài, Tính điểm, Tải ảnh"]
    VM --> DL["DuLieu (Npgsql async) - KhoKetQua, KhoPhongDau"]
    VM --> GD["GiaoDien và Âm thanh - Theme Sáng/Tối, Pháo giấy, Nhạc"]
    DL --> DB[("Supabase PostgreSQL - ket_qua_choi, phong_dau, luot_dau_online")]
```

- **Phụ thuộc một chiều:** `View` chỉ giao tiếp với `ViewModel` qua `Binding` và `ICommand`, tuyệt đối không gọi trực tiếp cơ sở dữ liệu hay xử lý nghiệp vụ trong code-behind.
- **Một `DataContext` trung tâm:** `MainWindow` khởi tạo duy nhất một `TroChoiViewModel`; việc chuyển đổi giữa 8 màn hình được điều khiển qua biến `enum ManHinh`.
- **Tổ chức `partial class`:** `TroChoiViewModel` được tách thành 7 file theo từng mảng nghiệp vụ để code ngắn gọn, dễ đọc và dễ làm việc nhóm trên Git.

---

## 4. Cấu trúc dự án — Ý nghĩa từng thư mục và từng file

```text
TroChoiLatHinh/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── QuanLyNhacNen.cs / QuanLyAmThanh.cs
├── TroChoiLatHinh.csproj / .sln / .slnx
├── appsettings.json
├── CoSoDuLieu/
├── MoHinh/
├── DuLieu/
├── DichVu/
├── Lenh/
├── ViewModel/
├── View/
├── GiaoDien/
└── TaiNguyen/
```

### 4.1. Thư mục gốc (Khởi động, cấu hình & kênh âm thanh)
| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `TroChoiLatHinh.csproj` | Cấu hình project WPF `.NET 10`, khai báo gói `Npgsql 9.0.3`, nhúng `Resource` ảnh động vật và copy âm thanh / `appsettings.json` ra thư mục build (hỗ trợ đóng gói Windows Portable với `ExcludeFromSingleFile="true"`). |
| `TroChoiLatHinh.sln` / `.slnx` | File Solution để mở toàn bộ dự án trong Visual Studio. |
| `appsettings.json` | Chứa chuỗi kết nối mặc định tới Supabase PostgreSQL (`AnimalMemoryDB`). Hỗ trợ ghi đè bằng `appsettings.local.json` (đã `.gitignore`) cho từng máy cá nhân. |
| `App.xaml` / `App.xaml.cs` | Điểm khởi chạy ứng dụng WPF; nạp từ điển tài nguyên dùng chung `TaiNguyen/MauGiaoDien.xaml` cho toàn app. |
| `MainWindow.xaml` / `.xaml.cs` | Cửa sổ khung (Shell): khởi tạo `TroChoiViewModel` làm `DataContext`, xếp chồng 8 màn hình `UserControl`, tự co kích thước theo màn hình máy và bắt log chi tiết nếu có lỗi XAML. |
| `QuanLyNhacNen.cs` | Kênh `MediaPlayer` phát nhạc nền ngẫu nhiên từ thư mục `TaiNguyen/AmThanh`, tự chuyển bài mới khi hết bài và điều chỉnh âm lượng độc lập. |
| `QuanLyAmThanh.cs` | Kênh `MediaPlayer` riêng cho hiệu ứng âm thanh ngắn (`ghep-dung`, `ghep-sai`, `chien-thang`, `victory-1v1`, `defeat-1v1`, `draw-1v1`, hỗ trợ cả `.wav` và `.mp3`) để không làm ngắt nhạc nền đang phát. |

### 4.2. Thư mục `MoHinh/` (Model — Thực thể dữ liệu)
Chứa các lớp dữ liệu biểu diễn đối tượng trong game và bản ghi từ cơ sở dữ liệu:

| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `LaBai.cs` | Đại diện một ô trên bàn chơi (mã cặp, tên động vật, đường dẫn ảnh, trạng thái `DaLat`, `DaGhep`, `GhepSai`, `DangGoiY`, `DangBiDoiCho`, `AnKhiDaGhep`, ô trang trí `LaTrangTri` và hàm `DoiNoiDung` để tráo thẻ tại chỗ). |
| `KetQuaChoi.cs` | Một bản ghi kết quả ván chơi đơn / Time Attack lưu trong bảng `ket_qua_choi` (tên người chơi, kích thước bàn, số lượt, thời gian, số cặp, điểm số, ngày chơi). |
| `HangXepHang.cs` | Kế thừa/mở rộng thông tin kết quả kèm thứ hạng hiển thị huy chương (`🥇 1`, `🥈 2`, `🥉 3`, `#4`...) cho màn hình Bảng xếp hạng. |
| `ThongKeCheDo.cs` | Dữ liệu tổng hợp của từng kích thước bàn (số ván đã chơi, điểm cao nhất, điểm trung bình, thời gian trung bình, tỷ lệ chiều cao cột biểu đồ). |
| `PhongDau.cs` | Thực thể ánh xạ một dòng trong bảng `phong_dau` cho chế độ 1 vs 1 Online (mã phòng, `ma_luot`, `seed_ban`, trạng thái phòng, tiến độ & thời gian của 2 người chơi, `san_sang_1/2`, `san_sang_tai_dau_1/2`, `mat_ket_noi_1/2`, `cho_bat_dau_ms`, người thắng/thua). |
| `CaiDatTroChoi.cs` | Mô hình cấu hình lưu xuống file JSON cục bộ (giao diện Sáng/Tối, bật/tắt & âm lượng nhạc nền/hiệu ứng, hiệu ứng chuyển động, Show sớm). |

### 4.3. Thư mục `DuLieu/` (Data Access Layer — Truy cập Supabase PostgreSQL)
Toàn bộ câu lệnh SQL đều tham số hóa (`NpgsqlParameter`) chống SQL Injection và chạy bất đồng bộ:

| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `KetNoiDuLieu.cs` | Đọc và cache chuỗi kết nối một lần duy nhất (ưu tiên `appsettings.local.json` trước `appsettings.json`), cung cấp `NpgsqlConnection` và tự động bổ sung các cột/bảng mới (`DamBaoCauTrucBangAsync`) khi mở kết nối Supabase. |
| `KhoKetQua.cs` | Thực hiện CRUD và truy vấn thống kê trên bảng `public.ket_qua_choi`: thêm kết quả mới, tìm kiếm & lọc 50 lịch sử gần nhất, sửa tên người chơi, xóa bản ghi, lấy Top 10 xếp hạng và tổng hợp thống kê 5 chế độ. |
| `KhoPhongDau.cs` | Quản lý vòng đời phòng đấu 1 vs 1 trên bảng `public.phong_dau`: tạo phòng mã 6 số, vào phòng chờ nguyên tử, đồng bộ sẵn sàng 2 người (`CapNhatSanSangAsync`) kèm mốc đếm ngược `bat_dau_luc`, chốt thắng/thua tức thì (`HoanThanhAsync`), heartbeat timeout, bỏ cuộc và tái đấu xác nhận 2 chiều (`TaiDauAsync`). |

### 4.4. Thư mục `DichVu/` (Services — Thuật toán & Nghiệp vụ thuần)
Các lớp tĩnh tách biệt hoàn toàn khỏi giao diện WPF và SQL, dễ kiểm thử:

| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `TaoBanChoi.cs` | Sinh danh sách `LaBai` cho bàn `n × n`: xáo trộn kho 18 loài động vật và vị trí các cặp thẻ bằng thuật toán **Fisher–Yates** (hỗ trợ truyền `Random(seed)` để đồng bộ bàn 1 vs 1), chèn ô dấu chân `🐾` vào tâm bàn lẻ (`3×3`, `5×5`). |
| `TinhDiem.cs` | Chứa công thức chuẩn tính điểm thưởng chuỗi Combo (`TinhThuongCombo`) và tổng điểm cuối ván (`Tinh`). |
| `TaiAnhDongVat.cs` | Tra cứu đường dẫn URI ảnh động vật trong `Resource` (`.png` / `.jpg`) kèm bộ nhớ đệm `ConcurrentDictionary` để không phải dò lại nhiều lần. |

### 4.5. Thư mục `Lenh/` (Commands — Kết nối sự kiện giao diện)
| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `LenhCoBan.cs` | Cài đặt `ICommand` đồng bộ cho các thao tác tức thì (chọn chế độ, lật thẻ, tạm dừng, gợi ý, đổi màn hình). |
| `LenhBatDongBo.cs` | Cài đặt `ICommand` bất đồng bộ (`Func<object?, Task>`) cho các thao tác gọi Supabase, tự chặn bấm đúp khi đang tải và chuyển ngoại lệ về hàm xử lý lỗi an toàn. |

### 4.6. Thư mục `ViewModel/` (Điều phối trạng thái & Luồng trò chơi)
| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `ViewModelBase.cs` | Lớp cơ sở cài đặt `INotifyPropertyChanged` và phương thức `SetProperty<T>` giúp cập nhật giao diện gọn nhẹ. |
| `ManHinh.cs` | `enum ManHinh` định danh 8 màn hình của ứng dụng (`TrangChu`, `Choi`, `KetQua`, `LichSu`, `BangXepHang`, `ThongKe`, `CaiDat`, `DauOnline`). |
| `TroChoiViewModel.cs` | Phần lõi của ViewModel: khởi tạo lệnh, quản lý chọn bàn, bắt đầu ván, xử lý lật 2 thẻ đúng/sai, kết thúc ván và lưu kết quả bất đồng bộ. |
| `TroChoiViewModel.HoTroChoi.cs` | Toàn bộ cơ chế gameplay nâng cao: đồng hồ `Stopwatch`, **Tạm dừng/Tiếp tục**, **Gợi ý**, **Show sớm**, **Combo**, **Time Attack**, **Troll tráo thẻ**, luật **Trùm cuối `6×6`** và Intro mở màn. |
| `TroChoiViewModel.DauOnline.cs` | Điều phối sảnh chờ, tạo/vào phòng, đồng bộ tiến độ định kỳ (`DispatcherTimer`), phân định thắng thua, rời phòng và lời mời **Tái đấu 1 vs 1**. |
| `TroChoiViewModel.LichSu.cs` | Trạng thái tìm kiếm theo tên, lọc theo kích thước bàn, sửa tên và xóa dòng lịch sử chơi. |
| `TroChoiViewModel.BangXepHang.cs` | Tải và chuyển đổi danh sách Top 10 của từng chế độ bàn (`2×2` → `6×6`). |
| `TroChoiViewModel.ThongKe.cs` | Tải số liệu tổng hợp toàn hệ thống và tính chiều cao tương đối cho biểu đồ cột 5 chế độ. |
| `TroChoiViewModel.CaiDat.cs` | Đọc/ghi an toàn file `caidat.json` (ghi qua file `.tmp` rồi `File.Move`), áp dụng ngay âm lượng, hiệu ứng và giao diện Sáng/Tối. |

### 4.7. Thư mục `View/` (8 Màn hình giao diện XAML)
Mỗi màn hình là một `UserControl` độc lập (gồm cặp `.xaml` bố cục và `.xaml.cs` chỉ gọi `InitializeComponent()`):

| File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `TrangChuView.xaml` | Màn hình chính: nhập tên người chơi, chọn bàn `2×2` → `6×6`, vào 3 chế độ chơi (Chơi đơn, Time Attack có hiệu ứng lửa khi chọn `6×6`, Đấu 1 vs 1) và 4 mục quản lý. |
| `TroChoiView.xaml` | Màn hình bàn chơi: 3 thẻ thông số (lượt lật, số cặp, đồng hồ), cảnh báo tráo thẻ, lưới bài `UniformGrid` tự co giãn, thông báo Show sớm / Combo / Intro `6×6`, màn che Tạm dừng và cột trạng thái bên phải. |
| `KetQuaView.xaml` | Màn hình tổng kết sau ván đơn / Time Attack: cúp/biểu tượng kết quả, câu nhận xét vui theo tốc độ giải, thống kê chi tiết, pháo giấy khi thắng và nút Chơi lại. |
| `DauOnlineView.xaml` | Màn hình Đấu 1 vs 1 gồm 3 bước: chọn bàn để tạo phòng hoặc nhập mã vào phòng chờ → phòng chờ hiển thị trạng thái sẵn sàng 2 người, nút sao chép mã, nút **Sẵn sàng** & đếm ngược đồng bộ `2s` → banner kết quả `VICTORY` / `DEFEAT` / `DRAW`, so sánh trực diện & nút **Tái đấu**. |
| `LichSuView.xaml` | Bảng `DataGrid` 50 ván gần nhất kèm ô tìm kiếm tên, `ComboBox` lọc kích thước bàn, khung sửa tên trực tiếp và nút xóa kết quả. |
| `BangXepHangView.xaml` | Hiển thị Top 10 theo từng tab kích thước bàn, nổi bật màu Vàng / Bạc / Đồng cho 3 thứ hạng đầu. |
| `ThongKeView.xaml` | 4 thẻ chỉ số tổng quan và biểu đồ cột trực quan so sánh số lượt chơi, điểm trung bình, điểm cao nhất giữa 5 chế độ. |
| `CaiDatView.xaml` | Giao diện bật/tắt và kéo thanh trượt âm lượng nhạc nền, âm thanh hiệu ứng, hiệu ứng chuyển động, Show sớm, chế độ Tối và khôi phục mặc định. |

### 4.8. Thư mục `GiaoDien/`, `TaiNguyen/` và `CoSoDuLieu/`
| Thư mục / File | Ý nghĩa & Nhiệm vụ |
|---|---|
| `GiaoDien/QuanLyGiaoDien.cs` | Chứa bảng mã màu song song **Sáng / Tối** (35 khóa màu `SolidColorBrush` đã `Freeze()`), cập nhật trực tiếp `Application.Current.Resources` để đổi theme mượt không cần khởi động lại. |
| `GiaoDien/PhaoGiay.cs` | Control đồ họa nhẹ vẽ 36 mảnh pháo giấy rơi & xoay mượt trên màn hình chiến thắng (tái sử dụng `Brush` tĩnh để tối ưu bộ nhớ). |
| `TaiNguyen/MauGiaoDien.xaml` | Từ điển giao diện trung tâm: bảng màu mặc định, style nút bấm, hiệu ứng lửa `NutTimeAttack`, template lá bài 3D `NutLaBai` (lật, nhún xanh, rung đỏ, viền vàng gợi ý, viền tím tráo chỗ, ẩn thẻ `6×6`), style `DataGrid`/`ComboBox` đồng bộ Dark Mode. |
| `TaiNguyen/HinhAnh/` | Bộ 18 ảnh `.png` động vật sắc nét dùng cho tối đa 18 cặp trên bàn `6×6` và 3 ảnh chữ huy hiệu 1 vs 1 nền trong suốt (`chu-victory-1v1.png`, `chu-defeat-1v1.png`, `chu-draw-1v1.png`). |
| `TaiNguyen/AmThanh/` | 3 bản nhạc nền `.mp3` và thư mục con `HieuUng/` chứa 6 file hiệu ứng (`ghep-dung.wav`, `ghep-sai.wav`, `chien-thang.wav`, `victory-1v1.mp3`, `defeat-1v1.mp3`, `draw-1v1.wav`). |
| `CoSoDuLieu/CoSoDuLieu.sql` | Script PostgreSQL khởi tạo/cập nhật 3 bảng `public.ket_qua_choi`, `public.phong_dau`, `public.luot_dau_online`, các chỉ mục (`INDEX`) tối ưu truy vấn và bật Row Level Security (`RLS`) trên Supabase. |

---

## 5. Thiết kế Cơ sở dữ liệu (Supabase PostgreSQL)

1. **Bảng `public.ket_qua_choi`** — Lưu lịch sử các ván thắng (Chơi đơn & Time Attack):
   - `ma_ket_qua` (`IDENTITY PK`), `ten_nguoi_choi`, `kich_thuoc_ban` (`2..6`), `loai_che_do` (`classic` / `time_attack`), `so_luot_lat`, `thoi_gian_choi`, `so_cap_tim_duoc`, `diem_so`, `ngay_choi`.
2. **Bảng `public.phong_dau`** — Đồng bộ trận đấu 1 vs 1 Online:
   - `ma_phong` (`6 ký tự PK`), `ma_luot`, `kich_thuoc_ban`, `seed_ban`, `trang_thai` (`cho` / `dang_choi` / `ket_thuc` / `huy`), thông tin tiến độ & thời gian mili-giây của `nguoi_1` và `nguoi_2`, `san_sang_1/2`, `san_sang_tai_dau_1/2`, `mat_ket_noi_1/2`, `nhip_tim_1/2`, `bat_dau_luc`, `nguoi_thang`, `nguoi_thua`, `ngay_tao`.
3. **Bảng `public.luot_dau_online`** — Lưu lịch sử từng lượt đấu 1 vs 1 (không bị ghi đè khi tái đấu):
   - Khóa chính tổng hợp `(ma_phong, ma_luot)` tham chiếu `public.phong_dau (ma_phong) ON DELETE CASCADE`, lưu toàn bộ kết quả lượt đấu, người thắng/thua và `ngay_ket_thuc`.

---

## 6. Hướng dẫn chạy trò chơi (Windows 10 / 11)

Dự án đã kết nối sẵn cơ sở dữ liệu đám mây **Supabase** trong `appsettings.json`, nên người chơi **không cần cài SQL hay cấu hình database**.

### Cách 1 — Chạy nhanh bằng bản Windows Portable (Khuyên dùng)
Dành cho giảng viên và bạn bè muốn chơi ngay **không cần cài .NET 10 SDK hay Visual Studio**:

1. **Giải nén toàn bộ** file `TroChoiLatHinh-Windows-Portable.zip` ra một thư mục riêng.
   *(Không mở trực tiếp `.exe` bên trong cửa sổ `.zip`; giữ nguyên `appsettings.json` và thư mục `TaiNguyen/` nằm cạnh `TroChoiLatHinh.exe`.)*
2. Nhấp đúp vào **`TroChoiLatHinh.exe`** để mở game và chơi ngay.
3. Nếu Windows SmartScreen hiện cảnh báo *"Windows protected your PC"*: bấm **More info** (Thông tin thêm) → **Run anyway** (Vẫn chạy).
4. Cần kết nối Internet để lưu Lịch sử, xem Bảng xếp hạng và chơi chế độ Đấu 1 vs 1 Online.

### Cách 2 — Chạy từ mã nguồn (Git + .NET 10 SDK / Visual Studio)

#### Bước 1 — Cài đặt Git và .NET 10 SDK (chỉ làm 1 lần nếu máy chưa có)
1. **Cài Git:** tải bộ cài tại https://git-scm.com/downloads/win → mở file vừa tải và nhấn **Next** mặc định cho đến khi hoàn tất.
2. **Cài .NET 10 SDK:** tải bản **Windows x64 Installer** tại https://dotnet.microsoft.com/download/dotnet/10.0 → mở lên và nhấn **Install**.

*(Sau khi cài xong, nếu đang mở sẵn cửa sổ Terminal/PowerShell thì hãy tắt đi mở lại để Windows nhận lệnh `git` và `dotnet`.)*

#### Bước 2 — Mở PowerShell và tạo thư mục chứa dự án
1. Nhấn phím **Windows** trên bàn phím, gõ **`PowerShell`**, rồi nhấn **Enter**.
2. Copy và dán 2 lệnh sau vào cửa sổ PowerShell (nhấn **Enter**) để tạo một thư mục mới ở ổ `C:\` và đi vào thư mục đó:
   ```powershell
   mkdir C:\ProjectGame
   cd C:\ProjectGame
   ```
   *(Lưu ý: nên đặt đường dẫn gọn, không dấu và không khoảng trắng như `C:\ProjectGame` để tránh lỗi đường dẫn trên dòng lệnh.)*

#### Bước 3 — Tải mã nguồn từ GitHub về máy (`git clone`)
Chạy tiếp 2 lệnh sau để kéo toàn bộ dự án về và di chuyển vào bên trong thư mục mã nguồn:
```powershell
git clone https://github.com/KienHaoUIT/TroChoiLatHinh.git
cd TroChoiLatHinh
```

#### Bước 4 — Chạy trò chơi
Chạy 2 lệnh dưới đây để tải thư viện cần thiết và mở game:
```powershell
dotnet restore .\TroChoiLatHinh.csproj
dotnet run --project .\TroChoiLatHinh.csproj
```
Chờ vài giây cho lần biên dịch đầu tiên, cửa sổ trò chơi **Animal Memory Game** sẽ tự động hiện lên!

> **Mẹo (nếu máy bạn có cài Visual Studio 2022+):** sau khi xong **Bước 3**, bạn cũng có thể mở thư mục `C:\ProjectGame\TroChoiLatHinh`, nhấp đúp vào file `TroChoiLatHinh.sln` (hoặc `TroChoiLatHinh.slnx`) rồi nhấn phím **F5** để chạy game.

---

## 7. Tự đóng gói bản Windows Portable (`.exe` + `.zip`)

Chạy các lệnh sau trong PowerShell tại thư mục gốc dự án để tạo bản phát hành độc lập (`win-x64`, self-contained `.NET 10`):

```powershell
dotnet publish TroChoiLatHinh.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false `
  -o release\TroChoiLatHinh-Windows-Portable

Compress-Archive -Path release\TroChoiLatHinh-Windows-Portable `
  -DestinationPath release\TroChoiLatHinh-Windows-Portable.zip -CompressionLevel Optimal
```

Gói kết quả nằm tại `release\TroChoiLatHinh-Windows-Portable\` và `release\TroChoiLatHinh-Windows-Portable.zip` (thư mục `release/` đã được thêm vào `.gitignore` để không đẩy file nặng lên Git).
