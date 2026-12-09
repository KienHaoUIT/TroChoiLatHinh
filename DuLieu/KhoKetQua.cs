using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.DuLieu
{
    // Lớp KhoKetQua thực hiện CRUD với SQL Server.
    public class KhoKetQua
    {
        private readonly KetNoiDuLieu _ketNoiDuLieu;

        public KhoKetQua()
        {
            _ketNoiDuLieu = new KetNoiDuLieu();
        }

        // Lưu kết quả hoàn thành vào SQL Server.
        public async Task LuuKetQuaAsync(KetQuaChoi ketQua)
        {
            const string cauLenhSql = @"
                INSERT INTO dbo.KetQuaChoi
                (
                    TenNguoiChoi,
                    KichThuocBan,
                    SoLuotLat,
                    ThoiGianChoi,
                    SoCapTimDuoc,
                    DiemSo,
                    NgayChoi
                )
                VALUES
                (
                    @TenNguoiChoi,
                    @KichThuocBan,
                    @SoLuotLat,
                    @ThoiGianChoi,
                    @SoCapTimDuoc,
                    @DiemSo,
                    @NgayChoi
                );";

            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();

            using SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi);

            // Dùng tham số để truyền dữ liệu an toàn vào câu lệnh SQL.
            lenh.Parameters.Add("@TenNguoiChoi", SqlDbType.NVarChar, 50)
                .Value = ketQua.TenNguoiChoi;

            lenh.Parameters.Add("@KichThuocBan", SqlDbType.Int)
                .Value = ketQua.KichThuocBan;

            lenh.Parameters.Add("@SoLuotLat", SqlDbType.Int)
                .Value = ketQua.SoLuotLat;

            lenh.Parameters.Add("@ThoiGianChoi", SqlDbType.Int)
                .Value = ketQua.ThoiGianChoi;

            lenh.Parameters.Add("@SoCapTimDuoc", SqlDbType.Int)
                .Value = ketQua.SoCapTimDuoc;

            lenh.Parameters.Add("@DiemSo", SqlDbType.Int)
                .Value = ketQua.DiemSo;

            lenh.Parameters.Add("@NgayChoi", SqlDbType.DateTime2)
                .Value = ketQua.NgayChoi;

            await lenh.ExecuteNonQueryAsync();
        }

        // Lọc toàn bộ bảng trước khi lấy tối đa 50 kết quả gần nhất.
        // CHARINDEX tìm chuỗi con theo collation của SQL Server, không coi % và _ là wildcard.
        public async Task<List<KetQuaChoi>> LayDanhSachKetQuaAsync(
            string tuKhoa = "", int kichThuocBan = 0)
        {
            const string cauLenhSql = @"
                SELECT TOP (50)
                    MaKetQua,
                    TenNguoiChoi,
                    KichThuocBan,
                    SoLuotLat,
                    ThoiGianChoi,
                    SoCapTimDuoc,
                    DiemSo,
                    NgayChoi
                FROM dbo.KetQuaChoi
                WHERE (@TuKhoa = N'' OR CHARINDEX(@TuKhoa, TenNguoiChoi) > 0)
                  AND (@KichThuocBan = 0 OR KichThuocBan = @KichThuocBan)
                ORDER BY NgayChoi DESC, MaKetQua DESC;";

            tuKhoa = tuKhoa.Trim();
            if (tuKhoa.Length > 50)
                throw new ArgumentException("Từ khóa không được vượt quá 50 ký tự.");
            if (kichThuocBan != 0 && (kichThuocBan < 2 || kichThuocBan > 6))
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            List<KetQuaChoi> danhSach = new List<KetQuaChoi>();

            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();

            using SqlCommand lenh = new SqlCommand(cauLenhSql, ketNoi);
            lenh.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 50).Value = tuKhoa;
            lenh.Parameters.Add("@KichThuocBan", SqlDbType.Int).Value = kichThuocBan;
            using SqlDataReader docDuLieu = await lenh.ExecuteReaderAsync();

            while (await docDuLieu.ReadAsync())
            {
                KetQuaChoi ketQua = new KetQuaChoi
                {
                    MaKetQua = docDuLieu.GetInt32(0),
                    TenNguoiChoi = docDuLieu.GetString(1),
                    KichThuocBan = docDuLieu.GetInt32(2),
                    SoLuotLat = docDuLieu.GetInt32(3),
                    ThoiGianChoi = docDuLieu.GetInt32(4),
                    SoCapTimDuoc = docDuLieu.GetInt32(5),
                    DiemSo = docDuLieu.GetInt32(6),
                    NgayChoi = docDuLieu.GetDateTime(7)
                };

                danhSach.Add(ketQua);
            }

            return danhSach;
        }
        // Top 10 ván có thành tích tốt nhất trong một chế độ, trên toàn bộ bảng.
        // Khóa chính là tiêu chí cuối để thứ tự ổn định khi mọi thành tích bằng nhau.
        public async Task<List<HangXepHang>> LayBangXepHangAsync(int kichThuocBan)
        {
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            const string sql = @"
                SELECT TOP (10) MaKetQua, TenNguoiChoi, KichThuocBan,
                    SoLuotLat, ThoiGianChoi, SoCapTimDuoc, DiemSo, NgayChoi
                FROM dbo.KetQuaChoi
                WHERE KichThuocBan = @KichThuocBan
                ORDER BY DiemSo DESC, ThoiGianChoi ASC, SoLuotLat ASC, MaKetQua ASC;";

            List<HangXepHang> danhSach = new();
            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            using SqlCommand lenh = new SqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@KichThuocBan", SqlDbType.Int).Value = kichThuocBan;
            using SqlDataReader doc = await lenh.ExecuteReaderAsync();
            while (await doc.ReadAsync())
            {
                danhSach.Add(new HangXepHang
                {
                    ThuHang = danhSach.Count + 1,
                    MaKetQua = doc.GetInt32(0),
                    TenNguoiChoi = doc.GetString(1),
                    KichThuocBan = doc.GetInt32(2),
                    SoLuotLat = doc.GetInt32(3),
                    ThoiGianChoi = doc.GetInt32(4),
                    SoCapTimDuoc = doc.GetInt32(5),
                    DiemSo = doc.GetInt32(6),
                    NgayChoi = doc.GetDateTime(7)
                });
            }
            return danhSach;
        }

        // Tổng hợp toàn bộ kết quả hợp lệ; luôn trả về đủ 5 chế độ, kể cả khi chưa có ván.
        public async Task<List<ThongKeCheDo>> LayThongKeAsync()
        {
            const string sql = @"
                SELECT c.KichThuocBan, COUNT_BIG(k.MaKetQua) AS SoVanChoi,
                    COALESCE(SUM(CAST(k.DiemSo AS BIGINT)), 0) AS TongDiem,
                    COALESCE(SUM(CAST(k.ThoiGianChoi AS BIGINT)), 0) AS TongThoiGian,
                    MAX(k.DiemSo) AS DiemCaoNhat
                FROM (VALUES (2), (3), (4), (5), (6)) AS c(KichThuocBan)
                LEFT JOIN dbo.KetQuaChoi AS k ON k.KichThuocBan = c.KichThuocBan
                GROUP BY c.KichThuocBan
                ORDER BY c.KichThuocBan;";
            List<ThongKeCheDo> danhSach = new();
            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            using SqlCommand lenh = new SqlCommand(sql, ketNoi);
            using SqlDataReader doc = await lenh.ExecuteReaderAsync();
            while (await doc.ReadAsync())
            {
                danhSach.Add(new ThongKeCheDo
                {
                    KichThuocBan = doc.GetInt32(0),
                    SoVanChoi = doc.GetInt64(1),
                    TongDiem = doc.GetInt64(2),
                    TongThoiGian = doc.GetInt64(3),
                    DiemCaoNhat = doc.IsDBNull(4) ? null : doc.GetInt32(4)
                });
            }
            return danhSach;
        }

        // UPDATE: chỉ cho phép sửa tên, không thay đổi thành tích.
        public async Task<bool> CapNhatTenNguoiChoiAsync(int maKetQua, string tenMoi)
        {
            tenMoi = tenMoi.Trim();
            if (tenMoi.Length == 0 || tenMoi.Length > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");

            const string sql = @"UPDATE dbo.KetQuaChoi
                SET TenNguoiChoi = @TenNguoiChoi WHERE MaKetQua = @MaKetQua;";
            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            using SqlCommand lenh = new SqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@TenNguoiChoi", SqlDbType.NVarChar, 50).Value = tenMoi;
            lenh.Parameters.Add("@MaKetQua", SqlDbType.Int).Value = maKetQua;
            return await lenh.ExecuteNonQueryAsync() == 1;
        }

        // DELETE: xóa đúng bản ghi đã chọn bằng khóa chính.
        public async Task<bool> XoaKetQuaAsync(int maKetQua)
        {
            const string sql = "DELETE FROM dbo.KetQuaChoi WHERE MaKetQua = @MaKetQua;";
            using SqlConnection ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            using SqlCommand lenh = new SqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaKetQua", SqlDbType.Int).Value = maKetQua;
            return await lenh.ExecuteNonQueryAsync() == 1;
        }
    }
}
