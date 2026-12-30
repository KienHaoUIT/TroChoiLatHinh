namespace TroChoiLatHinh.MoHinh
{
    // Lớp KetQuaChoi lưu kết quả của một lần chơi.
    public class KetQuaChoi
    {
        public int MaKetQua { get; set; }

        // Tên người chơi.
        public string TenNguoiChoi { get; set; } = string.Empty;

        // Kích thước bàn: 2 đến 6.
        public int KichThuocBan { get; set; }

        // Loại chế độ chơi: "classic" hoặc "time_attack".
        public string LoaiCheDo { get; set; } = "classic";

        // Tổng số lượt lật hai lá bài.
        public int SoLuotLat { get; set; }

        // Thời gian hoàn thành, tính bằng giây.
        public int ThoiGianChoi { get; set; }

        // Tổng số cặp động vật đã tìm được.
        public int SoCapTimDuoc { get; set; }

        // Điểm số đạt được.
        public int DiemSo { get; set; }

        // Ngày và giờ hoàn thành.
        public DateTime NgayChoi { get; set; }

        // Hiển thị chế độ chơi trong bảng lịch sử.
        public string CheDoHienThi => $"{KichThuocBan} × {KichThuocBan}";

        public string LoaiCheDoHienThi => LoaiCheDo == "time_attack" ? "⚡ Time Attack" : "🎮 Classic";

        public string ThoiGianHienThi =>
            TimeSpan.FromSeconds(ThoiGianChoi).ToString(@"mm\:ss");

        public string NgayChoiHienThi =>
            NgayChoi.ToString("dd/MM/yyyy HH:mm");
    }
}
