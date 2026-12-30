using System;
using System.IO;
using System.Windows.Media;

namespace TroChoiLatHinh
{
    // Một kênh âm thanh riêng, không ngắt nhạc nền. Âm mới thay thế âm cũ.
    public class QuanLyAmThanh
    {
        private readonly MediaPlayer _phat = new();
        public bool BatAmThanh { get; private set; } = true;
        private double _amLuong = 0.6;
        public double AmLuong
        {
            get => _amLuong;
            set
            {
                _amLuong = Math.Clamp(value, 0, 1);
                _phat.Volume = _amLuong;
            }
        }

        public void CapNhatBatAmThanh(bool bat)
        {
            BatAmThanh = bat;
            if (!bat) Dung();
        }

        public void Phat(string tenTep)
        {
            if (!BatAmThanh || AmLuong <= 0) return;
            try
            {
                string thuMuc = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "TaiNguyen", "AmThanh", "HieuUng");
                string tep = Path.Combine(thuMuc, tenTep + ".wav");
                if (!File.Exists(tep)) tep = Path.Combine(thuMuc, tenTep + ".mp3");
                if (!File.Exists(tep)) return;
                double amLuong = AmLuong;
                _phat.Close();
                _phat.Open(new Uri(tep, UriKind.Absolute));
                _phat.Volume = amLuong;
                _phat.Play();
            }
            catch (Exception) { /* Âm thanh lỗi không ảnh hưởng trò chơi. */ }
        }

        public void Dung() => _phat.Close();
    }
}
