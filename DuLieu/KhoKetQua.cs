using Npgsql;
using NpgsqlTypes;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.DuLieu
{
    // Lớp KhoKetQua thực hiện CRUD với Supabase (PostgreSQL).
    public class KhoKetQua
    {
        private readonly KetNoiDuLieu _ketNoiDuLieu = new();

        public async Task LuuKetQuaAsync(KetQuaChoi ketQua)
        {
            string loaiCheDo = ChuanHoaLoaiCheDo(ketQua.LoaiCheDo, choPhepRong: false);
            const string sql = @"
                INSERT INTO public.ket_qua_choi
                    (ten_nguoi_choi, kich_thuoc_ban, loai_che_do, so_luot_lat,
                     thoi_gian_choi, so_cap_tim_duoc, diem_so, ngay_choi)
                VALUES
                    (@TenNguoiChoi, @KichThuocBan, @LoaiCheDo, @SoLuotLat,
                     @ThoiGianChoi, @SoCapTimDuoc, @DiemSo, @NgayChoi);";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);

            lenh.Parameters.Add("@TenNguoiChoi", NpgsqlDbType.Text).Value = ketQua.TenNguoiChoi;
            lenh.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = ketQua.KichThuocBan;
            lenh.Parameters.Add("@LoaiCheDo", NpgsqlDbType.Text).Value = loaiCheDo;
            lenh.Parameters.Add("@SoLuotLat", NpgsqlDbType.Integer).Value = ketQua.SoLuotLat;
            lenh.Parameters.Add("@ThoiGianChoi", NpgsqlDbType.Integer).Value = ketQua.ThoiGianChoi;
            lenh.Parameters.Add("@SoCapTimDuoc", NpgsqlDbType.Integer).Value = ketQua.SoCapTimDuoc;
            lenh.Parameters.Add("@DiemSo", NpgsqlDbType.Integer).Value = ketQua.DiemSo;
            // Npgsql yêu cầu UTC cho cột timestamptz.
            lenh.Parameters.Add("@NgayChoi", NpgsqlDbType.TimestampTz).Value = ketQua.NgayChoi.ToUniversalTime();

            await lenh.ExecuteNonQueryAsync();
        }

        // STRPOS(LOWER(...)) tìm chuỗi con không phân biệt hoa thường và coi % _ là ký tự thường.
        public async Task<List<KetQuaChoi>> LayDanhSachKetQuaAsync(
            string tuKhoa = "", int kichThuocBan = 0, string loaiCheDo = "")
        {
            const string sql = @"
                SELECT ma_ket_qua, ten_nguoi_choi, kich_thuoc_ban, loai_che_do, so_luot_lat,
                       thoi_gian_choi, so_cap_tim_duoc, diem_so, ngay_choi
                FROM public.ket_qua_choi
                WHERE (@TuKhoa = '' OR STRPOS(LOWER(ten_nguoi_choi), LOWER(@TuKhoa)) > 0)
                  AND (@KichThuocBan = 0 OR kich_thuoc_ban = @KichThuocBan)
                  AND (@LoaiCheDo = '' OR loai_che_do = @LoaiCheDo)
                ORDER BY ngay_choi DESC, ma_ket_qua DESC
                LIMIT 50;";

            tuKhoa = tuKhoa.Trim();
            loaiCheDo = ChuanHoaLoaiCheDo(loaiCheDo, choPhepRong: true);
            if (tuKhoa.Length > 50)
                throw new ArgumentException("Từ khóa không được vượt quá 50 ký tự.");
            if (kichThuocBan != 0 && (kichThuocBan < 2 || kichThuocBan > 6))
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            var danhSach = new List<KetQuaChoi>();
            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@TuKhoa", NpgsqlDbType.Text).Value = tuKhoa;
            lenh.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = kichThuocBan;
            lenh.Parameters.Add("@LoaiCheDo", NpgsqlDbType.Text).Value = loaiCheDo;

            await using var doc = await lenh.ExecuteReaderAsync();
            while (await doc.ReadAsync())
            {
                danhSach.Add(new KetQuaChoi
                {
                    MaKetQua = doc.GetInt32(0),
                    TenNguoiChoi = doc.GetString(1),
                    KichThuocBan = doc.GetInt32(2),
                    LoaiCheDo = doc.GetString(3),
                    SoLuotLat = doc.GetInt32(4),
                    ThoiGianChoi = doc.GetInt32(5),
                    SoCapTimDuoc = doc.GetInt32(6),
                    DiemSo = doc.GetInt32(7),
                    NgayChoi = doc.GetDateTime(8).ToLocalTime()
                });
            }

            return danhSach;
        }

        public async Task<List<HangXepHang>> LayBangXepHangAsync(int kichThuocBan, string loaiCheDo = "classic")
        {
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));
            loaiCheDo = ChuanHoaLoaiCheDo(loaiCheDo, choPhepRong: false);

            const string sql = @"
                SELECT ma_ket_qua, ten_nguoi_choi, kich_thuoc_ban, loai_che_do, so_luot_lat,
                       thoi_gian_choi, so_cap_tim_duoc, diem_so, ngay_choi
                FROM public.ket_qua_choi
                WHERE kich_thuoc_ban = @KichThuocBan
                  AND loai_che_do = @LoaiCheDo
                ORDER BY diem_so DESC, thoi_gian_choi ASC, so_luot_lat ASC, ma_ket_qua ASC
                LIMIT 10;";

            var danhSach = new List<HangXepHang>();
            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = kichThuocBan;
            lenh.Parameters.Add("@LoaiCheDo", NpgsqlDbType.Text).Value = loaiCheDo;

            await using var doc = await lenh.ExecuteReaderAsync();
            while (await doc.ReadAsync())
            {
                danhSach.Add(new HangXepHang
                {
                    ThuHang = danhSach.Count + 1,
                    MaKetQua = doc.GetInt32(0),
                    TenNguoiChoi = doc.GetString(1),
                    KichThuocBan = doc.GetInt32(2),
                    LoaiCheDo = doc.GetString(3),
                    SoLuotLat = doc.GetInt32(4),
                    ThoiGianChoi = doc.GetInt32(5),
                    SoCapTimDuoc = doc.GetInt32(6),
                    DiemSo = doc.GetInt32(7),
                    NgayChoi = doc.GetDateTime(8).ToLocalTime()
                });
            }

            return danhSach;
        }

        private static string ChuanHoaLoaiCheDo(string? loaiCheDo, bool choPhepRong)
        {
            string chuan = (loaiCheDo ?? string.Empty).Trim().ToLowerInvariant();
            if (chuan.Length == 0)
                return choPhepRong ? string.Empty : "classic";
            if (chuan is "classic" or "time_attack")
                return chuan;
            throw new ArgumentException("Loại chế độ phải là 'classic' hoặc 'time_attack'.");
        }

        public async Task<List<ThongKeCheDo>> LayThongKeAsync()
        {
            const string sql = @"
                SELECT c.kich_thuoc_ban,
                       COUNT(k.ma_ket_qua) AS so_van_choi,
                       COALESCE(SUM(k.diem_so), 0)::BIGINT AS tong_diem,
                       COALESCE(SUM(k.thoi_gian_choi), 0)::BIGINT AS tong_thoi_gian,
                       MAX(k.diem_so) AS diem_cao_nhat
                FROM (VALUES (2), (3), (4), (5), (6)) AS c(kich_thuoc_ban)
                LEFT JOIN public.ket_qua_choi AS k ON k.kich_thuoc_ban = c.kich_thuoc_ban
                GROUP BY c.kich_thuoc_ban
                ORDER BY c.kich_thuoc_ban;";

            var danhSach = new List<ThongKeCheDo>();
            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);

            await using var doc = await lenh.ExecuteReaderAsync();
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

        public async Task<bool> CapNhatTenNguoiChoiAsync(int maKetQua, string tenMoi)
        {
            tenMoi = tenMoi.Trim();
            if (tenMoi.Length == 0 || tenMoi.Length > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");

            const string sql = @"
                UPDATE public.ket_qua_choi
                SET ten_nguoi_choi = @TenNguoiChoi
                WHERE ma_ket_qua = @MaKetQua;";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@TenNguoiChoi", NpgsqlDbType.Text).Value = tenMoi;
            lenh.Parameters.Add("@MaKetQua", NpgsqlDbType.Integer).Value = maKetQua;

            return await lenh.ExecuteNonQueryAsync() == 1;
        }

        public async Task<bool> XoaKetQuaAsync(int maKetQua)
        {
            const string sql = "DELETE FROM public.ket_qua_choi WHERE ma_ket_qua = @MaKetQua;";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaKetQua", NpgsqlDbType.Integer).Value = maKetQua;

            return await lenh.ExecuteNonQueryAsync() == 1;
        }
    }
}
