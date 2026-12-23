using System.Threading.Tasks;
using System.Windows;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    // Tách logic lịch sử và thao tác CRUD khỏi logic bàn chơi.
    public partial class TroChoiViewModel
    {
        public LenhBatDongBo LamMoiLichSuCommand { get; }
        public LenhBatDongBo SuaKetQuaCommand { get; }
        public LenhBatDongBo XoaKetQuaCommand { get; }
        public LenhBatDongBo TimKiemLichSuCommand { get; }
        public LenhBatDongBo XoaBoLocLichSuCommand { get; }

        public IReadOnlyList<KeyValuePair<int, string>> CacCheDoLoc { get; } =
            new List<KeyValuePair<int, string>>
            {
                new(0, "Tất cả chế độ"), new(2, "2 × 2"), new(3, "3 × 3"),
                new(4, "4 × 4"), new(5, "5 × 5"), new(6, "6 × 6")
            };

        private string _tuKhoaLichSu = string.Empty;
        public string TuKhoaLichSu
        {
            get => _tuKhoaLichSu;
            set
            {
                if (_tuKhoaLichSu == value) return;
                _tuKhoaLichSu = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private int _cheDoLocLichSu;
        public int CheDoLocLichSu
        {
            get => _cheDoLocLichSu;
            set
            {
                if (_cheDoLocLichSu == value) return;
                _cheDoLocLichSu = value;
                OnPropertyChanged();
            }
        }

        // Bộ lọc đã áp dụng thành công; CRUD và Làm mới dùng đúng bộ lọc này.
        private string _tuKhoaDaApDung = string.Empty;
        private int _cheDoDaApDung;
        public string MoTaBoLocLichSu =>
            $"Đang hiển thị: {(_tuKhoaDaApDung.Length == 0 ? "mọi tên" : "tên chứa «" + _tuKhoaDaApDung + "»")} · " +
            $"{(_cheDoDaApDung == 0 ? "tất cả chế độ" : $"{_cheDoDaApDung} × {_cheDoDaApDung}")} · {DanhSachKetQua.Count} kết quả (tối đa 50).";

        private bool _dangTaiLichSu;
        public bool DangTaiLichSu
        {
            get => _dangTaiLichSu;
            private set
            {
                if (_dangTaiLichSu == value) return;
                _dangTaiLichSu = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CoTheThaoTacLichSu));
                CapNhatLenhLichSu();
            }
        }
        public bool CoTheThaoTacLichSu => !DangTaiLichSu;

        private bool _dangLuuKetQua;
        public bool DangLuuKetQua
        {
            get => _dangLuuKetQua;
            private set
            {
                if (_dangLuuKetQua == value) return;
                _dangLuuKetQua = value;
                OnPropertyChanged();
                ChoiLaiCommand.CapNhatTrangThai();
                MoDauOnlineCommand?.CapNhatTrangThai();
                XemLichSuCommand.CapNhatTrangThai();
                XemBangXepHangCommand.CapNhatTrangThai();
                XemThongKeCommand.CapNhatTrangThai();
                VeTrangChuCommand.CapNhatTrangThai();
            }
        }

        private KetQuaChoi? _ketQuaDangChon;
        public KetQuaChoi? KetQuaDangChon
        {
            get => _ketQuaDangChon;
            set
            {
                if (_ketQuaDangChon == value) return;
                _ketQuaDangChon = value;
                OnPropertyChanged();
                TenNguoiChoiMoi = value?.TenNguoiChoi ?? string.Empty;
                CapNhatLenhLichSu();
            }
        }

        private string _tenNguoiChoiMoi = string.Empty;
        public string TenNguoiChoiMoi
        {
            get => _tenNguoiChoiMoi;
            set
            {
                if (_tenNguoiChoiMoi == value) return;
                _tenNguoiChoiMoi = value ?? string.Empty;
                OnPropertyChanged();
                SuaKetQuaCommand.CapNhatTrangThai();
            }
        }

        private bool CoTheSuaKetQua() => !DangTaiLichSu && KetQuaDangChon != null
            && TenNguoiChoiMoi.Trim().Length is > 0 and <= 50
            && TenNguoiChoiMoi.Trim() != KetQuaDangChon.TenNguoiChoi;

        private void CapNhatLenhLichSu()
        {
            XemLichSuCommand.CapNhatTrangThai();
            XemBangXepHangCommand.CapNhatTrangThai();
            XemThongKeCommand.CapNhatTrangThai();
            LamMoiLichSuCommand.CapNhatTrangThai();
            TimKiemLichSuCommand.CapNhatTrangThai();
            XoaBoLocLichSuCommand.CapNhatTrangThai();
            SuaKetQuaCommand.CapNhatTrangThai();
            XoaKetQuaCommand.CapNhatTrangThai();
            QuayLaiCommand.CapNhatTrangThai();
            VeTrangChuCommand.CapNhatTrangThai();
        }

        private async Task XemLichSuAsync()
        {
            LaManHinhTrangChu = false;
            LaManHinhChoi = false;
            LaManHinhKetQua = false;
            LaManHinhBangXepHang = false;
            LaManHinhThongKe = false;
            LaManHinhDauOnline = false;
            LaManHinhLichSu = true;
            _nhacNen.PhatNgauNhien();
            await LamMoiLichSuAsync();
        }

        // Chỉ thay danh sách sau khi SELECT thành công; khi lỗi giữ dữ liệu cũ.
        private Task<int> NapLichSuAsync() => NapLichSuAsync(_tuKhoaDaApDung, _cheDoDaApDung);

        private async Task<int> NapLichSuAsync(string tuKhoa, int cheDo)
        {
            var danhSach = await _khoKetQua.LayDanhSachKetQuaAsync(tuKhoa, cheDo);
            KetQuaDangChon = null;
            DanhSachKetQua.Clear();
            foreach (var item in danhSach) DanhSachKetQua.Add(item);
            _tuKhoaDaApDung = tuKhoa;
            _cheDoDaApDung = cheDo;
            OnPropertyChanged(nameof(MoTaBoLocLichSu));
            return danhSach.Count;
        }

        private Task LamMoiLichSuAsync() => TaiLichSuTheoBoLocAsync(_tuKhoaDaApDung, _cheDoDaApDung);

        private Task TimKiemLichSuAsync() => TaiLichSuTheoBoLocAsync(TuKhoaLichSu.Trim(), CheDoLocLichSu);

        private async Task XoaBoLocLichSuAsync()
        {
            if (DangTaiLichSu) return;
            TuKhoaLichSu = string.Empty;
            CheDoLocLichSu = 0;
            await TaiLichSuTheoBoLocAsync(string.Empty, 0);
        }

        private async Task TaiLichSuTheoBoLocAsync(string tuKhoa, int cheDo)
        {
            if (DangTaiLichSu) return;
            DangTaiLichSu = true;
            ThongBaoLichSu = "Đang tải lịch sử...";
            try
            {
                int soLuong = await NapLichSuAsync(tuKhoa, cheDo);
                ThongBaoLichSu = soLuong == 0 ? "Không tìm thấy kết quả phù hợp."
                    : $"Đã tải {soLuong} kết quả phù hợp gần nhất.";
            }
            catch (Exception loi)
            {
                ThongBaoLichSu = "Không tải được lịch sử: " + loi.Message;
            }
            finally { DangTaiLichSu = false; }
        }

        private async Task SuaKetQuaAsync()
        {
            if (!CoTheSuaKetQua()) return;
            int ma = KetQuaDangChon!.MaKetQua;
            string tenMoi = TenNguoiChoiMoi.Trim();
            DangTaiLichSu = true;
            bool daCapNhat = false;
            try
            {
                daCapNhat = await _khoKetQua.CapNhatTenNguoiChoiAsync(ma, tenMoi);
                await NapLichSuAsync();
                ThongBaoLichSu = daCapNhat ? "Đã cập nhật tên người chơi."
                    : "Bản ghi không còn tồn tại.";
            }
            catch (Exception loi)
            {
                ThongBaoLichSu = (daCapNhat ? "Đã cập nhật nhưng không tải lại được lịch sử: "
                    : "Không cập nhật được: ") + loi.Message;
            }
            finally { DangTaiLichSu = false; }
        }

        private async Task XoaKetQuaAsync()
        {
            if (DangTaiLichSu || KetQuaDangChon == null) return;
            int ma = KetQuaDangChon.MaKetQua;
            if (MessageBox.Show($"Xóa kết quả của {KetQuaDangChon.TenNguoiChoi}? Thao tác không thể hoàn tác.",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                MessageBoxResult.No) != MessageBoxResult.Yes) return;

            DangTaiLichSu = true;
            bool daXoa = false;
            try
            {
                daXoa = await _khoKetQua.XoaKetQuaAsync(ma);
                await NapLichSuAsync();
                ThongBaoLichSu = daXoa ? "Đã xóa kết quả đã chọn."
                    : "Bản ghi không còn tồn tại.";
            }
            catch (Exception loi)
            {
                ThongBaoLichSu = (daXoa ? "Đã xóa nhưng không tải lại được lịch sử: "
                    : "Không xóa được: ") + loi.Message;
            }
            finally { DangTaiLichSu = false; }
        }
    }
}
