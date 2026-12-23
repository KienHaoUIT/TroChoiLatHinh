using System.IO;
using System.Text.Json;
using Npgsql;

namespace TroChoiLatHinh.DuLieu
{
    public class KetNoiDuLieu
    {
        public NpgsqlConnection TaoKetNoi()
        {
            // Đọc cấu hình lúc mở kết nối, không ghi cứng thông tin máy chủ trong mã nguồn.
            string duongDan = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using JsonDocument cauHinh = JsonDocument.Parse(File.ReadAllText(duongDan));
            string? chuoi = cauHinh.RootElement.GetProperty("ConnectionStrings")
                .GetProperty("AnimalMemoryDB").GetString();
            if (string.IsNullOrWhiteSpace(chuoi))
                throw new InvalidOperationException("Chưa cấu hình kết nối AnimalMemoryDB.");
            return new NpgsqlConnection(chuoi);
        }
    }
}
