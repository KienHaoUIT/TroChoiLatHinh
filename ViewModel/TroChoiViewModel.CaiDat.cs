using System;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.GiaoDien;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    public partial class TroChoiViewModel
    {
        private readonly QuanLyAmThanh _amThanh = new();
        private CaiDatTroChoi _caiDat = new();
        private bool _daDong;
        private string _thongBaoCaiDat = "";

        public LenhCoBan XemCaiDatCommand { get; private set; } = null!;
        public LenhCoBan LuuCaiDatCommand { get; private set; } = null!;
        public LenhCoBan KhoiPhucCaiDatCommand { get; private set; } = null!;
        public LenhCoBan NgheThuCommand { get; private set; } = null!;
        public LenhCoBan DoiGiaoDienNhanhCommand { get; private set; } = null!;

        public string NhanNutGiaoDien => GiaoDienToi ? "☀️ Sáng" : "🌙 Tối";

        public string ThongBaoCaiDat
        {
            get => _thongBaoCaiDat;
            private set { _thongBaoCaiDat = value; OnPropertyChanged(); }
        }
        public bool GiaoDienToi
        {
            get => _caiDat.GiaoDienToi;
            set
            {
                if (value == _caiDat.GiaoDienToi) return;
                _caiDat.GiaoDienToi = value;
                QuanLyGiaoDien.ApDung(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(NhanNutGiaoDien));
                DanhDauCaiDat();
            }
        }
        public bool BatNhacNen
        {
            get => _caiDat.BatNhacNen;
            set
            {
                if (value == _caiDat.BatNhacNen) return;
                _caiDat.BatNhacNen = value;
                _nhacNen.CapNhatBatNhac(value);
                OnPropertyChanged(); DanhDauCaiDat();
            }
        }
        public double AmLuongNhacNen
        {
            get => _caiDat.AmLuongNhacNen;
            set
            {
                value = CaiDatTroChoi.ChuanHoa(value, 40);
                if (value == _caiDat.AmLuongNhacNen) return;
                _caiDat.AmLuongNhacNen = value;
                _nhacNen.AmLuong = value / 100;
                OnPropertyChanged(); DanhDauCaiDat();
            }
        }
        public bool BatAmThanh
        {
            get => _caiDat.BatAmThanh;
            set
            {
                if (value == _caiDat.BatAmThanh) return;
                _caiDat.BatAmThanh = value;
                _amThanh.CapNhatBatAmThanh(value);
                OnPropertyChanged(); DanhDauCaiDat();
                NgheThuCommand.CapNhatTrangThai();
            }
        }
        public double AmLuongHieuUng
        {
            get => _caiDat.AmLuongHieuUng;
            set
            {
                value = CaiDatTroChoi.ChuanHoa(value, 60);
                if (value == _caiDat.AmLuongHieuUng) return;
                _caiDat.AmLuongHieuUng = value;
                _amThanh.AmLuong = value / 100;
                OnPropertyChanged(); DanhDauCaiDat();
                NgheThuCommand.CapNhatTrangThai();
            }
        }
        public bool BatHieuUngChuyenDong
        {
            get => _caiDat.BatHieuUngChuyenDong;
            set
            {
                if (value == _caiDat.BatHieuUngChuyenDong) return;
                _caiDat.BatHieuUngChuyenDong = value;
                OnPropertyChanged(); DanhDauCaiDat();
                OnPropertyChanged(nameof(HienPhaoGiayKetQua));
            }
        }
        public bool BatShowSom
        {
            get => _caiDat.BatShowSom;
            set
            {
                if (value == _caiDat.BatShowSom) return;
                _caiDat.BatShowSom = value;
                OnPropertyChanged(); DanhDauCaiDat();
            }
        }

        private void KhoiTaoCaiDat()
        {
            _caiDat = CaiDatTroChoi.Doc();
            QuanLyGiaoDien.ApDung(GiaoDienToi);
            _nhacNen.AmLuong = AmLuongNhacNen / 100;
            _nhacNen.CapNhatBatNhac(BatNhacNen, phatNgay: false);
            _amThanh.AmLuong = AmLuongHieuUng / 100;
            _amThanh.CapNhatBatAmThanh(BatAmThanh);
            XemCaiDatCommand = new LenhCoBan(_ => XemCaiDat());
            LuuCaiDatCommand = new LenhCoBan(_ => { if (LuuCaiDat()) VeTrangChu(); });
            KhoiPhucCaiDatCommand = new LenhCoBan(_ => KhoiPhucCaiDat());
            NgheThuCommand = new LenhCoBan(_ => _amThanh.Phat("ghep-dung"),
                _ => BatAmThanh && AmLuongHieuUng > 0);
            DoiGiaoDienNhanhCommand = new LenhCoBan(_ => { GiaoDienToi = !GiaoDienToi; LuuCaiDat(); });
        }

        private void XemCaiDat()
        {
            if (!LaManHinhTrangChu) return;
            ThongBaoCaiDat = "Thay đổi được áp dụng ngay. Bấm Lưu và quay lại để ghi cấu hình.";
            ChuyenManHinh(ManHinh.CaiDat);
        }
        private void DanhDauCaiDat() => ThongBaoCaiDat = "Đã áp dụng. Cài đặt sẽ được lưu khi quay lại hoặc đóng game.";
        private void KhoiPhucCaiDat()
        {
            var macDinh = new CaiDatTroChoi();
            GiaoDienToi = macDinh.GiaoDienToi;
            AmLuongNhacNen = macDinh.AmLuongNhacNen;
            AmLuongHieuUng = macDinh.AmLuongHieuUng;
            BatNhacNen = macDinh.BatNhacNen;
            BatAmThanh = macDinh.BatAmThanh;
            BatHieuUngChuyenDong = macDinh.BatHieuUngChuyenDong;
            BatShowSom = macDinh.BatShowSom;
            DanhDauCaiDat();
        }
        private bool LuuCaiDat()
        {
            try { _caiDat.Luu(); ThongBaoCaiDat = "Đã lưu cài đặt."; return true; }
            catch (Exception loi)
            {
                ThongBaoCaiDat = "Không lưu được cài đặt: " + loi.Message;
                return false;
            }
        }
        // Được gọi cả khi nhấn Thoát lẫn nút X của cửa sổ.
        public void DongUngDung()
        {
            if (_daDong) return;
            _daDong = true;
            _dongHo.Stop();
            _dongHoLatSai.Stop();
            BoCuocKhiDongUngDung();
            DatLaiHoTroChoi();
            LuuCaiDat();
            _nhacNen.Dung();
            _amThanh.Dung();
        }
    }
}
