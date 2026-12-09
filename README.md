# 🐾 Animal Memory Game

Trò chơi lật thẻ ghi nhớ động vật viết bằng **WPF (.NET 10)** theo kiến trúc **MVVM**, lưu kết quả vào **SQL Server** và có đầy đủ các màn hình lịch sử, xếp hạng, thống kê, cài đặt.

- **Nền tảng:** Windows (WPF)
- **Framework:** .NET 10 — `net10.0-windows`
- **Kiến trúc:** MVVM tự viết, không dùng framework MVVM bên ngoài
- **Cơ sở dữ liệu:** SQL Server Express — database `AnimalMemoryDB`
- **Truy cập dữ liệu:** `Microsoft.Data.SqlClient` 6.1.3, toàn bộ thao tác `async/await`
- **Số màn hình:** 7 (`TrangChuView` … `CaiDatView`)
- **Số chế độ chơi:** 5 (2×2, 3×3, 4×4, 5×5, 6×6)

---

## 1. Giới thiệu

Người chơi chọn một kích thước bàn, lật từng cặp thẻ động vật và cố gắng ghép đủ cặp với ít lượt lật, ít thời gian và ít gợi ý nhất. Khi thắng, kết quả được ghi bất đồng bộ xuống SQL Server; từ dữ liệu đó ứng dụng dựng lại lịch sử chơi, bảng xếp hạng Top 10 và biểu đồ thống kê.

Điểm nhấn kỹ thuật của đồ án:

- Bàn chơi được sinh bằng thuật toán **Fisher–Yates**, bàn lẻ có thêm **ô trang trí** ở chính giữa.
- Hiệu ứng lật thẻ, rung khi ghép sai, nhún khi ghép đúng, pháo giấy khi thắng đều làm bằng **XAML** (`ControlTemplate`, `Storyboard`, `DataTrigger`), không dùng thư viện ngoài.
- **Tạm dừng** dùng `Stopwatch` nên thời gian và các hạn chờ (úp sai 800 ms, gợi ý 1200 ms) dừng/tiếp tục đúng phần còn lại.
- **Gợi ý** mở sẵn một cặp chưa ghép, tối đa 3 lần mỗi ván và trừ 50 điểm mỗi lần.
- **Cài đặt** lưu ra JSON trong `%LOCALAPPDATA%`, có giao diện sáng/tối đổi màu qua `DynamicResource`.

### Bảy màn hình

- **Trang chủ** (`TrangChuView`): nhập tên, chọn chế độ 2×2 → 6×6, mở Lịch sử / Xếp hạng / Thống kê / Cài đặt.
- **Chơi** (`TroChoiView`): bàn thẻ, đồng hồ, số lượt lật, số cặp, nút Gợi ý và Tạm dừng.
- **Kết quả** (`KetQuaView`): điểm, thời gian, số lượt, số gợi ý đã dùng, hiệu ứng cúp và pháo giấy.
- **Lịch sử** (`LichSuView`): 50 kết quả gần nhất, tìm theo tên + lọc theo chế độ, sửa tên, xóa.
- **Xếp hạng** (`BangXepHangView`): Top 10 của từng chế độ, ba hạng đầu tô vàng / bạc / đồng.
- **Thống kê** (`ThongKeView`): tổng số ván, điểm cao nhất, điểm trung bình, thời gian trung bình, biểu đồ cột.
- **Cài đặt** (`CaiDatView`): bật/tắt và chỉnh âm lượng nhạc nền - hiệu ứng, chuyển động, giao diện sáng/tối.

---

## 2. Yêu cầu môi trường

- **Hệ điều hành:** Windows 10 / 11 (WPF chỉ chạy trên Windows).
- **SDK:** .NET 10 SDK — bản có hỗ trợ WPF.
- **IDE:** Visual Studio 2022 trở lên, workload **.NET desktop development**.
- **Cơ sở dữ liệu:** SQL Server Express + SQL Server Management Studio (SSMS).
- **Gói NuGet:** `Microsoft.Data.SqlClient` 6.1.3 (khai báo sẵn trong `TroChoiLatHinh.csproj`).

> ⚠️ Không cần cài thêm thư viện biểu đồ, MVVM Toolkit hay font ngoài. Toàn bộ hình ảnh, âm thanh và style đã nằm trong thư mục `TaiNguyen`.

---

## 3. Cấu trúc dự án

