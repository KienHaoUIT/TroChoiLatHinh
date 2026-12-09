ANIMAL MEMORY GAME – BƯỚC 6 (bao gồm bước 1 đến 5)
WPF .NET 10, SQL Server, MVVM

1. Giải nén ZIP vào thư mục riêng; mở TroChoiLatHinh.slnx hoặc .csproj.
2. Trong SSMS, kết nối DESKTOP-SKT1RPK\SQLEXPRESS bằng Windows Authentication.
3. Mở CoSoDuLieu/CoSoDuLieu.sql, Execute. Script không xóa dữ liệu cũ.
4. Nếu đổi máy, sửa ConnectionStrings/AnimalMemoryDB trong appsettings.json (JSON dùng hai dấu \ cho một dấu \ trong tên instance).
5. Restore NuGet, Build > Rebuild Solution, F5.
6. Chơi 2×2, kiểm tra thông báo lưu thành công; mở Lịch sử chơi và chạy SELECT * FROM AnimalMemoryDB.dbo.KetQuaChoi trong SSMS.
7. Kiểm tra cả 5 bàn: 2×2 (2 cặp), 3×3 (4 cặp + ô trang trí), 4×4 (8 cặp), 5×5 (12 cặp + ô trang trí), 6×6 (18 cặp).

Đã thay rabbit bằng dinosaur có sẵn trong tài nguyên; giữ nguyên giao diện và cách tính điểm.
Môi trường cần Windows, SDK .NET 10, Visual Studio hỗ trợ WPF và SQL Server Express. Chưa chạy thử WPF/SQL Server trực tiếp trên máy Windows.

CRUD VÀ SQL BẤT ĐỒNG BỘ
- Hoàn thành ván chơi để INSERT; Lịch sử chơi để SELECT.
- Chọn dòng lịch sử, nhập tên khác, bấm Lưu tên để UPDATE.
- Chọn dòng, bấm Xóa kết quả, xác nhận Yes để DELETE.
- Làm mới để tải lại tối đa 50 bản ghi gần nhất theo bộ lọc đã áp dụng.
- Không cho sửa điểm, thời gian hay số lượt chơi.
- Tất cả thao tác SQL sử dụng OpenAsync/Execute...Async; khóa các thao tác xung đột khi đang truy vấn.
- Không cần tạo thêm bảng hay chạy ALTER nếu đã tạo database ở bước 1.

BƯỚC 3 – TÌM KIẾM VÀ LỌC LỊCH SỬ
- Nhập một phần tên người chơi, chọn Tất cả chế độ hoặc 2×2 đến 6×6, bấm Tìm kiếm (hoặc Enter trong ô tên).
- Có thể kết hợp cả hai điều kiện; SQL lọc toàn bộ bảng rồi mới lấy TOP 50, không chỉ lọc 50 dòng đã tải.
- Bỏ lọc để trở về danh sách 50 kết quả gần nhất. Làm mới, sửa tên và xóa giữ bộ lọc đã áp dụng thành công.
- Nếu sửa tên làm kết quả không còn khớp bộ lọc, dòng sẽ biến mất khỏi danh sách; dùng Bỏ lọc để xem lại.
- Tìm chuỗi con bằng CHARINDEX và tham số NVARCHAR; ký tự % và _ được tìm theo nghĩa đen. Phân biệt hoa/thường và dấu phụ thuộc collation của database.
- Khi không có kết quả, bảng rỗng và có thông báo. Khi truy vấn lỗi, giữ danh sách và mô tả bộ lọc cũ, mở lại thao tác sau khi truy vấn kết thúc.
- Không cần chạy thêm SQL hoặc cài thêm NuGet. Dùng database AnimalMemoryDB hiện có.
- Kiểm thử: tên đầy đủ, tên một phần, tên tiếng Việt, tên không tồn tại, từng chế độ, kết hợp 2 điều kiện, Bỏ lọc, Làm mới, CRUD khi đang lọc, ngắt SQL và thử tải lại.

