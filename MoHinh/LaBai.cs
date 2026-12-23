using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TroChoiLatHinh.MoHinh
{
    // Lớp LaBai đại diện cho một ô trên bàn chơi.
    // Ô có thể là lá bài bình thường hoặc ô trang trí ở giữa bàn lẻ.
    public class LaBai : INotifyPropertyChanged
    {
        // Mã định danh riêng của lá bài.
        public int MaLaBai { get; set; }

        // Hai lá bài có cùng MaCap thì thuộc một cặp.
        public int MaCap { get; set; }

        // Đánh dấu ô trang trí, không tham gia ghép cặp.
        public bool LaTrangTri { get; set; }

        // Cài đặt chuyển động được chốt khi tạo bàn mới.
        public bool BatHieuUng { get; set; } = true;

        // Ở chế độ Time Attack 6x6 (Master), thẻ đã ghép sẽ ẩn khỏi bàn chơi nhưng giữ nguyên vị trí lưới.
        public bool AnKhiDaGhep { get; set; }

        // Ô trang trí không được phép lật.
        public bool CoTheLat => !LaTrangTri;

        // Tên động vật dùng để tìm file ảnh (ví dụ "lion" -> lion.png).
        public string TenDongVat { get; set; } = string.Empty;

        // Đường dẫn ảnh động vật do ViewModel gán sau khi dò đuôi .png/.jpg.
        public string DuongDanAnh { get; set; } = string.Empty;

        private bool _daLat;

        // Cho biết lá bài đã được lật lên hay chưa.
        public bool DaLat
        {
            get => _daLat;
            set
            {
                if (_daLat != value)
                {
                    _daLat = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NoiDungHienThi));
                    OnPropertyChanged(nameof(HienThiAnh));
                    OnPropertyChanged(nameof(HienThiChu));
                }
            }
        }

        private bool _dangGoiY;
        // Viền vàng phân biệt thẻ gợi ý với thẻ đã ghép.
        public bool DangGoiY
        {
            get => _dangGoiY;
            set
            {
                if (_dangGoiY == value) return;
                _dangGoiY = value;
                OnPropertyChanged();
            }
        }

        private bool _dangBiDoiCho;

        // Viền tím nổi bật tạm thời khi thẻ bị tráo vị trí trong chế độ Time Attack.
        public bool DangBiDoiCho
        {
            get => _dangBiDoiCho;
            set
            {
                if (_dangBiDoiCho == value) return;
                _dangBiDoiCho = value;
                OnPropertyChanged();
            }
        }

        private bool _ghepSai;

        // Trạng thái phản hồi tạm thời, chỉ bật cho hai lá không cùng cặp.
        public bool GhepSai
        {
            get => _ghepSai;
            set
            {
                if (_ghepSai == value) return;
                _ghepSai = value;
                OnPropertyChanged();
            }
        }

        private bool _daGhep;

        // Cho biết lá bài đã tìm được cặp hay chưa.
        public bool DaGhep
        {
            get => _daGhep;
            set
            {
                if (_daGhep != value)
                {
                    _daGhep = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NoiDungHienThi));
                    OnPropertyChanged(nameof(HienThiAnh));
                    OnPropertyChanged(nameof(HienThiChu));
                }
            }
        }

        // Mặt ngửa hiện ảnh động vật; mặt úp và ô trang trí hiện chữ.
        public bool HienThiAnh => !LaTrangTri && !string.IsNullOrEmpty(DuongDanAnh) && (DaLat || DaGhep);
        public bool HienThiChu => !HienThiAnh;

        // Ô trang trí hiện dấu chân; lá bài úp hiện dấu hỏi.
        public string NoiDungHienThi => LaTrangTri ? "🐾" : (DaLat || DaGhep) && string.IsNullOrEmpty(DuongDanAnh) ? TenDongVat : "❔";

        // Đổi nội dung lá bài tại chỗ (tránh xáo trộn ObservableCollection làm giật container WPF).
        public void DoiNoiDung(int maCap, string tenDongVat, string duongDanAnh)
        {
            MaCap = maCap;
            TenDongVat = tenDongVat;
            DuongDanAnh = duongDanAnh;
            OnPropertyChanged(nameof(MaCap));
            OnPropertyChanged(nameof(TenDongVat));
            OnPropertyChanged(nameof(DuongDanAnh));
            OnPropertyChanged(nameof(HienThiAnh));
            OnPropertyChanged(nameof(HienThiChu));
            OnPropertyChanged(nameof(NoiDungHienThi));
        }

        // Sự kiện thông báo khi thuộc tính thay đổi.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Gửi thông báo để WPF cập nhật giao diện thông qua Binding.
        protected void OnPropertyChanged(
            [CallerMemberName] string? tenThuocTinh = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(tenThuocTinh));
        }
    }
}