```text
TroChoiLatHinh/
├─ TroChoiLatHinh.sln           // solution mở bằng Visual Studio
├─ TroChoiLatHinh.slnx          // định dạng solution mới (mở thay thế .sln)
├─ TroChoiLatHinh.csproj        // WPF, net10.0-windows, SqlClient 6.1.3
├─ appsettings.json             // chuỗi kết nối SQL Server (copy ra thư mục build)
├─ App.xaml / App.xaml.cs       // điểm khởi động, nạp tài nguyên dùng chung
├─ MainWindow.xaml / .xaml.cs   // shell: xếp chồng và điều hướng 7 màn hình
├─ QuanLyNhacNen.cs             // kênh nhạc nền: phát ngẫu nhiên, hết bài đổi bài khác
├─ QuanLyAmThanh.cs             // kênh hiệu ứng riêng, không ngắt nhạc nền
│
├─ MoHinh/                      // thực thể dữ liệu
│  ├─ KetQuaChoi.cs
│  ├─ HangXepHang.cs
│  ├─ LaBai.cs
│  ├─ ThongKeCheDo.cs
│  └─ CaiDatTroChoi.cs
├─ DuLieu/                      // tầng truy cập SQL Server
│  ├─ KetNoiDuLieu.cs
│  └─ KhoKetQua.cs
├─ DichVu/                      // thuật toán thuần, không phụ thuộc giao diện
│  ├─ TaoBanChoi.cs
│  ├─ TinhDiem.cs
│  └─ TaiAnhDongVat.cs
├─ Lenh/                        // ICommand
│  ├─ LenhCoBan.cs
│  └─ LenhBatDongBo.cs
├─ ViewModel/                   // trạng thái + lệnh + đồng hồ
│  ├─ ViewModelBase.cs
│  ├─ TroChoiViewModel.cs
│  ├─ TroChoiViewModel.HoTroChoi.cs
│  ├─ TroChoiViewModel.LichSu.cs
│  ├─ TroChoiViewModel.BangXepHang.cs
│  ├─ TroChoiViewModel.ThongKe.cs
│  └─ TroChoiViewModel.CaiDat.cs
├─ View/                        // 7 UserControl, chỉ Binding và Command
│  ├─ TrangChuView.xaml
│  ├─ TroChoiView.xaml
│  ├─ KetQuaView.xaml
│  ├─ LichSuView.xaml
│  ├─ BangXepHangView.xaml
│  ├─ ThongKeView.xaml
│  └─ CaiDatView.xaml
├─ GiaoDien/                    // hỗ trợ hiển thị
│  ├─ QuanLyGiaoDien.cs         // đổi bảng màu sáng / tối
│  └─ PhaoGiay.cs               // 36 mảnh pháo giấy ở màn hình kết quả
├─ TaiNguyen/
│  ├─ MauGiaoDien.xaml          // style, màu, ControlTemplate dùng chung
│  ├─ HinhAnh/                  // 18 ảnh PNG động vật
│  └─ AmThanh/                  // 3 MP3 nhạc nền + HieuUng/ 3 WAV hiệu ứng
├─ CoSoDuLieu/
│  └─ CoSoDuLieu.sql            // tạo database + bảng, chạy lại nhiều lần vẫn an toàn
└─ bin/ , obj/                  // kết quả build (đã nằm trong .gitignore)
```

### Trách nhiệm từng thư mục

- **`MoHinh`**: thực thể và trạng thái hiển thị của một lá bài, một bản ghi kết quả. Lớp tiêu biểu: `LaBai`, `KetQuaChoi`, `HangXepHang`, `ThongKeCheDo`, `CaiDatTroChoi`.
- **`DuLieu`**: mở kết nối, đọc `appsettings.json`, chạy CRUD và truy vấn thống kê. Lớp tiêu biểu: `KetNoiDuLieu`, `KhoKetQua`.
- **`DichVu`**: thuật toán không phụ thuộc UI/SQL như chia bàn, tính điểm, tìm ảnh. Lớp tiêu biểu: `TaoBanChoi`, `TinhDiem`, `TaiAnhDongVat`.
- **`Lenh`**: đóng gói hành động thành `ICommand` cho XAML. Lớp tiêu biểu: `LenhCoBan`, `LenhBatDongBo`.
- **`ViewModel`**: trạng thái màn hình, dữ liệu binding, đồng hồ, gọi tầng `DuLieu`. Lớp tiêu biểu: `ViewModelBase`, `TroChoiViewModel`.
- **`View`**: chỉ bố trí giao diện, `Binding` và `Command`, không chứa logic nghiệp vụ. Gồm 7 `UserControl`.
- **`GiaoDien`**: đổi bảng màu động, hiệu ứng pháo giấy. Lớp tiêu biểu: `QuanLyGiaoDien`, `PhaoGiay`.
- **`TaiNguyen`**: tài nguyên dùng chung như màu, style, template thẻ, ảnh, âm thanh. Tệp tiêu biểu: `MauGiaoDien.xaml`.
- **`CoSoDuLieu`**: script khởi tạo database và bảng kết quả. Tệp tiêu biểu: `CoSoDuLieu.sql`.

