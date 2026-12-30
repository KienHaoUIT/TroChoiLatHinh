using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using TroChoiLatHinh.DuLieu;
using TroChoiLatHinh.DichVu;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    // ViewModel điều khiển trạng thái và logic của trò chơi.
    // Giao diện liên kết dữ liệu với lớp này thông qua Binding.
    public partial class TroChoiViewModel : ViewModelBase
    {
        private readonly KhoKetQua _khoKetQua;
        private readonly QuanLyNhacNen _nhacNen = new();
        private readonly Random _ngauNhien = new Random();

        // Đồng hồ đếm thời gian chơi.
        private readonly DispatcherTimer _dongHo;

        // Bộ hẹn giờ để úp lại hai lá bài không khớp.
        private readonly DispatcherTimer _dongHoLatSai;

        private LaBai? _laBaiThuNhat;
        private LaBai? _laBaiThuHai;
        private bool _dangChoLatLai;

        private string _tenNguoiChoi = string.Empty;
        private int _kichThuocBan = 2;
        private int _soLuotLat;
        private int _soCapDaTim;
        private int _thoiGianGiay;
        private int _diemSo;
        private string _thongBaoKetQua = string.Empty;
        private string _thongBaoLichSu = string.Empty;

        // Màn hình đang hiển thị; tám thuộc tính LaManHinh* đều suy ra từ biến này.
        private ManHinh _manHinh = ManHinh.TrangChu;

        // Danh sách các lá bài và ô trang trí trên bàn chơi.
        public ObservableCollection<LaBai> DanhSachLaBai { get; } = new();

        // Danh sách kết quả đọc từ SQL Server.
        public ObservableCollection<KetQuaChoi> DanhSachKetQua { get; } = new();

        // Các lệnh được liên kết với Button trong giao diện.
        public LenhCoBan ChonCheDo2x2Command { get; }
        public LenhCoBan ChonCheDo3x3Command { get; }
        public LenhCoBan ChonCheDo4x4Command { get; }
        public LenhCoBan ChonCheDo5x5Command { get; }
        public LenhCoBan ChonCheDo6x6Command { get; }
        public LenhCoBan BatDauCommand { get; }
        public LenhCoBan BatDauTimeAttackCommand { get; }
        public LenhCoBan LatLaBaiCommand { get; }
        public LenhCoBan ChoiLaiCommand { get; }
        public LenhCoBan VeTrangChuCommand { get; }
        public LenhBatDongBo XemLichSuCommand { get; }
        public LenhCoBan QuayLaiCommand { get; }
        public LenhCoBan ThoatCommand { get; }

        // Hàm khởi tạo ViewModel.
        public TroChoiViewModel()
        {
            _khoKetQua = new KhoKetQua();

            // Đồng hồ cập nhật từ Stopwatch để giữ cả phần lẻ giây qua mỗi lần tạm dừng.
            _dongHo = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            _dongHo.Tick += DongHo_Tick;

            // Sau 0,8 giây, tự động úp lại hai lá bài không khớp.
            _dongHoLatSai = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(800)
            };
            _dongHoLatSai.Tick += DongHoLatSai_Tick;

            // Các lệnh chọn kích thước bàn chơi.
            ChonCheDo2x2Command = new LenhCoBan(_ => ChonCheDo(2));
            ChonCheDo3x3Command = new LenhCoBan(_ => ChonCheDo(3));
            ChonCheDo4x4Command = new LenhCoBan(_ => ChonCheDo(4));
            ChonCheDo5x5Command = new LenhCoBan(_ => ChonCheDo(5));
            ChonCheDo6x6Command = new LenhCoBan(_ => ChonCheDo(6));

            // Chỉ cho bắt đầu khi người chơi đã nhập tên.
            BatDauCommand = new LenhCoBan(
                _ => BatDauGame(false),
                _ => !string.IsNullOrWhiteSpace(TenNguoiChoi));
            BatDauTimeAttackCommand = new LenhCoBan(
                _ => BatDauGame(true),
                _ => !string.IsNullOrWhiteSpace(TenNguoiChoi));

            // Chỉ cho lật lá bài bình thường khi game đang chạy.
            LatLaBaiCommand = new LenhCoBan(
                thamSo => LatLaBai(thamSo as LaBai),
                thamSo =>
                    thamSo is LaBai laBai
                    && LaManHinhChoi
                    && !_dangTamDung
                    && !_dangIntroTrumCuoi
                    && !_dangShowSom
                    && !_dangGoiY
                    && !DangLuuKetQua
                    && !_daDong
                    && !_dangChoLatLai
                    && !laBai.LaTrangTri
                    && !laBai.DaLat
                    && !laBai.DaGhep);

            ChoiLaiCommand = new LenhCoBan(_ => BatDauGame(_dangTimeAttack), _ => !DangLuuKetQua && !DangDauOnline);
            VeTrangChuCommand = new LenhCoBan(_ => VeTrangChu(), _ => !DangLuuKetQua && !DangTaiLichSu && !DangTaiBangXepHang && !DangTaiThongKe && !DangTaiDauOnline);
            XemLichSuCommand = new LenhBatDongBo(_ => XemLichSuAsync(), BaoLoiLenh, _ => !DangTaiLichSu && !DangTaiBangXepHang && !DangTaiThongKe && !DangLuuKetQua && !DangTaiDauOnline);
            LamMoiLichSuCommand = new LenhBatDongBo(_ => LamMoiLichSuAsync(), BaoLoiLenh, _ => !DangTaiLichSu);
            TimKiemLichSuCommand = new LenhBatDongBo(_ => TimKiemLichSuAsync(), BaoLoiLenh, _ => !DangTaiLichSu);
            XoaBoLocLichSuCommand = new LenhBatDongBo(_ => XoaBoLocLichSuAsync(), BaoLoiLenh, _ => !DangTaiLichSu);
            SuaKetQuaCommand = new LenhBatDongBo(_ => SuaKetQuaAsync(), BaoLoiLenh, _ => CoTheSuaKetQua());
            XoaKetQuaCommand = new LenhBatDongBo(_ => XoaKetQuaAsync(), BaoLoiLenh, _ => !DangTaiLichSu && KetQuaDangChon != null);
            XemBangXepHangCommand = new LenhBatDongBo(_ => XemBangXepHangAsync(), BaoLoiLenh,
                _ => !DangTaiBangXepHang && !DangTaiLichSu && !DangTaiThongKe && !DangLuuKetQua && !DangTaiDauOnline);
            LamMoiBangXepHangCommand = new LenhBatDongBo(_ => TaiBangXepHangAsync(), BaoLoiLenh,
                _ => !DangTaiBangXepHang && LaManHinhBangXepHang);
            XemThongKeCommand = new LenhBatDongBo(_ => XemThongKeAsync(), BaoLoiLenh,
                _ => !DangTaiThongKe && !DangTaiLichSu && !DangTaiBangXepHang && !DangLuuKetQua && !DangTaiDauOnline);
            LamMoiThongKeCommand = new LenhBatDongBo(_ => TaiThongKeAsync(), BaoLoiLenh,
                _ => !DangTaiThongKe && LaManHinhThongKe);
            QuayLaiCommand = new LenhCoBan(_ => VeTrangChu(), _ => !DangTaiLichSu && !DangTaiBangXepHang && !DangTaiThongKe && !DangTaiDauOnline);
            ThoatCommand = new LenhCoBan(_ => Thoat());

            KhoiTaoCaiDat();
            KhoiTaoHoTroChoi();
            KhoiTaoDauOnline();

            // Phát nhạc nền cho màn hình đầu tiên.
            _nhacNen.PhatNgauNhien();
        }

        // Tên người chơi nhập từ màn hình trang chủ.
        public string TenNguoiChoi
        {
            get => _tenNguoiChoi;
            set
            {
                if (SetProperty(ref _tenNguoiChoi, value))
                {
                    BatDauCommand.CapNhatTrangThai();
                    BatDauTimeAttackCommand.CapNhatTrangThai();
                    MoDauOnlineCommand?.CapNhatTrangThai();
                    TaoPhongCommand?.CapNhatTrangThai();
                }
            }
        }

        // Kích thước bàn chơi hiện tại: từ 2 đến 6.
        public int KichThuocBan
        {
            get => _kichThuocBan;
            private set
            {
                if (_kichThuocBan != value)
                {
                    _kichThuocBan = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SoCapCanTim));
                    OnPropertyChanged(nameof(SoLaBaiChoi));
                    OnPropertyChanged(nameof(TenCheDo));
                    OnPropertyChanged(nameof(MoTaCheDo));
                    OnPropertyChanged(nameof(MoTaTimeAttackTrangChu));
                    OnPropertyChanged(nameof(CoGoiYTrongVan));
                    OnPropertyChanged(nameof(LaTimeAttackTrumCuoi));
                    OnPropertyChanged(nameof(CoTamDungTrongVan));
                    OnPropertyChanged(nameof(LaCheDo2x2));
                    OnPropertyChanged(nameof(LaCheDo3x3));
                    OnPropertyChanged(nameof(LaCheDo4x4));
                    OnPropertyChanged(nameof(LaCheDo5x5));
                    OnPropertyChanged(nameof(LaCheDo6x6));
                }
            }
        }

        // 2x2 có 2 cặp; 3x3 có 4 cặp.
        public int SoCapCanTim => KichThuocBan switch
        {
            2 => 2,
            3 => 4,
            4 => 8,
            5 => 12,
            6 => 18,
            _ => 2
        };

        // Số lá bài thực sự được lật và ghép cặp.
        public int SoLaBaiChoi => SoCapCanTim * 2;

        public string TenCheDo => KichThuocBan switch
        {
            2 => "2 × 2 - Dễ",
            3 => "3 × 3 - Vừa",
            4 => "4 × 4 - Khó",
            5 => "5 × 5 - Cao thủ",
            6 => "6 × 6 - Chiến thần",
            _ => "2 × 2 - Dễ"
        };

        public string MoTaCheDo => KichThuocBan switch
        {
            2 => "4 lá bài, 2 cặp động vật.",
            3 => "8 lá bài, 4 cặp và 1 ô dấu chân trang trí ở giữa.",
            4 => "16 lá bài, 8 cặp động vật.",
            5 => "24 lá bài, 12 cặp và 1 ô dấu chân trang trí ở giữa.",
            6 => "36 lá bài, 18 cặp động vật.",
            _ => string.Empty
        };

        public bool LaCheDo2x2 => KichThuocBan == 2;
        public bool LaCheDo3x3 => KichThuocBan == 3;
        public bool LaCheDo4x4 => KichThuocBan == 4;
        public bool LaCheDo5x5 => KichThuocBan == 5;
        public bool LaCheDo6x6 => KichThuocBan == 6;

        // Tổng số lượt lật hai lá bài.
        public int SoLuotLat
        {
            get => _soLuotLat;
            private set
            {
                SetProperty(ref _soLuotLat, value);
            }
        }

        // Số cặp động vật đã tìm được.
        public int SoCapDaTim
        {
            get => _soCapDaTim;
            private set
            {
                if (_soCapDaTim != value)
                {
                    _soCapDaTim = value;
                    OnPropertyChanged();
                }
            }
        }

        // Thời gian chơi tính bằng giây.
        public int ThoiGianGiay
        {
            get => _thoiGianGiay;
            private set
            {
                if (_thoiGianGiay != value)
                {
                    _thoiGianGiay = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ThoiGianHienThi));
                }
            }
        }

        // Chuyển số giây thành phút:giây để hiển thị.
        public string ThoiGianHienThi =>
            TimeSpan.FromSeconds(ThoiGianGiay).ToString(@"mm\:ss");

        // Điểm số của người chơi.
        public int DiemSo
        {
            get => _diemSo;
            private set
            {
                SetProperty(ref _diemSo, value);
            }
        }

        public string ThongBaoKetQua
        {
            get => _thongBaoKetQua;
            private set
            {
                SetProperty(ref _thongBaoKetQua, value);
            }
        }

        public string ThongBaoLichSu
        {
            get => _thongBaoLichSu;
            private set
            {
                SetProperty(ref _thongBaoLichSu, value);
            }
        }

        // Đánh giá dựa trên thời gian hoàn thành và chế độ chơi.
        public string DanhGiaKetQua => _daThuaTimeAttack
            ? $"Bạn đã ghép được {SoCapDaTim}/{SoCapCanTim} cặp — nhanh tay hơn chút nữa nhé!"
            : LayDanhGia(ThoiGianGiay);

        private string LayDanhGia(int giay) => KichThuocBan switch
        {
            2 => giay < 2  ? "Bạn có phải con người không !!"
               : giay <= 4 ? "Bạn là chiến thần à !!"
                           : "Hmm...vậy là giỏi rồi",

            3 => giay < 6  ? "Tốc độ ánh sáng! Mắt bạn gắn radar à?!"
               : giay < 12 ? "Trí nhớ siêu phàm, không chê vào đâu được!"
               : giay < 20 ? "Khởi động khá mượt đấy, tiếp tục phát huy nhé."
                           : "Não hơi cá vàng rồi nha, thử lại ván nữa nào!",

            4 => giay < 15 ? "Đỉnh nóc kịch trần! Não bộ của bạn là siêu máy tính sao?"
               : giay < 25 ? "Đẳng cấp cao thủ, trí nhớ cực kỳ sắc bén!"
               : giay < 40 ? "Khá ổn áp, chỉ cần nhanh tay hơn chút nữa thôi."
                           : "Não hơi cá vàng rồi nha, thử lại ván nữa xem!",

            5 => giay < 30 ? "Thánh nhân phương nào hiển linh vậy?! Quá kinh khủng!"
               : giay < 50 ? "Bậc thầy ghi nhớ! Không gì có thể làm khó được bạn."
               : giay < 75 ? "Vượt qua thử thách một cách an toàn, tốt lắm!"
                           : "Hơi vất vả rồi đúng không? Đừng nản, làm lại ván mới nào!",

            6 => giay < 55  ? "Huyền thoại sống! Bạn vừa phá đảo giới hạn của loài người!"
               : giay < 90  ? "Thiên tài! Cố chút nữa là thành huyền thoại rồi."
               : giay < 135 ? "Kiên trì là sức mạnh, chúc mừng bạn đã chinh phục thành công!"
                            : "Hoàn thành được màn này là cả một nỗ lực lớn rồi, cũng khá đấy!",

            _ => string.Empty
        };

        // Các thuộc tính chỉ đọc cho XAML binding, suy ra từ _manHinh.
        public ManHinh ManHinhHienTai => _manHinh;
        public bool LaManHinhTrangChu => _manHinh == ManHinh.TrangChu;
        public bool LaManHinhChoi => _manHinh == ManHinh.Choi;
        public bool LaManHinhKetQua => _manHinh == ManHinh.KetQua;
        public bool LaManHinhLichSu => _manHinh == ManHinh.LichSu;
        public bool LaManHinhBangXepHang => _manHinh == ManHinh.BangXepHang;
        public bool LaManHinhThongKe => _manHinh == ManHinh.ThongKe;
        public bool LaManHinhCaiDat => _manHinh == ManHinh.CaiDat;
        public bool LaManHinhDauOnline => _manHinh == ManHinh.DauOnline;

        // Điểm điều hướng duy nhất: đổi màn hình và báo cho giao diện cập nhật.
        private void ChuyenManHinh(ManHinh dich)
        {
            if (_manHinh == dich) return;
            _manHinh = dich;
            OnPropertyChanged(nameof(ManHinhHienTai));
            OnPropertyChanged(nameof(LaManHinhTrangChu));
            OnPropertyChanged(nameof(LaManHinhChoi));
            OnPropertyChanged(nameof(LaManHinhKetQua));
            OnPropertyChanged(nameof(LaManHinhLichSu));
            OnPropertyChanged(nameof(LaManHinhBangXepHang));
            OnPropertyChanged(nameof(LaManHinhThongKe));
            OnPropertyChanged(nameof(LaManHinhCaiDat));
            OnPropertyChanged(nameof(LaManHinhDauOnline));
            LamMoiBangXepHangCommand.CapNhatTrangThai();
            LamMoiThongKeCommand.CapNhatTrangThai();
        }

        // Người chơi chọn một trong năm kích thước bàn.
        private void ChonCheDo(int kichThuoc)
        {
            if (kichThuoc is not (2 or 3 or 4 or 5 or 6))
            {
                return;
            }

            KichThuocBan = kichThuoc;
        }

        // Bắt đầu một lượt chơi mới.
        private void BatDauGame(bool laTimeAttack = false)
        {
            if (string.IsNullOrWhiteSpace(TenNguoiChoi))
            {
                return;
            }

            TenNguoiChoi = TenNguoiChoi.Trim();

            _dongHo.Stop();
            _dongHoLatSai.Stop();

            _dangChoLatLai = false;
            _laBaiThuNhat = null;
            _laBaiThuHai = null;

            DatLaiHoTroChoi();
            DungTrangThaiDauOnline();
            KhoiTaoTimeAttackChoVan(laTimeAttack);
            SoLuotLat = 0;
            SoCapDaTim = 0;
            ThoiGianGiay = 0;
            DiemSo = 0;

            TaoBoBai();

            ChuyenManHinh(ManHinh.Choi);

            BatDauDongHoHoacShowSom();
        }

        // ViewModel chỉ điều phối, thuật toán tạo bàn nằm trong dịch vụ.
        private void TaoBoBai(int? seed = null)
        {
            var ngauNhien = seed.HasValue ? new Random(seed.Value) : _ngauNhien;
            var ban = TaoBanChoi.Tao(KichThuocBan, ngauNhien,
                BatHieuUngChuyenDong, TaiAnhDongVat.TimDuongDanAnh);
            DanhSachLaBai.Clear();
            bool anKhiDaGhep = LaTimeAttackTrumCuoi;
            foreach (var laBai in ban)
            {
                laBai.AnKhiDaGhep = anKhiDaGhep;
                DanhSachLaBai.Add(laBai);
            }
        }

        // Xử lý khi người chơi nhấn vào một lá bài.
        private void LatLaBai(LaBai? laBai)
        {
            if (laBai == null
                || !LaManHinhChoi
                || _daDong
                || DangLuuKetQua
                || _dangTamDung
                || _dangIntroTrumCuoi
                || _dangShowSom
                || _dangGoiY
                || laBai.LaTrangTri
                || _dangChoLatLai
                || laBai.DaLat
                || laBai.DaGhep)
            {
                return;
            }

            // Kiểm tra hạn Time Attack ngay trước khi nhận thao tác lật (không đợi tick 200ms).
            if (KiemTraHetGioTimeAttack())
            {
                XuLyHetGioTimeAttack();
                return;
            }

            laBai.DaLat = true;

            // Nếu chưa có lá bài thứ nhất thì lưu lại.
            if (_laBaiThuNhat == null)
            {
                _laBaiThuNhat = laBai;
                CapNhatLenhChoi();
                return;
            }

            // Đây là lá bài thứ hai của lượt hiện tại.
            _laBaiThuHai = laBai;
            SoLuotLat++;

            // So sánh mã cặp của hai lá bài.
            if (_laBaiThuNhat.MaCap == _laBaiThuHai.MaCap)
            {
                // Chốt lại deadline ngay trước khi cộng thưởng thời gian hoặc xác nhận chiến thắng.
                if (KiemTraHetGioTimeAttack())
                {
                    XuLyHetGioTimeAttack();
                    return;
                }

                _laBaiThuNhat.DaGhep = true;
                _laBaiThuHai.DaGhep = true;

                SoCapDaTim++;
                GhiNhanGhepDungCombo();
                if (SoCapDaTim < SoCapCanTim)
                {
                    _amThanh.Phat("ghep-dung");
                    KiemTraTrollDoiCho();
                }

                _laBaiThuNhat = null;
                _laBaiThuHai = null;

                // Kết thúc khi tìm đủ số cặp của chế độ hiện tại.
                if (SoCapDaTim == SoCapCanTim)
                {
                    // Dừng tính giờ, cho hiệu ứng lá cuối hoàn tất rồi hiện kết quả.
                    _ = DangDauOnline ? HoanThanhDauOnlineAsync() : KetThucGameAsync();
                }
                else if (DangDauOnline)
                {
                    _ = CapNhatTienDoOnlineAsync(SoCapDaTim, SoLuotLat);
                }
            }
            else
            {
                // Hai lá không giống nhau: ngắt chuỗi combo và chờ 0,8 giây rồi úp lại.
                NgatChuoiCombo();
                _dangChoLatLai = true;
                _laBaiThuNhat.GhepSai = true;
                _laBaiThuHai.GhepSai = true;
                _amThanh.Phat("ghep-sai");
                // Trùm cuối: lộ mặt sai chỉ 0,5 giây.
                _hanLatSai = _thoiGianHoatDong.Elapsed + TimeSpan.FromMilliseconds(LaTimeAttackTrumCuoi ? 500 : 800);
                HenGioTheoHan(_dongHoLatSai, _hanLatSai);
                if (GhiNhanLatSaiTimeAttack())
                {
                    XuLyHetGioTimeAttack(hetLuotSai: true);
                    return;
                }
                if (KiemTraHetGioTimeAttack())
                {
                    XuLyHetGioTimeAttack();
                    return;
                }
            }

            CapNhatLenhChoi();
        }

        // Tự động úp lại hai lá bài khi người chơi chọn sai.
        private void DongHoLatSai_Tick(object? sender, EventArgs e)
        {
            _dongHoLatSai.Stop();
            if (_daDong || !LaManHinhChoi || _dangTamDung || !_dangChoLatLai || DangLuuKetQua) return;
            if (KiemTraHetGioTimeAttack())
            {
                XuLyHetGioTimeAttack();
                return;
            }
            if (_thoiGianHoatDong.Elapsed < _hanLatSai)
            {
                HenGioTheoHan(_dongHoLatSai, _hanLatSai);
                return;
            }

            if (_laBaiThuNhat != null)
            {
                _laBaiThuNhat.GhepSai = false;
                _laBaiThuNhat.DaLat = false;
            }

            if (_laBaiThuHai != null)
            {
                _laBaiThuHai.GhepSai = false;
                _laBaiThuHai.DaLat = false;
            }

            _laBaiThuNhat = null;
            _laBaiThuHai = null;
            _dangChoLatLai = false;

            CapNhatLenhChoi();
        }

        // Cập nhật thời gian chơi thực tế, không tính khoảng tạm dừng.
        private void DongHo_Tick(object? sender, EventArgs e)
        {
            if (!LaManHinhChoi || _dangTamDung || _dangIntroTrumCuoi || _dangShowSom || _daDong || DangLuuKetQua) return;
            CapNhatThoiGian();
            if (KiemTraHetGioTimeAttack())
                XuLyHetGioTimeAttack();
        }

        private void XuLyHetGioTimeAttack(bool hetLuotSai = false)
        {
            _dongHo.Stop();
            _dongHoLatSai.Stop();
            _dongHoGoiY.Stop();
            _dongHoCombo.Stop();
            _dongHoDoiCho.Stop();
            _thoiGianHoatDong.Stop();
            UpCapGoiY();
            TatHighlightDoiCho();
            _dangGoiY = false;
            _dangDongGoiY = false;
            _dangChoLatLai = true;
            _daThuaTimeAttack = true;
            _thuaDoHetLuotSai = hetLuotSai;
            _thoiGianConLaiGiay = 0;
            DiemSo = 0;
            _amThanh.Phat("ghep-sai");
            ThongBaoKetQua = hetLuotSai
                ? $"Bạn đã dùng hết {GioiHanLanSaiHienTai} lượt sai! Chế độ Time Attack chỉ lưu kết quả khi bạn chiến thắng."
                : "Hết thời gian! Chế độ Time Attack chỉ lưu kết quả khi bạn chiến thắng.";
            OnPropertyChanged(nameof(DanhGiaKetQua));
            CapNhatTrangThaiTimeAttack();
            CapNhatLenhChoi();
            ChuyenManHinh(ManHinh.KetQua);
        }

        // Xử lý khi người chơi tìm đủ các cặp.
        // Việc lưu SQL chạy ở nền để không khóa luồng giao diện.
        private async Task KetThucGameAsync()
        {
            _dongHo.Stop();
            _dongHoLatSai.Stop();

            _thoiGianHoatDong.Stop();
            CapNhatThoiGian();

            // Chặn tuyệt đối trường hợp hết giờ ngay trước thời điểm chốt thắng.
            if (KiemTraHetGioTimeAttack())
            {
                XuLyHetGioTimeAttack();
                return;
            }

            // Tính điểm trước khi chuyển sang màn hình kết quả (cộng điểm thưởng combo và thời gian dư Time Attack).
            _diemThuongTimeAttack = _dangTimeAttack ? _thoiGianConLaiGiay * 5 : 0;
            DiemSo = TinhDiem.Tinh(SoLuotLat, ThoiGianGiay, DiemTruGoiY, TongDiemThuongCombo + _diemThuongTimeAttack);
            CapNhatTrangThaiTimeAttack();

            // Cập nhật câu đánh giá theo thời gian và chế độ.
            OnPropertyChanged(nameof(DanhGiaKetQua));

            KetQuaChoi ketQua = new KetQuaChoi
            {
                TenNguoiChoi = TenNguoiChoi,
                KichThuocBan = KichThuocBan,
                LoaiCheDo = _dangTimeAttack ? "time_attack" : "classic",
                SoLuotLat = SoLuotLat,
                ThoiGianChoi = ThoiGianGiay,
                SoCapTimDuoc = SoCapDaTim,
                DiemSo = DiemSo,
                NgayChoi = DateTime.Now
            };

            // Khóa chơi lại/về trang chủ khi hoàn tất ván, tránh tạo hai ván chồng nhau.
            _dangChoLatLai = true;
            DangLuuKetQua = true;
            CapNhatLenhChoi();
            try
            {
                // Điểm và thời gian đã chốt; chờ lật thẻ và hiệu ứng ghép đúng hoàn tất.
                if (BatHieuUngChuyenDong) await Task.Delay(520);
                if (_daDong) return;
                ChuyenManHinh(ManHinh.KetQua);
                _amThanh.Phat("chien-thang");
                ThongBaoKetQua = "Bạn đã chiến thắng! Đang lưu kết quả...";

                // SQL bất đồng bộ: không chặn luồng giao diện.
                await _khoKetQua.LuuKetQuaAsync(ketQua);

                // Sau await, cập nhật thông báo trên giao diện.
                ThongBaoKetQua = "Kết quả đã được lưu vào Supabase.";
            }
            catch (Exception loi)
            {
                // Lỗi mạng/DB không làm đóng hoặc treo trò chơi.
                ThongBaoKetQua =
                    "Bạn đã chiến thắng nhưng chưa lưu được lịch sử. " +
                    "Hãy kiểm tra kết nối Supabase. Chi tiết: " + loi.Message;
            }
            finally
            {
                DangLuuKetQua = false;
            }
        }

        // Quay về màn hình trang chủ.
        private void VeTrangChu()
        {
            if (DangDauOnline && LaManHinhChoi)
            {
                if (MessageBox.Show("Bạn đang đấu 1 vs 1. Thoát bây giờ sẽ bị xử thua, bạn chắc chắn chứ?",
                    "Xác nhận rời trận", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                    MessageBoxResult.No) != MessageBoxResult.Yes) return;
            }

            if (!string.IsNullOrEmpty(MaPhongHienTai))
            {
                _ = BoCuocHienTaiAsync();
            }
            else
            {
                DungTrangThaiDauOnline();
            }

            _dongHo.Stop();
            _dongHoLatSai.Stop();

            _dangChoLatLai = false;
            _laBaiThuNhat = null;
            _laBaiThuHai = null;

            DatLaiHoTroChoi();
            ChuyenManHinh(ManHinh.TrangChu);

            CapNhatLenhChoi();
        }

        // Lỗi không dự kiến của ICommand bất đồng bộ (lỗi SQL thông thường đã được xử lý tại từng màn hình).
        private void BaoLoiLenh(Exception loi)
        {
            if (!_daDong)
                MessageBox.Show(loi.Message, "Không thực hiện được thao tác",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Thoát ứng dụng: dừng nhạc trước khi tắt.
        private void Thoat()
        {
            DongUngDung();
            Application.Current.Shutdown();
        }

    }
}