BƯỚC 4 – BẢNG XẾP HẠNG
- Từ trang chủ, chọn Xếp hạng; mặc định tải chế độ đang chọn trên trang chủ.
- Chọn 2×2 đến 6×6 để tự động tải Top 10 của chế độ đó. Làm mới để tải dữ liệu mới nhất; Quay lại về trang chủ.
- Xếp hạng từng ván đã lưu, không gộp các ván của cùng tên. Điểm cao trước, thời gian ít trước, lượt lật ít trước, MaKetQua nhỏ trước nếu vẫn hòa.
- Ba dòng đầu có màu vàng, bạc, đồng. Không cho sắp xếp lại các cột để tránh thay đổi thứ tự hiển thị hạng.
- SELECT TOP (10) trên toàn bộ bảng KetQuaChoi, tham số KichThuocBan, đọc bất đồng bộ. Không dùng dữ liệu giả hoặc chỉ lấy từ 50 dòng lịch sử.
- Khi đang tải: khóa đổi chế độ/làm mới/quay lại, hiển thị tiến trình. Khi lỗi: bảng rỗng và thông báo, có thể thử Làm mới.
- Sửa tên/xóa trong Lịch sử sẽ phản ánh vào bảng xếp hạng khi mở lại hoặc làm mới. Không cần bảng SQL, ALTER hoặc NuGet mới.
- Kiểm thử: chế độ không có dữ liệu, dưới 10 ván, hơn 10 ván, bằng điểm khác thời gian, bằng điểm/thời gian khác lượt, hòa toàn bộ, đổi chế độ, làm mới sau CRUD, lỗi SQL.

BƯỚC 5 – THỐNG KÊ VÀ BIỂU ĐỒ
- Từ trang chủ, bấm Thống kê. Bốn chỉ số: tổng số ván, điểm cao nhất, điểm trung bình, thời gian trung bình (giây).
- Biểu đồ cột đứng theo số ván của từng chế độ, có số ván thực trên cột và bảng chi tiết năm chế độ. Dùng ItemsControl, DataTemplate, UniformGrid và Binding chiều cao Border, không cài thư viện biểu đồ.
- SQL GROUP BY trên toàn bộ KetQuaChoi, LEFT JOIN danh sách 5 chế độ để hiện cả chế độ chưa chơi. COUNT_BIG, SUM BIGINT, MAX. Chỉ tính bản ghi thuộc 5 chế độ hợp lệ 2–6.
- Điểm/thời gian trung bình chung = tổng điểm/thời gian chia tổng số ván, không phải trung bình của các trung bình nhóm. Dấu — khi không có dữ liệu để tính.
- Làm mới để tải lại sau khi thêm/xóa kết quả. Đang tải thì khóa Làm mới và Quay lại, khi lỗi không hiển thị số liệu cũ hoặc số giả; thông báo để thử lại.
- Không cần thêm bảng, chạy ALTER hay cài NuGet mới.
- Kiểm thử: database rỗng, chỉ có một chế độ, nhiều chế độ, số ván không đều, hơn 50 kết quả, thêm/xóa rồi làm mới, ngắt SQL rồi kết nối lại.

BƯỚC 6 – ANIMATION LẬT THẺ
- Tất cả 5 bàn dùng chung mẫu NutLaBai: ControlTemplate chứa hai mặt, ScaleTransform có tâm ở giữa, Storyboard và DoubleAnimationUsingKeyFrames.
- Lật mở và úp lại trong 220 ms: thu ngang về 6% trong 110 ms, đổi mặt bằng DiscreteDoubleKeyFrame, mở về 100% trong 110 ms. FillBehavior=Stop trả về giá trị theo Binding; không đổi kích thước ô hay vùng bấm.
- DataTrigger DaLat điều khiển hiệu ứng; DaGhep giữ mặt ngửa xanh; ô dấu chân ở bàn lẻ không lật. Giữ ảnh và màu sắc gốc, có chữ thay thế khi thiếu ảnh.
- Giữ nguyên quy tắc ghép cặp, hẹn giờ úp sai 800 ms, điểm và số lượt. Khi thắng, chốt thời gian/điểm trước, khóa chơi lại/về trang chủ, chờ 240 ms cho lá cuối lật xong rồi hiện kết quả và lưu SQL bất đồng bộ.
- Không thêm NuGet, SQL hay tài nguyên ảnh/nhạc. Kiểm thử: lật mở, ghép sai tự úp, ghép đúng giữ xanh, bấm nhanh nhiều lá, chơi lại khi đang chơi, ô trang trí bàn lẻ, cặp cuối cùng, cả 5 chế độ, lưu và mở các màn hình dữ liệu.
- Chưa biên dịch/kiểm thử trên Windows; cần Rebuild Solution và F5 trên máy thật.