> ℹ️ `TroChoiViewModel` là **partial class** được chia theo nhóm chức năng (chơi, lịch sử, xếp hạng, thống kê, cài đặt) để mỗi tệp chỉ còn vài trăm dòng dễ đọc, nhưng vẫn là **một** DataContext duy nhất cho cả 7 màn hình.

---

## 4. Kiến trúc và luồng hoạt động

### 4.1. Sơ đồ tầng

```mermaid
flowchart TB
    subgraph VIEW["View — 7 UserControl XAML"]
        V1[TrangChuView]
        V2[TroChoiView]
        V3[KetQuaView]
        V4[LichSuView]
        V5[BangXepHangView]
        V6[ThongKeView]
        V7[CaiDatView]
    end

    subgraph VM["ViewModel — TroChoiViewModel"]
        VM1["Trạng thái màn hình: LaManHinh*"]
        VM2["Lệnh: LenhCoBan / LenhBatDongBo"]
        VM3["Đồng hồ: Stopwatch + DispatcherTimer"]
    end

    subgraph DV["DichVu — thuật toán thuần"]
        DV1[TaoBanChoi]
        DV2[TinhDiem]
        DV3[TaiAnhDongVat]
    end

    subgraph DL["DuLieu — truy cập SQL"]
        DL1[KhoKetQua]
        DL2[KetNoiDuLieu]
    end

    subgraph GD["GiaoDien — hỗ trợ hiển thị"]
        GD1[QuanLyGiaoDien]
        GD2[PhaoGiay]
        GD3[QuanLyNhacNen]
        GD4[QuanLyAmThanh]
    end

    DB[("SQL Server<br/>AnimalMemoryDB")]

    VIEW -- "Binding + Command" --> VM
    VM --> DV
    VM --> DL
    VM --> GD
    DL2 --> DB
```

### 4.2. Quy tắc phụ thuộc

- **Một chiều:** `View` → `ViewModel` → `DichVu` / `DuLieu`; không có chiều ngược lại.
- **View không chạm SQL:** giao diện chỉ `Binding` và `Command`, mọi truy vấn nằm ở `DuLieu`.
- **Một DataContext:** `MainWindow` tạo một `TroChoiViewModel`; cả 7 `UserControl` kế thừa `DataContext` này.
- **Điều hướng bằng trạng thái:** bảy cờ `LaManHinhTrangChu/Choi/KetQua/LichSu/BangXepHang/ThongKe/CaiDat` quyết định màn hình nào hiện.
- **Dịch vụ thuần:** `TaoBanChoi`, `TinhDiem` không biết gì về XAML, SQL hay `Random` toàn cục.
- **SQL tham số hóa:** mọi truy vấn dùng `SqlParameter`, không nối chuỗi.

### 4.3. Điều hướng giữa các màn hình

```mermaid
stateDiagram-v2
    [*] --> TrangChu
    TrangChu --> TroChoi: Bắt đầu ván
    TrangChu --> LichSu: Lịch sử chơi
    TrangChu --> BangXepHang: Xếp hạng
    TrangChu --> ThongKe: Thống kê
    TrangChu --> CaiDat: Cài đặt
    TroChoi --> TamDung: Tạm dừng
    TamDung --> TroChoi: Tiếp tục
    TroChoi --> KetQua: Ghép đủ cặp
    KetQua --> TroChoi: Chơi lại
    KetQua --> TrangChu: Về trang chủ
    LichSu --> TrangChu: Quay lại
    BangXepHang --> TrangChu: Quay lại
    ThongKe --> TrangChu: Quay lại
    CaiDat --> TrangChu: Quay lại
```

---

## 5. Cài đặt và chạy

### 5.1. Chuẩn bị cơ sở dữ liệu

1. Mở SSMS, kết nối instance `DESKTOP-SKT1RPK\SQLEXPRESS` bằng **Windows Authentication**.
2. Mở tệp `CoSoDuLieu\CoSoDuLieu.sql` và bấm **Execute**.
3. Script tự kiểm tra trước khi tạo: database `AnimalMemoryDB` chỉ được tạo khi chưa tồn tại, bảng `dbo.KetQuaChoi` chỉ được tạo khi chưa tồn tại, và cột `KichThuocBan` được bổ sung nếu bảng cũ còn thiếu.

> ℹ️ Script **không xóa dữ liệu** và chạy lại nhiều lần vẫn an toàn. Cuối script có sẵn câu `SELECT TOP (50) ... ORDER BY NgayChoi DESC` để xem nhanh dữ liệu.

### 5.2. Cấu hình chuỗi kết nối

Mở `appsettings.json` ở thư mục gốc dự án:

```json
{
  "ConnectionStrings": {
    "AnimalMemoryDB": "Server=DESKTOP-SKT1RPK\\SQLEXPRESS;Database=AnimalMemoryDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;"
  }
}
```

- **`Server`**: tên instance SQL Server; đổi máy thì phải sửa giá trị này.
- **`Database`**: tên database, tương ứng với `AnimalMemoryDB` trong script SQL.
- **`Integrated Security=True`**: đăng nhập bằng tài khoản Windows, không cần mật khẩu.
- **`TrustServerCertificate=True`**: bỏ qua kiểm tra chứng chỉ khi kết nối cục bộ.
- **`Connect Timeout=5`**: chờ tối đa 5 giây, giúp báo lỗi nhanh khi SQL Server không chạy.

> ⚠️ JSON dùng **hai** dấu `\` để biểu diễn **một** dấu `\` trong tên instance. Ghi `DESKTOP-SKT1RPK\SQLEXPRESS` sẽ làm tệp JSON không hợp lệ.

Tệp này được đánh dấu `CopyToOutputDirectory` trong `TroChoiLatHinh.csproj`, nên `KetNoiDuLieu` luôn đọc bản sao nằm cạnh file `.exe` trong thư mục build.

### 5.3. Build và chạy

1. Mở `TroChoiLatHinh.sln` (hoặc `TroChoiLatHinh.slnx`) bằng Visual Studio.
2. Chờ **Restore NuGet** hoàn tất (gói duy nhất: `Microsoft.Data.SqlClient` 6.1.3).
3. Chọn **Build → Rebuild Solution**.
4. Nhấn **F5** để chạy.

Hoặc dùng dòng lệnh:

```powershell
dotnet restore .\TroChoiLatHinh.csproj
dotnet build .\TroChoiLatHinh.csproj -c Debug
dotnet run --project .\TroChoiLatHinh.csproj
```

### 5.4. Kiểm tra nhanh sau khi chạy

1. Chơi một ván 2×2 → hiện màn hình kết quả, thông báo lưu thành công.
2. Mở Lịch sử chơi → ván vừa chơi nằm ở đầu danh sách.
3. Mở Xếp hạng, Thống kê → số liệu khớp với ván vừa chơi.
4. Chạy `SELECT * FROM AnimalMemoryDB.dbo.KetQuaChoi` → thấy đúng bản ghi tương ứng.

---

## 6. Cách chơi

### 6.1. Mục tiêu

Mỗi ván là một bàn thẻ úp. Người chơi lật hai thẻ mỗi lượt; nếu hai thẻ cùng một con vật thì cặp đó được giữ nguyên mặt ngửa. Ghép hết số cặp của bàn để thắng — càng ít lượt lật, càng ít thời gian và càng ít gợi ý thì điểm càng cao.

### 6.2. Thao tác

- **Bắt đầu:** nhập tên, chọn chế độ, bấm **Bắt đầu** → bàn thẻ được chia ngẫu nhiên, đồng hồ chạy.
- **Lật thẻ:** bấm vào thẻ úp → thẻ lật mở trong 220 ms, tính 1 lượt khi mở thẻ thứ hai.
- **Ghép đúng:** hai thẻ cùng con vật → viền xanh, thẻ nhún 109% → 100%, cặp được giữ.
- **Ghép sai:** hai thẻ khác con vật → viền đỏ, rung ngang, sau **800 ms** tự úp lại.
- **Tạm dừng / Tiếp tục:** nút **Tạm dừng** rồi **Tiếp tục** → che bàn, dừng đồng hồ; tiếp tục giữ nguyên mọi trạng thái.
- **Gợi ý:** nút **Gợi ý** khi đang giữa hai lượt → mở sẵn một cặp chưa ghép trong **1200 ms**, viền vàng, trừ 50 điểm.
- **Chơi lại:** nút **Chơi lại** → chia ván mới cùng chế độ, đặt lại đồng hồ, lượt và 3 gợi ý.
- **Về trang chủ:** nút **Về trang chủ** → hủy bộ hẹn giờ và gợi ý đang chờ của ván hiện tại.

> ℹ️ Ô trang trí ở bàn lẻ hiện dấu chân 🐾 và **không** lật được, không bị chọn làm gợi ý.

### 6.3. Năm chế độ

- **2×2:** 4 ô, 2 cặp, 4 thẻ chơi, không có ô trang trí.
- **3×3:** 9 ô, 4 cặp, 8 thẻ chơi, có ô trang trí ở chính giữa.
- **4×4:** 16 ô, 8 cặp, 16 thẻ chơi, không có ô trang trí.
- **5×5:** 25 ô, 12 cặp, 24 thẻ chơi, có ô trang trí ở chính giữa.
- **6×6:** 36 ô, 18 cặp, 36 thẻ chơi, không có ô trang trí.

Số cặp luôn bằng `n² / 2`, riêng bàn lẻ dành đúng một ô ở tâm bàn làm ô trang trí. Bộ ảnh trong `TaiNguyen\HinhAnh` có 18 con vật, vừa đủ cho bàn 6×6.

### 6.4. Vòng lặp một ván chơi

```mermaid
flowchart TD
    A[Bắt đầu ván] --> B[Tạo bàn: chọn cặp, xáo Fisher-Yates, thêm ô trang trí nếu bàn lẻ]
    B --> C[Lật thẻ thứ nhất]
    C --> D[Lật thẻ thứ hai]
    D --> E{Cùng MaCap?}
    E -- Đúng --> F[Đánh dấu DaGhep, viền xanh, nhún]
    F --> G{Đã đủ số cặp?}
    G -- Chưa --> C
    G -- Rồi --> H[Chốt điểm và thời gian]
    H --> I[Chờ 520 ms nếu bật chuyển động]
    I --> J[Hiện KetQuaView và pháo giấy]
    J --> K[INSERT kết quả bất đồng bộ]
    E -- Sai --> L[Bật GhepSai: viền đỏ, rung]
    L --> M[Chờ 800 ms]
    M --> N[Úp lại hai thẻ]
    N --> C
