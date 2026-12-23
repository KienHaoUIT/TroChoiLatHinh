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
        private LaBai[] _capGoiY = Array.Empty<LaBai>();
        private bool _dangTamDung;
        private bool _dangGoiY;
        private bool _dangDongGoiY;
        private int _soGoiYDaDung;
        private int _chuoiCombo;
        private int _comboCaoNhat;
        private int _tongDiemThuongCombo;
        private int _diemComboVuaCong;
        private bool _hienThongBaoCombo;
        // Hạn tính theo thời gian hoạt động, không tính thời gian tạm dừng.
        private TimeSpan _hanLatSai;
        private TimeSpan _hanGoiY;
        private TimeSpan _hanCombo;

        public LenhCoBan TamDungCommand { get; private set; } = null!;
        public LenhCoBan TiepTucCommand { get; private set; } = null!;
        public LenhCoBan GoiYCommand { get; private set; } = null!;

        public bool DangTamDung => _dangTamDung;
        public bool HienBanChoi => !_dangTamDung;
        public int SoGoiYDaDung => _soGoiYDaDung;
        public int SoGoiYConLai => GioiHanGoiY - _soGoiYDaDung;
        public int DiemTruGoiY => _soGoiYDaDung * DiemTruMoiGoiY;
        public string TomTatGoiY => $"Đã dùng {SoGoiYDaDung}/{GioiHanGoiY} gợi ý • Trừ {DiemTruGoiY} điểm";
        public string TrangThaiGoiY => _dangTamDung ? "Đang tạm dừng"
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
        public string ChuThongBaoCombo => LaCheDoChoiDon
            ? $"🔥 COMBO ×{_chuoiCombo}!  +{_diemComboVuaCong} điểm"
            : $"🔥 COMBO ×{_chuoiCombo}!  Cực cháy!";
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

        private bool CoTheTamDung() => LaManHinhChoi && !_daDong && !DangLuuKetQua
            && !DangDauOnline && SoCapDaTim < SoCapCanTim && !_dangTamDung;
        private bool CoTheTiepTuc() => LaManHinhChoi && !_daDong && !DangLuuKetQua && _dangTamDung;
        private bool CoTheGoiY() => CoTheTamDung() && !_dangChoLatLai && !_dangGoiY
            && _laBaiThuNhat == null && SoGoiYConLai > 0;

        private void KhoiTaoHoTroChoi()
        {
            _dongHoGoiY.Tick += DongHoGoiY_Tick;
            _dongHoCombo.Tick += DongHoCombo_Tick;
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
            _chuoiCombo++;
            if (_chuoiCombo > _comboCaoNhat) _comboCaoNhat = _chuoiCombo;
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

        private void CapNhatThoiGian() => ThoiGianGiay = (int)_thoiGianHoatDong.Elapsed.TotalSeconds;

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

        // Hủy toàn bộ hỗ trợ của ván cũ khi chơi lại, về trang chủ hoặc đóng game.
        private void DatLaiHoTroChoi()
        {
            _dongHoGoiY.Stop();
            _dongHoCombo.Stop();
            _thoiGianHoatDong.Reset();
            UpCapGoiY();
            _dangGoiY = false;
            _dangDongGoiY = false;
            _soGoiYDaDung = 0;
            _chuoiCombo = _comboCaoNhat = _tongDiemThuongCombo = _diemComboVuaCong = 0;
            _hienThongBaoCombo = false;
            _hanGoiY = _hanLatSai = _hanCombo = TimeSpan.Zero;
            DatTamDung(false);
            CapNhatSoGoiY();
            CapNhatCombo();
        }
    }
}