BƯỚC 7 – PHẢN HỒI GHÉP CẶP VÀ CHIẾN THẮNG
- Ghép đúng: viền xanh, nhún 109% rồi về 100% trong 480 ms, giữ trạng thái đã ghép. Ghép sai: bật GhepSai cho đúng hai thẻ, viền đỏ và rung ngang từ 220 đến 660 ms; xóa trạng thái trước khi úp ở mốc 800 ms.
- Các transform rung/nhún/lật độc lập trong ControlTemplate; ô dấu chân không nhận hiệu ứng. Không đổi thuật toán, số lượt, điểm hoặc thời gian chờ ghép sai.
- Khi thắng: chốt điểm/giờ như trước rồi đợi 520 ms cho hiệu ứng cuối, mở kết quả với cúp nhún và 36 mảnh pháo giấy tự mờ sau khoảng 2,3 giây; Canvas không chặn chuột. Pháo giấy phát một lần mỗi lần vào kết quả.
- Sáu màn hình có fade-in 250 ms. Phần trình diễn nằm trong XAML và lớp GiaoDien/PhaoGiay.cs, không truy cập SQL hoặc thay đổi logic game.
- Không thêm NuGet hay SQL. Kiểm thử: ghép đúng/sai liên tiếp, bấm nhanh, bàn lẻ, thắng và chơi lại nhiều lần, đổi màn hình, quay lại khi chờ ghép sai, kiểm tra lưu kết quả và các màn hình dữ liệu.
- Chưa biên dịch hoặc chạy WPF trên Windows. Rebuild Solution và F5 để kiểm thử thực tế.


BƯỚC 8 – CÀI ĐẶT ÂM THANH VÀ CHUYỂN ĐỘNG
- Từ trang chủ chọn Cài đặt. Bật/tắt nhạc nền và âm thanh ghép cặp độc lập, mỗi kênh có Slider 0–100%; Nghe thử phát âm ghép đúng. Mặc định nhạc 40%, âm hiệu ứng 60%, cả hai bật.
- Giữ nguyên 3 MP3 gốc; thêm 3 WAV âm ngắn tự tổng hợp (không lấy từ nhạc có bản quyền) trong TaiNguyen/AmThanh/HieuUng, tách khỏi danh sách nhạc ngẫu nhiên. Ghép đúng (trừ cặp cuối), ghép sai, chiến thắng dùng kênh MediaPlayer riêng.
- Tắt chuyển động bỏ animation lật, rung, nhún, cúp, pháo giấy và fade-in; màu/ảnh đúng sai vẫn giữ. Khi thắng bỏ khoảng chờ 520 ms nếu tắt chuyển động; cách tính điểm, thời gian và chờ úp sai 800 ms không đổi.
- Lưu và quay lại hoặc đóng ứng dụng để lưu cấu hình JSON vào %LOCALAPPDATA%/TroChoiLatHinh/caidat.json. Nếu thiếu/hỏng file, dùng mặc định. Lỗi lưu được thông báo trên màn hình cài đặt khi nhấn Lưu. Khôi phục mặc định áp dụng ngay; nhấn Lưu để ghi file.
- Cài đặt mở từ trang chủ, không làm thay đổi ván đang chơi. Không cần SQL hay NuGet mới. Giữ toàn bộ tính năng bước 1–7.
- Kiểm thử: âm lượng thay đổi ngay, tắt/bật từng kênh, âm lượng 0, nghe thử, ghép đúng/sai và thắng, tắt chuyển động và kiểm tra màu, khôi phục, lưu, thoát và mở lại, thử nút X, thử cả năm bàn, CRUD/xếp hạng/thống kê.
- Chưa biên dịch/chạy trên Windows; Rebuild Solution và F5 để kiểm tra.


BƯỚC 9 – TẠM DỪNG, TIẾP TỤC VÀ GỢI Ý
- Trong màn hình chơi, bấm Tạm dừng để che toàn bộ bàn và dừng đồng hồ. Tiếp tục giữ nguyên vị trí/thẻ/lượt, kể cả khi đang mở một thẻ, đang chờ úp sai hoặc đang xem gợi ý. Nhạc nền vẫn phát theo cài đặt bước 8.
- Stopwatch đo thời gian hoạt động (giữ phần lẻ giây qua các lần dừng), DispatcherTimer cập nhật giao diện. Các hạn úp sai và gợi ý đo theo cùng đồng hồ, dừng và tiếp tục đúng phần thời gian còn lại. Khi thắng, chốt thời gian trước hiệu ứng và ghi SQL.
- Gợi ý chỉ dùng giữa hai lượt, chọn ngẫu nhiên một cặp chưa ghép và mở cả hai trong 1,2 giây, viền vàng, tự úp; khóa lật thẻ trong thời gian gợi ý và thêm 220 ms nếu có animation úp. Không tự ghép, không tăng số lượt/cặp; không chọn ô dấu chân. Tối đa 3 lần/ván, trừ 50 điểm mỗi lần. Thời gian xem gợi ý vẫn tính vào thời gian chơi; nếu tạm dừng sẽ không nhìn thấy thẻ.
- Điểm cuối = Max(0, 1000 - 10 * số lượt - 2 * số giây chơi - 50 * số gợi ý đã dùng). Màn hình chơi hiện số gợi ý còn lại và điểm trừ; màn hình kết quả hiện số đã dùng và tổng điểm trừ. SQL vẫn lưu điểm cuối, không lưu riêng số gợi ý; thành tích cũ không tính lại.
- Chơi lại/về trang chủ/đóng ứng dụng dừng bộ hẹn giờ và hủy gợi ý của ván cũ. Ván mới có 3 gợi ý. Không thay đổi cấu trúc database, không cần thêm NuGet. Giữ nguyên các tính năng bước 1–8.
- Kiểm thử trên Windows: tạm dừng khi chưa lật, lật một thẻ, ghép sai, đang gợi ý và đang úp gợi ý; chờ lâu rồi tiếp tục; bấm nhanh nhiều lần; hết 3 gợi ý; kiểm tra ô dấu chân, điểm và thời gian, tắt animation, chơi lại/về trang chủ/đóng game khi đang gợi ý/tạm dừng; kiểm tra lưu SQL và các màn hình trước.
- Đã kiểm tra tĩnh cấu trúc XML, các liên kết mới và đóng gói; chưa biên dịch hoặc chạy WPF/SQL Server trên Windows.