```

### 6.5. Cách tính điểm

```text
Điểm = Max(0, 1000 − 10 × số lượt lật − 2 × số giây chơi − 50 × số gợi ý đã dùng)
```

Ví dụ: 24 lượt lật, 95 giây, dùng 1 gợi ý → `1000 − 240 − 190 − 50 = 520` điểm.

- **Số lượt lật:** −10 điểm/lượt. Mỗi lượt tính khi mở thẻ thứ hai.
- **Thời gian chơi:** −2 điểm/giây. Chỉ tính thời gian đang chơi, thời gian tạm dừng không tính.
- **Gợi ý:** −50 điểm/lần. Tối đa 3 lần mỗi ván.
- **Sàn điểm:** 0. Không bao giờ âm điểm.

Công thức nằm trong `DichVu\TinhDiem.cs` và được dùng chung cho cả màn hình chơi, màn hình kết quả và dữ liệu ghi xuống SQL.

### 6.6. Gợi ý, tạm dừng và chiến thắng

- **Gợi ý**: chỉ dùng được khi đang giữa hai lượt (không có thẻ nào đang chờ úp). Hệ thống chọn ngẫu nhiên một cặp chưa ghép, mở cả hai thẻ 1200 ms (cộng thêm 220 ms nếu bật hiệu ứng úp) rồi tự úp lại; trong thời gian đó việc lật thẻ bị khóa. Gợi ý **không** tự ghép cặp, **không** tăng số lượt, và thời gian xem gợi ý vẫn tính vào thời gian chơi.
- **Tạm dừng**: che toàn bộ bàn để không nhìn thấy thẻ. Bộ đếm thời gian hoạt động dừng lại, các hạn chờ (úp sai 800 ms, gợi ý 1200 ms) cũng dừng theo, nên tiếp tục là chạy đúng phần thời gian còn lại. Nhạc nền vẫn phát theo cài đặt.
- **Chiến thắng**: thời gian và điểm được chốt **trước** khi chạy hiệu ứng, sau đó khóa nút chơi lại / về trang chủ, chờ 520 ms cho lá cuối lật xong (bỏ qua nếu tắt chuyển động), mở màn hình kết quả với cúp nhún và 36 mảnh pháo giấy tự mờ dần, đồng thời ghi kết quả xuống SQL Server theo cách bất đồng bộ.

---

## 7. Dữ liệu và cơ sở dữ liệu

### 7.1. Bảng `dbo.KetQuaChoi`

```mermaid
erDiagram
    KetQuaChoi {
        int MaKetQua PK
        nvarchar TenNguoiChoi
        int KichThuocBan
        int SoLuotLat
        int ThoiGianChoi
        int SoCapTimDuoc
        int DiemSo
        datetime2 NgayChoi
    }
