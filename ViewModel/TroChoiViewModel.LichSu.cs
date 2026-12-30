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
                new(0, "Tất cả kích thước"), new(2, "2 × 2"), new(3, "3 × 3"),
                new(4, "4 × 4"), new(5, "5 × 5"), new(6, "6 × 6")
            };

        public IReadOnlyList<KeyValuePair<string, string>> CacLoaiCheDoLoc { get; } =
            new List<KeyValuePair<string, string>>
            {
                new("", "Tất cả luật chơi"),
                new("classic", "🎮 Classic"),
                new("time_attack", "⚡ Time Attack")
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

        private string _loaiCheDoLocLichSu = string.Empty;
        public string LoaiCheDoLocLichSu
        {
            get => _loaiCheDoLocLichSu;
            set
            {
                string chuan = value ?? string.Empty;
                if (_loaiCheDoLocLichSu == chuan) return;
                _loaiCheDoLocLichSu = chuan;
                OnPropertyChanged();
            }
        }

        // Bộ lọc đã áp dụng thành công; CRUD và Làm mới dùng đúng bộ lọc này.
        private string _tuKhoaDaApDung = string.Empty;
        private int _cheDoDaApDung;
        private string _loaiCheDoDaApDung = string.Empty;
        public string MoTaBoLocLichSu =>
            $"Đang hiển thị: {(_tuKhoaDaApDung.Length == 0 ? "mọi tên" : "tên chứa «" + _tuKhoaDaApDung + "»")} · " +
            $"{(_cheDoDaApDung == 0 ? "mọi kích thước" : $"{_cheDoDaApDung} × {_cheDoDaApDung}")} · " +
            $"{(_loaiCheDoDaApDung == "time_attack" ? "Time Attack" : _loaiCheDoDaApDung == "classic" ? "Classic" : "mọi luật chơi")} · " +
            $"{DanhSachKetQua.Count} kết quả (tối đa 50).";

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
            ChuyenManHinh(ManHinh.LichSu);
            await LamMoiLichSuAsync();
        }

        // Chỉ thay danh sách sau khi SELECT thành công; khi lỗi giữ dữ liệu cũ.
        private Task<int> NapLichSuAsync() => NapLichSuAsync(_tuKhoaDaApDung, _cheDoDaApDung, _loaiCheDoDaApDung);

        private async Task<int> NapLichSuAsync(string tuKhoa, int cheDo, string loaiCheDo)
        {
            var danhSach = await _khoKetQua.LayDanhSachKetQuaAsync(tuKhoa, cheDo, loaiCheDo);
            KetQuaDangChon = null;
            DanhSachKetQua.Clear();
            foreach (var item in danhSach) DanhSachKetQua.Add(item);
            _tuKhoaDaApDung = tuKhoa;
            _cheDoDaApDung = cheDo;
            _loaiCheDoDaApDung = loaiCheDo;
            OnPropertyChanged(nameof(MoTaBoLocLichSu));
            return danhSach.Count;
        }

        private Task LamMoiLichSuAsync() => TaiLichSuTheoBoLocAsync(_tuKhoaDaApDung, _cheDoDaApDung, _loaiCheDoDaApDung);

        private Task TimKiemLichSuAsync() => TaiLichSuTheoBoLocAsync(TuKhoaLichSu.Trim(), CheDoLocLichSu, LoaiCheDoLocLichSu);

        private async Task XoaBoLocLichSuAsync()
        {
            if (DangTaiLichSu) return;
            TuKhoaLichSu = string.Empty;
            CheDoLocLichSu = 0;
            LoaiCheDoLocLichSu = string.Empty;
            await TaiLichSuTheoBoLocAsync(string.Empty, 0, string.Empty);
        }

        private async Task TaiLichSuTheoBoLocAsync(string tuKhoa, int cheDo, string loaiCheDo)
        {
            if (DangTaiLichSu) return;
            DangTaiLichSu = true;
            ThongBaoLichSu = "Đang tải lịch sử...";
            try
            {
                int soLuong = await NapLichSuAsync(tuKhoa, cheDo, loaiCheDo);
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
