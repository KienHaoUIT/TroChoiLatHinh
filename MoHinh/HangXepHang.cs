namespace TroChoiLatHinh.MoHinh
{
    // Một dòng xếp hạng: dùng lại dữ liệu kết quả, thêm thứ hạng và biểu tượng huy chương.
    public class HangXepHang : KetQuaChoi
    {
        public int ThuHang { get; set; }

        public string ThuHangHienThi => ThuHang switch
        {
            1 => "🥇 1",
            2 => "🥈 2",
            3 => "🥉 3",
            _ => $"#{ThuHang}"
        };
    }
}