```

- **`MaKetQua`** — `INT IDENTITY(1,1)`: khóa chính, tự tăng.
- **`TenNguoiChoi`** — `NVARCHAR(50) NOT NULL`: tên người chơi nhập ở trang chủ.
- **`KichThuocBan`** — `INT NOT NULL`: chế độ chơi 2, 3, 4, 5 hoặc 6.
- **`SoLuotLat`** — `INT NOT NULL`: số lượt lật hai thẻ trong ván.
- **`ThoiGianChoi`** — `INT NOT NULL`: thời gian chơi thực tế, tính bằng giây.
- **`SoCapTimDuoc`** — `INT NOT NULL`: số cặp đã ghép được.
- **`DiemSo`** — `INT NOT NULL`: điểm cuối cùng đã trừ điểm gợi ý.
- **`NgayChoi`** — `DATETIME2 NOT NULL`: thời điểm hoàn thành ván.

### 7.2. Bốn thao tác dữ liệu chính

**Ghi kết quả khi thắng** — `KhoKetQua.LuuKetQuaAsync`:

```sql
INSERT INTO dbo.KetQuaChoi
    (TenNguoiChoi, KichThuocBan, SoLuotLat,
     ThoiGianChoi, SoCapTimDuoc, DiemSo, NgayChoi)
VALUES
    (@TenNguoiChoi, @KichThuocBan, @SoLuotLat,
     @ThoiGianChoi, @SoCapTimDuoc, @DiemSo, @NgayChoi);
```

**Lịch sử có tìm kiếm và lọc** — lọc trên toàn bảng rồi mới lấy 50 dòng:

```sql
SELECT TOP (50) MaKetQua, TenNguoiChoi, KichThuocBan, SoLuotLat,
       ThoiGianChoi, SoCapTimDuoc, DiemSo, NgayChoi
FROM dbo.KetQuaChoi
WHERE (@TuKhoa = N'' OR CHARINDEX(@TuKhoa, TenNguoiChoi) > 0)
  AND (@KichThuocBan = 0 OR KichThuocBan = @KichThuocBan)
ORDER BY NgayChoi DESC, MaKetQua DESC;
```

`CHARINDEX` tìm chuỗi con theo collation của database nên `%` và `_` được hiểu theo nghĩa đen; từ khóa được `Trim()`, giới hạn 50 ký tự, còn `KichThuocBan = 0` nghĩa là "tất cả chế độ".

**Bảng xếp hạng Top 10 của một chế độ**:

```sql
SELECT TOP (10) MaKetQua, TenNguoiChoi, KichThuocBan, SoLuotLat,
       ThoiGianChoi, SoCapTimDuoc, DiemSo, NgayChoi
FROM dbo.KetQuaChoi
WHERE KichThuocBan = @KichThuocBan
ORDER BY DiemSo DESC, ThoiGianChoi ASC, SoLuotLat ASC, MaKetQua ASC;
```

Điểm cao trước, cùng điểm thì thời gian ít hơn thắng, tiếp theo là ít lượt lật hơn; `MaKetQua` là tiêu chí cuối để thứ tự luôn ổn định. Mỗi ván là một dòng riêng, không gộp theo tên người chơi.

**Thống kê theo chế độ** — luôn trả đủ 5 chế độ, kể cả chế độ chưa chơi:

```sql
SELECT c.KichThuocBan, COUNT_BIG(k.MaKetQua) AS SoVanChoi,
       COALESCE(SUM(CAST(k.DiemSo AS BIGINT)), 0) AS TongDiem,
       COALESCE(SUM(CAST(k.ThoiGianChoi AS BIGINT)), 0) AS TongThoiGian,
       MAX(k.DiemSo) AS DiemCaoNhat
FROM (VALUES (2), (3), (4), (5), (6)) AS c(KichThuocBan)
LEFT JOIN dbo.KetQuaChoi AS k ON k.KichThuocBan = c.KichThuocBan
GROUP BY c.KichThuocBan
ORDER BY c.KichThuocBan;
```

Điểm trung bình và thời gian trung bình trên màn hình thống kê được tính bằng **tổng chia tổng số ván**, không phải trung bình của các trung bình nhóm.

Ngoài ra màn hình Lịch sử còn cho **sửa tên** (`UPDATE` chỉ đổi `TenNguoiChoi`) và **xóa** một dòng (`DELETE` theo `MaKetQua`), cả hai đều yêu cầu chọn dòng trước.

### 7.3. Luồng ghi kết quả

Sơ đồ dưới đây chia luồng thành 4 giai đoạn, từ lúc người chơi lật thẻ cuối cùng đến khi thông báo lưu hiện lên:

```mermaid
flowchart LR
    subgraph S1["1️⃣ Người chơi"]
        direction TB
        A1(["👆 Bấm thẻ cuối cùng"])
        A2["TroChoiView<br/>LatLaBaiCommand"]
        A1 --> A2
    end

    subgraph S2["2️⃣ ViewModel"]
        direction TB
        B1["Ghép đủ cặp"]
        B2["Chốt điểm + thời gian"]
        B3["LaManHinhKetQua = true"]
        B4["Gọi LuuKetQuaAsync"]
        B1 --> B2 --> B3
        B2 --> B4
    end

    subgraph S3["3️⃣ Tầng dữ liệu"]
        direction TB
        C1["KhoKetQua<br/>tạo SqlParameter"]
        C2["KetNoiDuLieu<br/>OpenAsync"]
        C3["ExecuteNonQueryAsync<br/>INSERT"]
        C1 --> C2 --> C3
    end

    DB[("🗄️ SQL Server<br/>dbo.KetQuaChoi")]

    subgraph S4["4️⃣ Phản hồi"]
        direction TB
        D1["Task hoàn tất"]
        D2["Cập nhật thông báo lưu"]
        D3(["✅ Người chơi thấy kết quả"])
        D1 --> D2 --> D3
    end

    A2 --> B1
    B4 --> C1
    C3 --> DB
    DB -- "thành công" --> D1
    B3 -. "hiện ngay, không chờ SQL" .-> D3
