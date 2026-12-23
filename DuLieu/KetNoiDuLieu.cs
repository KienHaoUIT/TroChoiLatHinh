using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace TroChoiLatHinh.DuLieu
{
    public class KetNoiDuLieu
    {
        private static readonly object _khoa = new();
        private static volatile string? _chuoiKetNoi;

        public SqlConnection TaoKetNoi() => new SqlConnection(LayChuoiKetNoi());

        // Đọc cấu hình một lần rồi giữ lại; chỉ lưu khi đọc thành công.
        // appsettings.local.json (không commit) được ưu tiên để mỗi thành viên dùng SQL Server của máy mình.
        private static string LayChuoiKetNoi()
        {
            string? daLuu = _chuoiKetNoi;
            if (daLuu != null) return daLuu;

            lock (_khoa)
            {
                if (_chuoiKetNoi != null) return _chuoiKetNoi;

                string thuMuc = AppContext.BaseDirectory;
                string? chuoi = DocChuoi(Path.Combine(thuMuc, "appsettings.local.json"))
                    ?? DocChuoi(Path.Combine(thuMuc, "appsettings.json"));
                if (string.IsNullOrWhiteSpace(chuoi))
                    throw new InvalidOperationException("Chưa cấu hình kết nối AnimalMemoryDB.");

                _chuoiKetNoi = chuoi;
                return chuoi;
            }
        }

        private static string? DocChuoi(string duongDan)
        {
            if (!File.Exists(duongDan)) return null;
            using JsonDocument cauHinh = JsonDocument.Parse(File.ReadAllText(duongDan));
            if (cauHinh.RootElement.TryGetProperty("ConnectionStrings", out JsonElement danhSach)
                && danhSach.TryGetProperty("AnimalMemoryDB", out JsonElement giaTri)
                && giaTri.ValueKind == JsonValueKind.String)
            {
                string? chuoi = giaTri.GetString();
                return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi;
            }
            return null;
        }
    }
}
