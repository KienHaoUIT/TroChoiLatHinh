using System;
using System.IO;
using System.Linq;
using System.Windows.Media;

namespace TroChoiLatHinh
{
    // Quản lý nhạc nền: phát ngẫu nhiên một file khi đổi màn hình,
    // và khi hết bài thì phát tiếp một file ngẫu nhiên khác.
    public class QuanLyNhacNen
    {
        private readonly MediaPlayer _nguoiPhat = new MediaPlayer();
        private readonly Random _ngauNhien = new Random();
        private readonly string[] _danhSachNhac;
        private string? _tepDangPhat;

        // Âm lượng phát từ 0.0 đến 1.0.
        private double _amLuong = 0.4;
        public double AmLuong
        {
            get => _amLuong;
            set
            {
                _amLuong = Math.Clamp(value, 0, 1);
                _nguoiPhat.Volume = _amLuong;
            }
        }

        public bool BatNhac { get; private set; } = true;

        public void CapNhatBatNhac(bool bat, bool phatNgay = true)
        {
            if (BatNhac == bat) return;
            BatNhac = bat;
            if (!bat) _nguoiPhat.Close();
            else if (phatNgay) PhatNgauNhien();
        }

        public QuanLyNhacNen()
        {
            _nguoiPhat.Volume = 0.4;
            string thuMucNhac = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TaiNguyen", "AmThanh");

            _danhSachNhac = Directory.Exists(thuMucNhac)
                ? Directory.GetFiles(thuMucNhac, "*.mp3")
                    .Concat(Directory.GetFiles(thuMucNhac, "*.wav"))
                    .Concat(Directory.GetFiles(thuMucNhac, "*.wma"))
                    .ToArray()
                : Array.Empty<string>();

            // Hết bài thì tự phát ngẫu nhiên một file khác.
            _nguoiPhat.MediaEnded += (s, e) => PhatNgauNhien();
        }

        // Phát ngẫu nhiên một file nhạc trong thư mục.
        public void PhatNgauNhien()
        {
            if (!BatNhac) return;
            try
            {
                string? tep = ChonTepNgauNhien();
                if (tep == null) return;
                _nguoiPhat.Open(new Uri(tep, UriKind.Absolute));
                _nguoiPhat.Volume = AmLuong;
                _nguoiPhat.Play();
            }
            catch
            {
                // Bỏ qua file bị lỗi để không làm hỏng trò chơi.
            }
        }

        // Dừng nhạc (gọi khi thoát ứng dụng).
        public void Dung()
        {
            BatNhac = false;
            _nguoiPhat.Close();
        }

        private string? ChonTepNgauNhien()
        {
            if (_danhSachNhac.Length == 0)
            {
                return null;
            }

            // Cố gắng chọn file khác với file đang phát.
            string? tep = null;
            for (int i = 0; i < 5; i++)
            {
                tep = _danhSachNhac[_ngauNhien.Next(_danhSachNhac.Length)];
                if (!string.Equals(
                        tep,
                        _tepDangPhat,
                        StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }

            _tepDangPhat = tep;
            return tep;
        }
    }
}