```

Điểm cần nhớ của luồng này:

- **Hiện kết quả trước, lưu sau:** màn hình kết quả bật ngay khi ván kết thúc, việc `INSERT` chạy song song nên giao diện không bị treo.
- **Chốt trước khi ghi:** điểm và thời gian được tính xong ở ViewModel rồi mới truyền xuống `KhoKetQua`.
- **Bất đồng bộ hoàn toàn:** dùng `OpenAsync`, `ExecuteReaderAsync`, `ExecuteNonQueryAsync`.
- **Khóa nút khi đang lưu:** các nút có thể gây xung đột tự khóa qua điều kiện `CanExecute`.

Luồng khi lưu thất bại:

```mermaid
flowchart LR
    X1["INSERT"] --> X2{"Thành công?"}
    X2 -- "Có" --> X3(["✅ Thông báo: đã lưu kết quả"])
    X2 -- "Không" --> X4["try/catch trong LenhBatDongBo"]
    X4 --> X5(["⚠️ Thông báo lỗi, ứng dụng vẫn chạy"])
```

---

## 8. Cách viết code (tóm tắt)

**1. View chỉ Binding, không giữ logic.** Nút bấm trỏ thẳng vào lệnh của ViewModel:

```xml
<Button Content="Bắt đầu"
        Command="{Binding BatDauCommand}" />
```

**2. `ViewModelBase` chuẩn hóa thông báo thay đổi.** Chỉ cần `SetProperty` là giao diện tự cập nhật:

```csharp
public string TenNguoiChoi
{
    get => _tenNguoiChoi;
    set
    {
        if (SetProperty(ref _tenNguoiChoi, value))
            BatDauCommand.CapNhatTrangThai();
    }
}
```

**3. Lệnh bất đồng bộ có sẵn "phanh".** `LenhBatDongBo` nhận một `Func<object?, Task>`, một hàm báo lỗi và điều kiện chạy; cờ `_dangChay` chặn bấm lặp, `try/catch` bắt mọi ngoại lỗi:

```csharp
XemLichSuCommand = new LenhBatDongBo(
    _ => XemLichSuAsync(),
    BaoLoiLenh,
    _ => !DangTaiLichSu && !DangLuuKetQua);
```

**4. SQL tham số hóa + `async/await`.** Không nối chuỗi, không `.Result`, dùng `SqlDbType` tường minh:

```csharp
using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
await ketNoi.OpenAsync();
using SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi);
lenh.Parameters.Add("@TenNguoiChoi", SqlDbType.NVarChar, 50)
    .Value = ketQua.TenNguoiChoi;
