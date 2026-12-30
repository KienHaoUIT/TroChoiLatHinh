using System.Diagnostics;
using System.Linq;
using System.Windows.Threading;
using TroChoiLatHinh.DichVu;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    public partial class TroChoiViewModel
    {
        private const int GioiHanGoiY = 3;
        private const int DiemTruMoiGoiY = 50;
        private readonly Stopwatch _thoiGianHoatDong = new();
        private readonly DispatcherTimer _dongHoGoiY = new();
        private readonly DispatcherTimer _dongHoCombo = new();
        private readonly DispatcherTimer _dongHoShowSom = new();
        private readonly DispatcherTimer _dongHoDoiCho = new();
        private readonly DispatcherTimer _dongHoIntroTrumCuoi = new();
        private static readonly string[] CacLoiChucKinhDi =
        {
            "Cánh cửa đã khóa chặt... Không gợi ý. Không thể dừng lại.\nChúc bạn may mắn... sống sót qua 36 lá bài này! 👁️",
            "Đừng chớp mắt... những lá bài đang âm thầm đổi chỗ trong bóng tối.\nChúc bạn may mắn... nếu trí nhớ của bạn đủ mạnh! 🩸",
            "Mọi sai lầm đều phải trả giá bằng thời gian...\nChúc bạn may mắn... kẻ thách thức Trùm Cuối! ☠️",
            "Đồng hồ sắp đếm ngược. Không còn đường lui nữa rồi...\nChúc bạn may mắn... hy vọng bạn không phát điên trước khi hết giờ! 🕯️"
        };
        private bool _dangIntroTrumCuoi;
        private string _loiChucKinhDi = string.Empty;
        private LaBai[] _capGoiY = Array.Empty<LaBai>();
        private LaBai[] _cacLaBiDoiCho = Array.Empty<LaBai>();
        private bool _hienCanhBaoDoiCho;
        private string _thongBaoCanhBaoDoiCho = string.Empty;
        private bool _dangTamDung;
        private bool _dangGoiY;
        private bool _dangDongGoiY;
        private bool _dangShowSom;
        private bool _dangDongShowSom;
        private string _thongBaoShowSom = string.Empty;
        private int _soGoiYDaDung;
        private int _chuoiCombo;
        private int _comboCaoNhat;
        private int _tongDiemThuongCombo;
        private int _diemComboVuaCong;
        private bool _hienThongBaoCombo;
        private bool _dangTimeAttack;
        private bool _daThuaTimeAttack;
        private int _thoiGianGioiHanGiay;
        private double _thoiGianThuongGiay;
        private int _thoiGianPhatGiay;
        private int _thoiGianConLaiGiay;
        private int _diemThuongTimeAttack;
        // Luật Time Attack: giới hạn số lần sai theo kích thước bàn; luật "Trùm cuối" áp dụng thêm cho 6x6.
        private const int SoLanSaiLienTiepDeTrao = 4;
        private int _soLanSai;
        private int _soLanSaiLienTiep;
        private bool _thuaDoHetLuotSai;
        // Hạn tính theo thời gian hoạt động, không tính thời gian tạm dừng.
        private TimeSpan _hanLatSai;
        private TimeSpan _hanGoiY;
        private TimeSpan _hanCombo;
        private TimeSpan _hanDoiCho;

        public LenhCoBan TamDungCommand { get; private set; } = null!;
        public LenhCoBan TiepTucCommand { get; private set; } = null!;
        public LenhCoBan GoiYCommand { get; private set; } = null!;

        public bool DangTamDung => _dangTamDung;
        public bool HienBanChoi => !_dangTamDung;
        public int SoGoiYDaDung => _soGoiYDaDung;
        public int SoGoiYConLai => GioiHanGoiY - _soGoiYDaDung;
        public int DiemTruGoiY => _soGoiYDaDung * DiemTruMoiGoiY;
        public string TomTatGoiY => $"Đã dùng {SoGoiYDaDung}/{GioiHanGoiY} gợi ý • Trừ {DiemTruGoiY} điểm";
        public string TrangThaiGoiY => _dangShowSom ? "👀 Đang xem trước bàn bài..."
            : _dangTamDung ? "Đang tạm dừng"
            : _dangDongGoiY ? "Đang úp thẻ gợi ý"
            : _dangGoiY ? "Hãy ghi nhớ hai thẻ viền vàng!"
            : _dangChoLatLai ? "Chờ kết thúc lượt hiện tại"
            : _laBaiThuNhat != null ? "Hoàn thành lượt đang lật để dùng gợi ý"
            : SoGoiYConLai == 0 ? "Đã hết gợi ý"
            : "Mỗi gợi ý trừ 50 điểm";

        public int ChuoiCombo => _chuoiCombo;
        public int ComboCaoNhat => _comboCaoNhat;
        public int TongDiemThuongCombo => _tongDiemThuongCombo;
        public bool DangCoCombo => _chuoiCombo >= 2;
        public bool HienThongBaoCombo => _hienThongBaoCombo;
        public string NhanComboHienTai => _chuoiCombo >= 2 ? $"🔥 COMBO ×{_chuoiCombo}" : "Chưa có combo";
        public string ChuThongBaoCombo => !LaCheDoChoiDon
            ? $"🔥 COMBO ×{_chuoiCombo}!  Cực cháy!"
            : _dangTimeAttack
                ? $"🔥 COMBO ×{_chuoiCombo}!  +{_diemComboVuaCong}đ  +{(LaTimeAttackTrumCuoi ? "2.5" : "3")}s"
                : $"🔥 COMBO ×{_chuoiCombo}!  +{_diemComboVuaCong} điểm";
        public string MoTaComboSidebar => _chuoiCombo >= 2
            ? (LaCheDoChoiDon
                ? $"Đang cộng dồn +{TongDiemThuongCombo} điểm • Cao nhất ×{ComboCaoNhat}"
                : $"Chuỗi cao nhất trận này: ×{ComboCaoNhat}")
            : (ComboCaoNhat >= 2
                ? $"Cao nhất ván này: ×{ComboCaoNhat} (+{TongDiemThuongCombo}đ)"
                : "Ghép đúng liên tiếp từ 2 cặp để nhận thưởng!");
        public string TomTatCombo => ComboCaoNhat >= 2
            ? $"🔥 Combo cao nhất: ×{ComboCaoNhat} • Điểm thưởng combo: +{TongDiemThuongCombo}"
            : "Chưa đạt chuỗi Combo (ghép đúng 2+ cặp liên tiếp)";

        public bool DangTimeAttack => _dangTimeAttack;
        public bool DaThuaTimeAttack => _daThuaTimeAttack;
        public bool SapHetGio => _dangTimeAttack && !_daThuaTimeAttack && _thoiGianConLaiGiay is > 0 and <= 10;
        public int ThoiGianConLaiGiay => _thoiGianConLaiGiay;
        public int DiemThuongTimeAttack => _diemThuongTimeAttack;
        public bool LaTimeAttackTrumCuoi => _dangTimeAttack && KichThuocBan == 6;
        public bool CoGoiYTrongVan => LaCheDoChoiDon && !_dangTimeAttack;
        public bool CoTamDungTrongVan => LaCheDoChoiDon && !_dangTimeAttack;
        public int GioiHanLanSaiHienTai => LayGioiHanLanSai(KichThuocBan);
        public int SoLanSaiConLai => Math.Max(0, GioiHanLanSaiHienTai - _soLanSai);
        public string NhanLuotSaiConLai => $"❤️ Lượt sai còn lại: {SoLanSaiConLai}/{GioiHanLanSaiHienTai}";
        public string MoTaSaiLienTiep => LaTimeAttackTrumCuoi
            ? $"Sai liên tiếp: {_soLanSaiLienTiep}/{SoLanSaiLienTiepDeTrao} (2 lần -1s • 4 lần tráo 2 thẻ)"
            : "Hết lượt sai là thua ngay — hạn chế đoán bừa!";
        public bool HienCanhBaoDoiCho => _hienCanhBaoDoiCho;
        public string ThongBaoCanhBaoDoiCho => _thongBaoCanhBaoDoiCho;
        public string MoTaTimeAttackTrangChu => KichThuocBan == 6
            ? $"👑 Time Attack Trùm cuối: {DinhDangGioiHan(LayGioiHanTimeAttack(6))} • Sai 2 lần liên tiếp -1s • Chỉ Combo +2.5s • Tối đa {LayGioiHanLanSai(6)} lần sai • Không gợi ý/tạm dừng"
            : KichThuocBan >= 4
                ? $"⏱ Time Attack: {DinhDangGioiHan(LayGioiHanTimeAttack(KichThuocBan))} (+2s/cặp • Tráo 4 thẻ mỗi 12 lá đúng • Tối đa {LayGioiHanLanSai(KichThuocBan)} lần sai • Không gợi ý/tạm dừng)"
                : $"⏱ Time Attack: {DinhDangGioiHan(LayGioiHanTimeAttack(KichThuocBan))} (+2s/cặp, +3s khi Combo • Tối đa {LayGioiHanLanSai(KichThuocBan)} lần sai • Không gợi ý/tạm dừng)";
        public string NhanDongHo => _dangTimeAttack ? "⏱ CÒN LẠI" : "⏱ THỜI GIAN";
        public string ThoiGianHienThiBanChoi => _dangTimeAttack
            ? TimeSpan.FromSeconds(_thoiGianConLaiGiay).ToString(@"mm\:ss")
            : ThoiGianHienThi;
        public string TenCheDoHienThiChoi => LaTimeAttackTrumCuoi ? $"{TenCheDo} • 👑 Time Attack Trùm cuối"
            : _dangTimeAttack ? $"{TenCheDo} • ⏱ Time Attack" : TenCheDo;
        public string BieuTuongKetQua => _thuaDoHetLuotSai ? "💔" : _daThuaTimeAttack ? "⏰" : "🏆";
        public string TieuDeKetQua => _thuaDoHetLuotSai ? "HẾT LƯỢT SAI!" : _daThuaTimeAttack ? "HẾT GIỜ RỒI!" : "CHÚC MỪNG BẠN!";
        public bool HienPhaoGiayKetQua => !_daThuaTimeAttack && BatHieuUngChuyenDong;
        private string TomTatLuatTrumCuoi => LaTimeAttackTrumCuoi
            ? $" • Sai {_soLanSai}/{GioiHanLanSaiHienTai} (-{_thoiGianPhatGiay}s)"
            : _dangTimeAttack
                ? $" • Sai {_soLanSai}/{GioiHanLanSaiHienTai}"
                : string.Empty;
        public string TomTatTimeAttack => !_dangTimeAttack
            ? string.Empty
            : _thuaDoHetLuotSai
                ? $"💔 Đã sai {_soLanSai}/{GioiHanLanSaiHienTai} lần — hết lượt sai"
                : _daThuaTimeAttack
                    ? $"⏱ Time Attack: đã cộng thưởng +{_thoiGianThuongGiay:0.#}s nhưng hết giờ{TomTatLuatTrumCuoi}"
                    : $"⏱ Time Attack: còn dư {_thoiGianConLaiGiay}s • Thưởng +{_diemThuongTimeAttack} điểm{TomTatLuatTrumCuoi}";

        private static string DinhDangGioiHan(int giay)
            => giay >= 60 ? $"{giay / 60}p{giay % 60:00}s" : $"{giay}s";

        private static int LayGioiHanLanSai(int kichThuocBan) => kichThuocBan switch
        {
            2 => 4,
            3 => 10,
            4 => 20,
            5 => 35,
            6 => 50,
            _ => 10
        };

        private static int LayGioiHanTimeAttack(int kichThuocBan) => kichThuocBan switch
        {
            2 => 12,
            3 => 25,
            4 => 50,
            5 => 85,
            6 => 140,
            _ => 25
        };

        private void KhoiTaoTimeAttackChoVan(bool batTimeAttack)
        {
            _dangTimeAttack = batTimeAttack;
            _daThuaTimeAttack = false;
            _thoiGianGioiHanGiay = batTimeAttack ? LayGioiHanTimeAttack(KichThuocBan) : 0;
            _thoiGianThuongGiay = 0;
            _thoiGianPhatGiay = 0;
            _thoiGianConLaiGiay = _thoiGianGioiHanGiay;
            _diemThuongTimeAttack = 0;
            _soLanSai = _soLanSaiLienTiep = 0;
            _thuaDoHetLuotSai = false;
            CapNhatTrangThaiTimeAttack();
        }

        private double TinhGiayConLai()
            => (_thoiGianGioiHanGiay + _thoiGianThuongGiay - _thoiGianPhatGiay) - _thoiGianHoatDong.Elapsed.TotalSeconds;

        private bool KiemTraHetGioTimeAttack()
            => _dangTimeAttack && !_daThuaTimeAttack && TinhGiayConLai() <= 0;

        private void CapNhatLuatTrumCuoi()
        {
            OnPropertyChanged(nameof(GioiHanLanSaiHienTai));
            OnPropertyChanged(nameof(SoLanSaiConLai));
            OnPropertyChanged(nameof(NhanLuotSaiConLai));
            OnPropertyChanged(nameof(MoTaSaiLienTiep));
        }

        // Trả về true nếu người chơi đã hết lượt sai (thua ngay).
        private bool GhiNhanLatSaiTimeAttack()
        {
            if (!_dangTimeAttack) return false;
            _soLanSai++;

            if (LaTimeAttackTrumCuoi)
            {
                _soLanSaiLienTiep++;
                if (_soLanSaiLienTiep % 2 == 0)
                {
                    _thoiGianPhatGiay++;
                    CapNhatThoiGian();
                }
            }

            if (_soLanSai >= GioiHanLanSaiHienTai)
            {
                CapNhatLuatTrumCuoi();
                return true;
            }

            if (LaTimeAttackTrumCuoi && _soLanSaiLienTiep >= SoLanSaiLienTiepDeTrao)
            {
                _soLanSaiLienTiep = 0;
                TraoTheNgauNhien(2, "🚨 SAI 4 LẦN LIÊN TIẾP! 2 thẻ viền tím vừa bị tráo chỗ cho nhau!");
            }
            CapNhatLuatTrumCuoi();
            return false;
        }

        private void CapNhatTrangThaiTimeAttack()
        {
            OnPropertyChanged(nameof(DangTimeAttack));
            OnPropertyChanged(nameof(LaTimeAttackTrumCuoi));
            OnPropertyChanged(nameof(CoTamDungTrongVan));
            CapNhatLuatTrumCuoi();
            OnPropertyChanged(nameof(CoGoiYTrongVan));
            OnPropertyChanged(nameof(DaThuaTimeAttack));
            OnPropertyChanged(nameof(SapHetGio));
            OnPropertyChanged(nameof(ThoiGianConLaiGiay));
            OnPropertyChanged(nameof(DiemThuongTimeAttack));
            OnPropertyChanged(nameof(MoTaTimeAttackTrangChu));
            OnPropertyChanged(nameof(NhanDongHo));
            OnPropertyChanged(nameof(ThoiGianHienThiBanChoi));
            OnPropertyChanged(nameof(TenCheDoHienThiChoi));
            OnPropertyChanged(nameof(BieuTuongKetQua));
            OnPropertyChanged(nameof(TieuDeKetQua));
            OnPropertyChanged(nameof(HienPhaoGiayKetQua));
            OnPropertyChanged(nameof(TomTatTimeAttack));
        }

        public bool DangIntroTrumCuoi => _dangIntroTrumCuoi;
        public string LoiChucKinhDi => _loiChucKinhDi;
        public string ThongTinIntroTrumCuoi =>
            $"⏱ {TimeSpan.FromSeconds(LayGioiHanTimeAttack(6)):mm\\:ss}   •   ❤️ {LayGioiHanLanSai(6)} LƯỢT SAI   •   👁️ THẺ SẼ TỰ TRÁO CHỖ";
        public bool DangShowSom => _dangShowSom;
        public string ThongBaoShowSom => _thongBaoShowSom;

        private static int LayThoiGianShowSomMs(int kichThuocBan) => kichThuocBan switch
        {
            3 => 500,
            4 => 1000,
            5 => 1500,
            6 => 2000,
            _ => 0
        };

        private void BatDauDongHoHoacShowSom()
        {
            if (LaTimeAttackTrumCuoi)
            {
                _dangIntroTrumCuoi = true;
                _loiChucKinhDi = CacLoiChucKinhDi[_ngauNhien.Next(CacLoiChucKinhDi.Length)];
                OnPropertyChanged(nameof(DangIntroTrumCuoi));
                OnPropertyChanged(nameof(LoiChucKinhDi));

                _dongHoIntroTrumCuoi.Stop();
                _dongHoIntroTrumCuoi.Interval = TimeSpan.FromMilliseconds(BatHieuUngChuyenDong ? 2600 : 1800);
                _dongHoIntroTrumCuoi.Start();
                CapNhatLenhChoi();
                return;
            }

            BatDauShowSomHoacDongHo();
        }

        private void DongHoIntroTrumCuoi_Tick(object? sender, EventArgs e)
        {
            _dongHoIntroTrumCuoi.Stop();
            if (_daDong || !LaManHinhChoi || !_dangIntroTrumCuoi) return;

            _dangIntroTrumCuoi = false;
            OnPropertyChanged(nameof(DangIntroTrumCuoi));
            BatDauShowSomHoacDongHo();
        }

        private void BatDauShowSomHoacDongHo()
        {
            int thoiGianMs = (DangDauOnline || BatShowSom)
                ? (LaTimeAttackTrumCuoi ? 1500 : LayThoiGianShowSomMs(KichThuocBan))
                : 0;
            if (thoiGianMs <= 0)
            {
                _thoiGianHoatDong.Start();
                _dongHo.Start();
                CapNhatLenhChoi();
                return;
            }

            _dangShowSom = true;
            _dangDongShowSom = false;
            _thongBaoShowSom = $"👀 Ghi nhớ vị trí các thẻ! ({thoiGianMs / 1000.0:0.#}s)";
            foreach (var bai in DanhSachLaBai)
            {
                if (!bai.LaTrangTri) bai.DaLat = true;
            }
            OnPropertyChanged(nameof(DangIntroTrumCuoi));
            OnPropertyChanged(nameof(LoiChucKinhDi));
            OnPropertyChanged(nameof(DangShowSom));
            OnPropertyChanged(nameof(ThongBaoShowSom));

            _dongHoShowSom.Stop();
            _dongHoShowSom.Interval = TimeSpan.FromMilliseconds(thoiGianMs);
            _dongHoShowSom.Start();
            CapNhatLenhChoi();
        }

        private void DongHoShowSom_Tick(object? sender, EventArgs e)
        {
            _dongHoShowSom.Stop();
            if (_daDong || !LaManHinhChoi || !_dangShowSom) return;

            if (!_dangDongShowSom)
            {
                foreach (var bai in DanhSachLaBai)
                {
                    if (!bai.LaTrangTri && !bai.DaGhep) bai.DaLat = false;
                }
                if (BatHieuUngChuyenDong)
                {
                    _dangDongShowSom = true;
                    _dongHoShowSom.Interval = TimeSpan.FromMilliseconds(220);
                    _dongHoShowSom.Start();
                    return;
                }
            }

            _dangShowSom = false;
            _dangDongShowSom = false;
            OnPropertyChanged(nameof(DangIntroTrumCuoi));
            OnPropertyChanged(nameof(LoiChucKinhDi));
            OnPropertyChanged(nameof(DangShowSom));
            _thoiGianHoatDong.Start();
            _dongHo.Start();
            CapNhatLenhChoi();
        }

        private bool CoTheTamDung() => LaManHinhChoi && !_daDong && !DangLuuKetQua
            && !DangDauOnline && !_dangTimeAttack && !_dangIntroTrumCuoi && SoCapDaTim < SoCapCanTim && !_dangTamDung && !_dangShowSom;
        private bool CoTheTiepTuc() => LaManHinhChoi && !_daDong && !DangLuuKetQua && _dangTamDung;
        private bool CoTheGoiY() => CoTheTamDung() && CoGoiYTrongVan && !_dangChoLatLai && !_dangGoiY
            && _laBaiThuNhat == null && SoGoiYConLai > 0;

        private void KhoiTaoHoTroChoi()
        {
            _dongHoGoiY.Tick += DongHoGoiY_Tick;
            _dongHoCombo.Tick += DongHoCombo_Tick;
            _dongHoShowSom.Tick += DongHoShowSom_Tick;
            _dongHoDoiCho.Tick += DongHoDoiCho_Tick;
            _dongHoIntroTrumCuoi.Tick += DongHoIntroTrumCuoi_Tick;
            TamDungCommand = new LenhCoBan(_ => TamDung(), _ => CoTheTamDung());
            TiepTucCommand = new LenhCoBan(_ => TiepTuc(), _ => CoTheTiepTuc());
            GoiYCommand = new LenhCoBan(_ => GoiY(), _ => CoTheGoiY());
        }

        private void CapNhatLenhChoi()
        {
            LatLaBaiCommand.CapNhatTrangThai();
            TamDungCommand.CapNhatTrangThai();
            TiepTucCommand.CapNhatTrangThai();
            GoiYCommand.CapNhatTrangThai();
            OnPropertyChanged(nameof(TrangThaiGoiY));
        }

        private void CapNhatSoGoiY()
        {
            OnPropertyChanged(nameof(SoGoiYDaDung));
            OnPropertyChanged(nameof(SoGoiYConLai));
            OnPropertyChanged(nameof(DiemTruGoiY));
            OnPropertyChanged(nameof(TomTatGoiY));
        }

        private void CapNhatCombo()
        {
            OnPropertyChanged(nameof(ChuoiCombo));
            OnPropertyChanged(nameof(ComboCaoNhat));
            OnPropertyChanged(nameof(TongDiemThuongCombo));
            OnPropertyChanged(nameof(DangCoCombo));
            OnPropertyChanged(nameof(HienThongBaoCombo));
            OnPropertyChanged(nameof(NhanComboHienTai));
            OnPropertyChanged(nameof(ChuThongBaoCombo));
            OnPropertyChanged(nameof(MoTaComboSidebar));
            OnPropertyChanged(nameof(TomTatCombo));
        }

        private void GhiNhanGhepDungCombo()
        {
            if (KiemTraHetGioTimeAttack()) return;

            _chuoiCombo++;
            if (_chuoiCombo > _comboCaoNhat) _comboCaoNhat = _chuoiCombo;
            if (LaTimeAttackTrumCuoi)
            {
                // Trùm cuối: ghép lẻ không được cộng giờ, chỉ Combo x2 trở lên mới +2.5s.
                _soLanSaiLienTiep = 0;
                if (_chuoiCombo >= 2) _thoiGianThuongGiay += 2.5;
                CapNhatThoiGian();
                CapNhatLuatTrumCuoi();
            }
            else if (_dangTimeAttack)
            {
                _thoiGianThuongGiay += _chuoiCombo >= 2 ? 3 : 2;
                CapNhatThoiGian();
            }
            int thuong = LaCheDoChoiDon ? TinhDiem.TinhThuongCombo(_chuoiCombo) : 0;
            _tongDiemThuongCombo += thuong;
            _diemComboVuaCong = thuong;

            if (_chuoiCombo >= 2)
            {
                // Tắt rồi bật lại ngay để XAML DataTrigger chạy lại hiệu ứng bật nảy cho mỗi nhịp combo mới.
                _hienThongBaoCombo = false;
                OnPropertyChanged(nameof(HienThongBaoCombo));
                _hienThongBaoCombo = true;
                _hanCombo = _thoiGianHoatDong.Elapsed + TimeSpan.FromMilliseconds(1100);
                HenGioTheoHan(_dongHoCombo, _hanCombo);
            }
            CapNhatCombo();
        }

        private void NgatChuoiCombo()
        {
            if (_chuoiCombo == 0 && !_hienThongBaoCombo) return;
            _chuoiCombo = 0;
            _dongHoCombo.Stop();
            _hienThongBaoCombo = false;
            CapNhatCombo();
        }

        private void DongHoCombo_Tick(object? sender, EventArgs e)
        {
            _dongHoCombo.Stop();
            if (_daDong || !LaManHinhChoi || _dangTamDung || !_hienThongBaoCombo) return;
            if (_thoiGianHoatDong.Elapsed < _hanCombo)
            {
                HenGioTheoHan(_dongHoCombo, _hanCombo);
                return;
            }
            _hienThongBaoCombo = false;
            OnPropertyChanged(nameof(HienThongBaoCombo));
        }

        private void CapNhatThoiGian()
        {
            ThoiGianGiay = (int)_thoiGianHoatDong.Elapsed.TotalSeconds;
            if (_dangTimeAttack)
            {
                double conLai = TinhGiayConLai();
                int giayConLai = Math.Max(0, (int)Math.Ceiling(conLai));
                if (_thoiGianConLaiGiay != giayConLai)
                {
                    _thoiGianConLaiGiay = giayConLai;
                    OnPropertyChanged(nameof(ThoiGianConLaiGiay));
                    OnPropertyChanged(nameof(SapHetGio));
                }
                OnPropertyChanged(nameof(ThoiGianHienThiBanChoi));
            }
            else
            {
                OnPropertyChanged(nameof(ThoiGianHienThiBanChoi));
            }
        }

        private void DatTamDung(bool giaTri)
        {
            _dangTamDung = giaTri;
            OnPropertyChanged(nameof(DangTamDung));
            OnPropertyChanged(nameof(HienBanChoi));
        }

        private void TamDung()
        {
            if (!CoTheTamDung()) return;
            _thoiGianHoatDong.Stop();
            _dongHo.Stop();
            _dongHoLatSai.Stop();
            _dongHoGoiY.Stop();
            _dongHoCombo.Stop();
            _dongHoDoiCho.Stop();
            DatTamDung(true);
            CapNhatThoiGian();
            CapNhatLenhChoi();
        }

        private void TiepTuc()
        {
            if (!CoTheTiepTuc()) return;
            DatTamDung(false);
            _thoiGianHoatDong.Start();
            _dongHo.Start();
            if (_dangChoLatLai) HenGioTheoHan(_dongHoLatSai, _hanLatSai);
            if (_dangGoiY) HenGioTheoHan(_dongHoGoiY, _hanGoiY);
            if (_hienThongBaoCombo) HenGioTheoHan(_dongHoCombo, _hanCombo);
            if (_hienCanhBaoDoiCho) HenGioTheoHan(_dongHoDoiCho, _hanDoiCho);
            CapNhatLenhChoi();
        }

        private void HenGioTheoHan(DispatcherTimer dongHo, TimeSpan han)
        {
            dongHo.Stop();
            dongHo.Interval = TimeSpan.FromMilliseconds(Math.Max(1, (han - _thoiGianHoatDong.Elapsed).TotalMilliseconds));
            dongHo.Start();
        }

        private void GoiY()
        {
            if (!CoTheGoiY()) return;
            var cacCap = DanhSachLaBai.Where(b => !b.LaTrangTri && !b.DaGhep && !b.DaLat)
                .GroupBy(b => b.MaCap).Where(g => g.Count() == 2).ToArray();
            if (cacCap.Length == 0) return;
            NgatChuoiCombo();
            _capGoiY = cacCap[_ngauNhien.Next(cacCap.Length)].ToArray();
            _dangGoiY = true;
            _dangDongGoiY = false;
            _soGoiYDaDung++;
            CapNhatSoGoiY();
            foreach (var bai in _capGoiY)
            {
                bai.DangGoiY = true;
                bai.DaLat = true;
            }
            // Không tăng số lượt hoặc số cặp; thẻ chỉ mở để quan sát.
            _hanGoiY = _thoiGianHoatDong.Elapsed + TimeSpan.FromMilliseconds(1200);
            HenGioTheoHan(_dongHoGoiY, _hanGoiY);
            CapNhatLenhChoi();
        }

        private void DongHoGoiY_Tick(object? sender, EventArgs e)
        {
            _dongHoGoiY.Stop();
            if (_daDong || !LaManHinhChoi || _dangTamDung || !_dangGoiY) return;
            if (_thoiGianHoatDong.Elapsed < _hanGoiY)
            {
                HenGioTheoHan(_dongHoGoiY, _hanGoiY);
                return;
            }
            if (!_dangDongGoiY)
            {
                UpCapGoiY();
                // Khóa thao tác cho đến khi hiệu ứng úp hoàn tất.
                if (BatHieuUngChuyenDong)
                {
                    _dangDongGoiY = true;
                    _hanGoiY = _thoiGianHoatDong.Elapsed + TimeSpan.FromMilliseconds(220);
                    HenGioTheoHan(_dongHoGoiY, _hanGoiY);
                    return;
                }
            }
            _dangGoiY = false;
            _dangDongGoiY = false;
            CapNhatLenhChoi();
        }

        private void UpCapGoiY()
        {
            foreach (var bai in _capGoiY)
            {
                bai.DangGoiY = false;
                if (!bai.DaGhep) bai.DaLat = false;
            }
            _capGoiY = Array.Empty<LaBai>();
        }

        private void KiemTraTrollDoiCho()
        {
            if (!_dangTimeAttack || SoCapDaTim <= 0 || SoCapDaTim % 6 != 0 || SoCapDaTim >= SoCapCanTim)
                return;

            TraoTheNgauNhien(4, $"⚠️ CẢNH BÁO TROLL: Đã ghép đúng {SoCapDaTim * 2} lá! 4 thẻ viền tím vừa bị đổi chỗ ngẫu nhiên với nhau!");
        }

        // Tráo nội dung soLa thẻ đang úp (2 hoặc 4), đảm bảo mọi vị trí đều đổi sang con vật khác.
        private void TraoTheNgauNhien(int soLa, string thongBao)
        {
            var ungVien = DanhSachLaBai.Where(b => !b.LaTrangTri && !b.DaGhep && !b.DaLat).ToList();
            if (ungVien.Count < soLa) return;

            for (int i = ungVien.Count - 1; i > 0; i--)
            {
                int j = _ngauNhien.Next(i + 1);
                (ungVien[i], ungVien[j]) = (ungVien[j], ungVien[i]);
            }

            var chon = new List<LaBai>(soLa);
            foreach (var bai in ungVien)
            {
                if (chon.Count == soLa) break;
                // Tráo 2 lá cùng cặp thì vô nghĩa, nên bắt buộc khác MaCap.
                if (soLa == 2 && chon.Count == 1 && chon[0].MaCap == bai.MaCap) continue;
                chon.Add(bai);
            }
            if (chon.Count < soLa) return;

            // Sắp xếp theo MaCap rồi xoay vòng nửa số thẻ: mỗi MaCap xuất hiện tối đa 2 lần nên vị trí nào cũng đổi.
            var cacLa = chon.OrderBy(b => b.MaCap).ToArray();
            var noiDungCu = cacLa.Select(b => (b.MaCap, b.TenDongVat, b.DuongDanAnh)).ToArray();
            int buocXoay = soLa / 2;

            TatHighlightDoiCho();

            for (int i = 0; i < soLa; i++)
            {
                var nguon = noiDungCu[(i + buocXoay) % soLa];
                cacLa[i].DoiNoiDung(nguon.MaCap, nguon.TenDongVat, nguon.DuongDanAnh);
                cacLa[i].DangBiDoiCho = true;
            }

            _cacLaBiDoiCho = cacLa;
            _hienCanhBaoDoiCho = true;
            _thongBaoCanhBaoDoiCho = thongBao;
            OnPropertyChanged(nameof(HienCanhBaoDoiCho));
            OnPropertyChanged(nameof(ThongBaoCanhBaoDoiCho));

            _hanDoiCho = _thoiGianHoatDong.Elapsed + TimeSpan.FromSeconds(4);
            HenGioTheoHan(_dongHoDoiCho, _hanDoiCho);
        }

        private void DongHoDoiCho_Tick(object? sender, EventArgs e)
        {
            _dongHoDoiCho.Stop();
            if (_daDong || !LaManHinhChoi || _dangTamDung || !_hienCanhBaoDoiCho) return;
            if (_thoiGianHoatDong.Elapsed < _hanDoiCho)
            {
                HenGioTheoHan(_dongHoDoiCho, _hanDoiCho);
                return;
            }
            TatHighlightDoiCho();
        }

        private void TatHighlightDoiCho()
        {
            foreach (var bai in _cacLaBiDoiCho)
            {
                bai.DangBiDoiCho = false;
            }
            _cacLaBiDoiCho = Array.Empty<LaBai>();
            if (_hienCanhBaoDoiCho || _thongBaoCanhBaoDoiCho.Length > 0)
            {
                _hienCanhBaoDoiCho = false;
                _thongBaoCanhBaoDoiCho = string.Empty;
                OnPropertyChanged(nameof(HienCanhBaoDoiCho));
                OnPropertyChanged(nameof(ThongBaoCanhBaoDoiCho));
            }
        }

        // Hủy toàn bộ hỗ trợ của ván cũ khi chơi lại, về trang chủ hoặc đóng game.
        private void DatLaiHoTroChoi()
        {
            _dongHoGoiY.Stop();
            _dongHoCombo.Stop();
            _dongHoShowSom.Stop();
            _dongHoDoiCho.Stop();
            _dongHoIntroTrumCuoi.Stop();
            _thoiGianHoatDong.Reset();
            UpCapGoiY();
            TatHighlightDoiCho();
            _dangGoiY = false;
            _dangDongGoiY = false;
            _dangIntroTrumCuoi = false;
            _loiChucKinhDi = string.Empty;
            _dangShowSom = false;
            _dangDongShowSom = false;
            _thongBaoShowSom = string.Empty;
            _soGoiYDaDung = 0;
            _chuoiCombo = _comboCaoNhat = _tongDiemThuongCombo = _diemComboVuaCong = 0;
            _hienThongBaoCombo = false;
            _dangTimeAttack = false;
            _daThuaTimeAttack = false;
            _thoiGianGioiHanGiay = _thoiGianConLaiGiay = _diemThuongTimeAttack = _thoiGianPhatGiay = 0;
            _thoiGianThuongGiay = 0;
            _soLanSai = _soLanSaiLienTiep = 0;
            _thuaDoHetLuotSai = false;
            _hanGoiY = _hanLatSai = _hanCombo = _hanDoiCho = TimeSpan.Zero;
            DatTamDung(false);
            OnPropertyChanged(nameof(DangIntroTrumCuoi));
            OnPropertyChanged(nameof(LoiChucKinhDi));
            OnPropertyChanged(nameof(DangShowSom));
            OnPropertyChanged(nameof(ThongBaoShowSom));
            CapNhatSoGoiY();
            CapNhatCombo();
            CapNhatTrangThaiTimeAttack();
        }
    }
}