BẢN BƯỚC 9 - CHẨN ĐOÁN XAMLPARSEEXCEPTION
- Đổi tên khóa DataTemplate để tránh trùng với SolidColorBrush trong ResourceDictionary.
- Viết Binding StringFormat dạng phần tử cho các chuỗi có dấu ngoặc nhọn.
- Nếu InitializeComponent vẫn lỗi, bấm Continue (F5) khi Visual Studio dừng tại ngoại lệ; hộp thoại sẽ hiện chi tiết và ghi file %TEMP%\TroChoiLatHinh_XamlError.txt.
- Gửi nội dung file này để xác định nguyên nhân chính xác.
- Chưa kiểm thử WPF trên Windows. Không đổi SQL, luật chơi, âm thanh hoặc các chức năng trước đó.


BƯỚC 10 - TỐI ƯU GIAO DIỆN
- Cài đặt > Bật giao diện tối. Đổi màu ngay qua DynamicResource, lưu cùng caidat.json.
- Khôi phục mặc định trở về giao diện sáng. Các màu thẻ động vật và viền đúng/sai/gợi ý vẫn giữ nguyên.
- Trang chủ và kết quả có thanh cuộn khi thiếu chiều cao. Bàn chơi vẫn dùng Grid/UniformGrid.
- Cửa sổ có thể co giãn, kích thước ban đầu không vượt vùng làm việc. Bảng dữ liệu có thanh cuộn ngang.
- Đánh dấu chế độ đang chọn và viền focus bàn phím, sửa số chế độ từ 2 thành 5.
- Không cần nâng cấp SQL hoặc NuGet. Kiểm tra cả hai giao diện trên Windows, đặc biệt cửa sổ 850x600 và phóng to, các màn hình bảng dữ liệu và bàn 6x6.


BƯỚC 11 — HOÀN THIỆN MVVM
- MainWindow.xaml là shell điều hướng, 7 màn hình được tách vào View/*.xaml.
- Tất cả UserControl kế thừa một DataContext (TroChoiViewModel), không tự tạo ViewModel.
- Tài nguyên chung của màn hình chuyển vào TaiNguyen/MauGiaoDien.xaml; màu động giữ nguyên.
- ViewModelBase triển khai INotifyPropertyChanged và SetProperty<T>.
- LenhBatDongBo triển khai ICommand + Task, ngăn gọi lại khi lệnh đang chạy, xử lý ngoại lệ.
- DichVu/TaoBanChoi.cs: Fisher–Yates, đủ cặp, ô trang trí giữa bàn lẻ.
- DichVu/TaiAnhDongVat.cs: tìm tài nguyên ảnh theo pack URI.
- DichVu/TinhDiem.cs: công thức tính điểm giữ nguyên.
- Không đổi database, appsettings.json, hình ảnh, nhạc hoặc luật trò chơi.
- Build -> Clean Solution -> Rebuild Solution, sau đó F5. Dùng .NET 10 SDK có hỗ trợ WPF.
- Kiểm thử Windows: điều hướng qua 7 màn hình, cả 5 kích thước, CRUD, bộ lọc, bảng xếp hạng,
  thống kê, bật/tắt hiệu ứng, nhạc, sáng/tối, tạm dừng/gợi ý và xử lý lỗi khi SQL không chạy.