await lenh.ExecuteNonQueryAsync();
```

**5. Đồng hồ tách khỏi giao diện.** `Stopwatch` đo thời gian chơi thật, `DispatcherTimer` chỉ làm nhiệm vụ vẽ lại; hạn chờ được so với `_thoiGianHoatDong.Elapsed` nên tạm dừng là dừng cả đồng hồ lẫn hạn chờ, tiếp tục là chạy đúng phần còn lại.

**6. Hiệu ứng đặt trong XAML.** `ControlTemplate` của thẻ chứa hai mặt, `ScaleTransform` tâm ở giữa, `Storyboard` + `DoubleAnimationUsingKeyFrames` cho cú lật 220 ms; `DataTrigger` theo `DaLat`, `DaGhep`, `GhepSai`, `DangGoiY` quyết định hiệu ứng nào chạy. Toàn bộ nằm trong `TaiNguyen\MauGiaoDien.xaml`, không cần thư viện animation ngoài.

---

## 9. Cài đặt trò chơi

Tệp cấu hình: `%LOCALAPPDATA%\TroChoiLatHinh\caidat.json` (lưu riêng theo tài khoản Windows, không ảnh hưởng chuỗi kết nối SQL).

- **`GiaoDienToi`** — mặc định `false`: bật giao diện tối.
- **`BatNhacNen`** — mặc định `true`: bật nhạc nền.
- **`AmLuongNhacNen`** — mặc định `40`: âm lượng nhạc nền, 0–100.
- **`BatAmThanh`** — mặc định `true`: bật hiệu ứng âm thanh.
- **`AmLuongHieuUng`** — mặc định `60`: âm lượng hiệu ứng, 0–100.
- **`BatHieuUngChuyenDong`** — mặc định `true`: bật animation lật, rung, nhún, pháo giấy.

Lưu ý:

- Nhấn **Lưu** ở màn hình Cài đặt hoặc đóng ứng dụng để ghi tệp; việc ghi dùng tệp tạm `.tmp` rồi `File.Move(overwrite: true)` để tránh hỏng dữ liệu giữa chừng.
- Tệp thiếu hoặc hỏng JSON → dùng giá trị mặc định, không báo lỗi khó hiểu.
- **Khôi phục mặc định** áp dụng ngay vào giao diện; nhấn **Lưu** nếu muốn ghi xuống tệp.
- Tắt chuyển động sẽ bỏ animation nhưng **giữ** màu viền đúng/sai/gợi ý và không đổi luật chơi, cách tính điểm hay thời gian chờ úp sai 800 ms.

---

## 10. Xử lý sự cố

**Không kết nối được SQL Server**
- Nguyên nhân thường gặp: instance sai tên, dịch vụ chưa chạy, dùng SQL Authentication.
- Cách khắc phục: kiểm tra `Server=` trong `appsettings.json`, bật dịch vụ SQL Server, dùng Windows Authentication.

**`InvalidOperationException` báo chưa cấu hình `AnimalMemoryDB`**
- Nguyên nhân thường gặp: thiếu tệp `appsettings.json` cạnh file `.exe`.
- Cách khắc phục: rebuild để tệp được copy, kiểm tra `CopyToOutputDirectory` trong `.csproj`.

**`Invalid object name 'dbo.KetQuaChoi'`**
- Nguyên nhân thường gặp: chưa chạy script hoặc chạy nhầm instance.
- Cách khắc phục: mở đúng instance, Execute `CoSoDuLieu\CoSoDuLieu.sql`.

**`XamlParseException` ngay khi khởi động**
- Nguyên nhân thường gặp: lỗi tài nguyên, `Style` hoặc `DataTemplate`.
- Cách khắc phục: nhấn **Continue** khi VS dừng ở ngoại lệ; chi tiết được ghi ra `%TEMP%\TroChoiLatHinh_XamlError.txt`.

**Build lỗi vì không ghi được `.exe`**
- Nguyên nhân thường gặp: ứng dụng cũ vẫn đang chạy và khóa tệp.
- Cách khắc phục: đóng ứng dụng rồi **Rebuild Solution**.

**Thẻ hiện tên động vật thay vì ảnh**
- Nguyên nhân thường gặp: thiếu ảnh hoặc sai tên trong `TenDongVat`.
- Cách khắc phục: kiểm tra `TaiNguyen\HinhAnh` và khai báo `Resource` trong `.csproj`.

**Không có âm thanh**
- Nguyên nhân thường gặp: tệp MP3/WAV không được copy, âm lượng bằng 0, kênh bị tắt.
- Cách khắc phục: kiểm tra `TaiNguyen\AmThanh`, mở Cài đặt và tăng âm lượng.

**Lịch sử hoặc thống kê trống**
- Nguyên nhân thường gặp: chưa có ván nào được lưu, hoặc bộ lọc quá hẹp.
- Cách khắc phục: chơi xong một ván, bấm **Bỏ lọc** / **Làm mới**.

**Sửa tên xong dòng biến mất**
- Nguyên nhân thường gặp: tên mới không còn khớp bộ lọc đang áp dụng.
- Cách khắc phục: bấm **Bỏ lọc** để xem lại toàn bộ danh sách.

---

## 11. Ghi chú

- MVVM, `ICommand`, hiệu ứng, biểu đồ cột đều được viết tay trong đồ án; chỉ có một gói NuGet là `Microsoft.Data.SqlClient`.
- Biểu đồ thống kê dùng `ItemsControl` + `DataTemplate` + `UniformGrid`, chiều cao cột `Border` được `Binding` theo số ván — không cần thư viện chart.
- Bàn chơi dùng `Grid` / `UniformGrid`, cửa sổ co giãn được (tối thiểu 850×600), các màn hình dữ liệu có thanh cuộn khi thiếu chỗ.
- SQL chỉ lưu **điểm cuối cùng**; số gợi ý đã dùng không có cột riêng, nên các thành tích cũ không bị tính lại khi công thức thay đổi.
- Giao diện sáng/tối đổi qua `DynamicResource`, nhờ vậy không phải nhân đôi style cho từng màn hình.
