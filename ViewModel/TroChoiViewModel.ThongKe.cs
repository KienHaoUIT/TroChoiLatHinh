using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    public partial class TroChoiViewModel
    {
        public ObservableCollection<ThongKeCheDo> DanhSachThongKe { get; } = new();
        public LenhBatDongBo XemThongKeCommand { get; }
        public LenhBatDongBo LamMoiThongKeCommand { get; }

        private bool _laManHinhThongKe;
        public bool LaManHinhThongKe
        {
            get => _laManHinhThongKe;
            private set
            {
                if (_laManHinhThongKe == value) return;
                _laManHinhThongKe = value;
                OnPropertyChanged();
                LamMoiThongKeCommand.CapNhatTrangThai();
            }
        }

        private bool _dangTaiThongKe;
        public bool DangTaiThongKe
        {
            get => _dangTaiThongKe;
            private set
            {
                if (_dangTaiThongKe == value) return;
                _dangTaiThongKe = value;
                OnPropertyChanged();
                XemThongKeCommand.CapNhatTrangThai();
                XemLichSuCommand.CapNhatTrangThai();
                XemBangXepHangCommand.CapNhatTrangThai();
                LamMoiThongKeCommand.CapNhatTrangThai();
                QuayLaiCommand.CapNhatTrangThai();
                VeTrangChuCommand.CapNhatTrangThai();
            }
        }

        private bool _daTaiThongKe;
        public bool DaTaiThongKe
        {
            get => _daTaiThongKe;
            private set { _daTaiThongKe = value; OnPropertyChanged(); }
        }

        private string _thongBaoThongKe = string.Empty;
        public string ThongBaoThongKe
        {
            get => _thongBaoThongKe;
            private set { _thongBaoThongKe = value; OnPropertyChanged(); }
        }

        private long TongVan => DanhSachThongKe.Sum(x => x.SoVanChoi);
        public string TongVanHienThi => DaTaiThongKe ? TongVan.ToString("N0") : "—";
        // Trung bình có trọng số theo số ván, không lấy trung bình của 5 trung bình nhóm.
        public string DiemTrungBinhTongHienThi => DaTaiThongKe && TongVan > 0
            ? ((decimal)DanhSachThongKe.Sum(x => x.TongDiem) / TongVan).ToString("N1") : "—";
        public string DiemCaoNhatTongHienThi => DaTaiThongKe
            ? DanhSachThongKe.Select(x => x.DiemCaoNhat).DefaultIfEmpty().Max()?.ToString("N0") ?? "—" : "—";
        public string ThoiGianTrungBinhTongHienThi => DaTaiThongKe && TongVan > 0
            ? ((decimal)DanhSachThongKe.Sum(x => x.TongThoiGian) / TongVan).ToString("N1") : "—";

        private void CapNhatChiSoThongKe()
        {
            OnPropertyChanged(nameof(TongVanHienThi));
            OnPropertyChanged(nameof(DiemTrungBinhTongHienThi));
            OnPropertyChanged(nameof(DiemCaoNhatTongHienThi));
            OnPropertyChanged(nameof(ThoiGianTrungBinhTongHienThi));
        }

        private async Task XemThongKeAsync()
        {
            if (!LaManHinhTrangChu || DangTaiThongKe || DangTaiLichSu || DangTaiBangXepHang || DangLuuKetQua) return;
            LaManHinhTrangChu = false;
            LaManHinhChoi = false;
            LaManHinhKetQua = false;
            LaManHinhLichSu = false;
            LaManHinhBangXepHang = false;
            LaManHinhDauOnline = false;
            LaManHinhThongKe = true;
            _nhacNen.PhatNgauNhien();
            await TaiThongKeAsync();
        }

        private async Task TaiThongKeAsync()
        {
            if (!LaManHinhThongKe || DangTaiThongKe) return;
            DangTaiThongKe = true;
            DaTaiThongKe = false;
            DanhSachThongKe.Clear();
            CapNhatChiSoThongKe();
            ThongBaoThongKe = "Đang tải thống kê từ Supabase...";
            try
            {
                var danhSach = await _khoKetQua.LayThongKeAsync();
                // Cột lớn nhất cao 144 DIP, các cột khác theo tỷ lệ số ván.
                long lonNhat = danhSach.Max(x => x.SoVanChoi);
                foreach (var item in danhSach)
                {
                    item.ChieuCaoCot = lonNhat == 0 ? 0 : 144.0 * item.SoVanChoi / lonNhat;
                    DanhSachThongKe.Add(item);
                }
                DaTaiThongKe = true;
                CapNhatChiSoThongKe();
                ThongBaoThongKe = TongVan == 0
                    ? "Chưa có ván chơi đã lưu. Hãy hoàn thành một ván rồi làm mới."
                    : $"Đã thống kê {TongVan:N0} ván đã lưu thuộc 5 chế độ.";
            }
            catch (Exception loi)
            {
                DanhSachThongKe.Clear();
                DaTaiThongKe = false;
                CapNhatChiSoThongKe();
                ThongBaoThongKe = "Không tải được thống kê. Kiểm tra kết nối Supabase rồi bấm Làm mới. Chi tiết: " + loi.Message;
            }
            finally { DangTaiThongKe = false; }
        }
    }
}
