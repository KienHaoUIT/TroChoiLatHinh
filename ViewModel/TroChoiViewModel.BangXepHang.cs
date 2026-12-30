using System.Collections.ObjectModel;
using System.Threading.Tasks;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    public partial class TroChoiViewModel
    {
        public ObservableCollection<HangXepHang> DanhSachXepHang { get; } = new();
        public LenhBatDongBo XemBangXepHangCommand { get; }
        public LenhBatDongBo LamMoiBangXepHangCommand { get; }

        public IReadOnlyList<KeyValuePair<int, string>> CacCheDoXepHang { get; } =
            new List<KeyValuePair<int, string>>
            {
                new(2, "2 × 2 - Dễ"), new(3, "3 × 3 - Vừa"),
                new(4, "4 × 4 - Khó"), new(5, "5 × 5 - Cao thủ"),
                new(6, "6 × 6 - Chiến thần")
            };

        public IReadOnlyList<KeyValuePair<string, string>> CacLoaiCheDoXepHang { get; } =
            new List<KeyValuePair<string, string>>
            {
                new("classic", "🎮 Classic"),
                new("time_attack", "⚡ Time Attack")
            };

        private int _cheDoXepHang = 2;
        public int CheDoXepHang
        {
            get => _cheDoXepHang;
            set
            {
                if (value is < 2 or > 6 || _cheDoXepHang == value || DangTaiBangXepHang) return;
                _cheDoXepHang = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TieuDeXepHang));
                // Tự tải khi đổi chế độ trên màn hình xếp hạng.
                if (LaManHinhBangXepHang) _ = TaiBangXepHangAsync();
            }
        }

        private string _loaiCheDoXepHang = "classic";
        public string LoaiCheDoXepHang
        {
            get => _loaiCheDoXepHang;
            set
            {
                string chuan = value == "time_attack" ? "time_attack" : "classic";
                if (_loaiCheDoXepHang == chuan || DangTaiBangXepHang) return;
                _loaiCheDoXepHang = chuan;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TieuDeXepHang));
                if (LaManHinhBangXepHang) _ = TaiBangXepHangAsync();
            }
        }

        public string TieuDeXepHang =>
            $"TOP 10 • {(LoaiCheDoXepHang == "time_attack" ? "Time Attack" : "Classic")} • {CheDoXepHang} × {CheDoXepHang}";

        private bool _dangTaiBangXepHang;
        public bool DangTaiBangXepHang
        {
            get => _dangTaiBangXepHang;
            private set
            {
                if (_dangTaiBangXepHang == value) return;
                _dangTaiBangXepHang = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CoTheThaoTacBangXepHang));
                XemBangXepHangCommand.CapNhatTrangThai();
                XemLichSuCommand.CapNhatTrangThai();
                XemThongKeCommand.CapNhatTrangThai();
                LamMoiBangXepHangCommand.CapNhatTrangThai();
                QuayLaiCommand.CapNhatTrangThai();
                VeTrangChuCommand.CapNhatTrangThai();
            }
        }
        public bool CoTheThaoTacBangXepHang => !DangTaiBangXepHang;

        private string _thongBaoBangXepHang = string.Empty;
        public string ThongBaoBangXepHang
        {
            get => _thongBaoBangXepHang;
            private set
            {
                if (_thongBaoBangXepHang == value) return;
                _thongBaoBangXepHang = value;
                OnPropertyChanged();
            }
        }

        private async Task XemBangXepHangAsync()
        {
            if (DangTaiBangXepHang || DangTaiLichSu || DangLuuKetQua) return;
            CheDoXepHang = KichThuocBan;
            LoaiCheDoXepHang = _dangTimeAttack ? "time_attack" : "classic";
            ChuyenManHinh(ManHinh.BangXepHang);
            await TaiBangXepHangAsync();
        }

        private async Task TaiBangXepHangAsync()
        {
            if (DangTaiBangXepHang || !LaManHinhBangXepHang) return;
            DangTaiBangXepHang = true;
            DanhSachXepHang.Clear(); // Không hiển thị nhầm dữ liệu của chế độ cũ.
            ThongBaoBangXepHang = "Đang tải bảng xếp hạng...";
            try
            {
                var danhSach = await _khoKetQua.LayBangXepHangAsync(CheDoXepHang, LoaiCheDoXepHang);
                foreach (var item in danhSach) DanhSachXepHang.Add(item);
                ThongBaoBangXepHang = danhSach.Count == 0
                    ? "Chưa có kết quả ở chế độ này. Hãy hoàn thành một ván chơi!"
                    : $"Đã tải {danhSach.Count}/10 kết quả tốt nhất.";
            }
            catch (Exception loi)
            {
                ThongBaoBangXepHang = "Không tải được bảng xếp hạng. Hãy kiểm tra kết nối Supabase và thử Làm mới. Chi tiết: " + loi.Message;
            }
            finally { DangTaiBangXepHang = false; }
        }
    }
}
