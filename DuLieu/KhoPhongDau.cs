using Npgsql;
using NpgsqlTypes;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.DuLieu
{
    // Truy cập bảng public.phong_dau trên Supabase cho chế độ đấu 1 vs 1.
    public class KhoPhongDau
    {
        private const string CotPhong = @"
            ma_phong, kich_thuoc_ban, seed_ban, trang_thai,
            ten_nguoi_1, so_cap_1, so_luot_1, thoi_gian_ms_1, bo_cuoc_1,
            ten_nguoi_2, so_cap_2, so_luot_2, thoi_gian_ms_2, bo_cuoc_2,
            nguoi_thang, nguoi_thua, ngay_tao";

        private readonly KetNoiDuLieu _ketNoiDuLieu = new();

        public async Task<PhongDau> TaoPhongAsync(string tenNguoi1, int kichThuocBan, int seedBan)
        {
            tenNguoi1 = tenNguoi1.Trim();
            if (tenNguoi1.Length is 0 or > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            string sql = $@"
                INSERT INTO public.phong_dau (ma_phong, kich_thuoc_ban, seed_ban, ten_nguoi_1)
                VALUES (@MaPhong, @KichThuocBan, @SeedBan, @TenNguoi1)
                RETURNING {CotPhong};";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();

            for (int lan = 0; lan < 5; lan++)
            {
                string maPhong = Random.Shared.Next(100000, 1000000).ToString();
                try
                {
                    await using var lenh = new NpgsqlCommand(sql, ketNoi);
                    lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                    lenh.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = kichThuocBan;
                    lenh.Parameters.Add("@SeedBan", NpgsqlDbType.Integer).Value = seedBan;
                    lenh.Parameters.Add("@TenNguoi1", NpgsqlDbType.Text).Value = tenNguoi1;

                    await using var doc = await lenh.ExecuteReaderAsync();
                    if (await doc.ReadAsync()) return DocPhong(doc);
                }
                catch (PostgresException loi) when (loi.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                    // Trùng mã phòng ngẫu nhiên, thử sinh mã khác.
                }
            }

            throw new InvalidOperationException("Không tạo được mã phòng mới, vui lòng thử lại.");
        }

        // Khóa dòng nguyên tử: chỉ 1 khách được phép vào phòng đang chờ.
        public async Task<PhongDau?> VaoPhongAsync(string maPhong, string tenNguoi2)
        {
            maPhong = maPhong.Trim();
            tenNguoi2 = tenNguoi2.Trim();
            if (maPhong.Length != 6)
                throw new ArgumentException("Mã phòng phải gồm đúng 6 chữ số.");
            if (tenNguoi2.Length is 0 or > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");

            string sql = $@"
                UPDATE public.phong_dau
                SET ten_nguoi_2 = @TenNguoi2,
                    trang_thai = 'dang_choi'
                WHERE ma_phong = @MaPhong
                  AND trang_thai = 'cho'
                  AND ten_nguoi_2 IS NULL
                RETURNING {CotPhong};";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@TenNguoi2", NpgsqlDbType.Text).Value = tenNguoi2;

            await using var doc = await lenh.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocPhong(doc) : null;
        }

        public async Task<PhongDau?> LayPhongAsync(string maPhong)
        {
            string sql = $"SELECT {CotPhong} FROM public.phong_dau WHERE ma_phong = @MaPhong;";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;

            await using var doc = await lenh.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocPhong(doc) : null;
        }

        public async Task CapNhatTienDoAsync(string maPhong, bool laNguoi1, int soCap, int soLuot)
        {
            string sql = laNguoi1
                ? "UPDATE public.phong_dau SET so_cap_1 = @SoCap, so_luot_1 = @SoLuot WHERE ma_phong = @MaPhong AND trang_thai = 'dang_choi';"
                : "UPDATE public.phong_dau SET so_cap_2 = @SoCap, so_luot_2 = @SoLuot WHERE ma_phong = @MaPhong AND trang_thai = 'dang_choi';";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@SoCap", NpgsqlDbType.Integer).Value = soCap;
            lenh.Parameters.Add("@SoLuot", NpgsqlDbType.Integer).Value = soLuot;
            await lenh.ExecuteNonQueryAsync();
        }

        // Chốt thời gian về đích và tính Winner/Loser ngay trong SQL để tránh xung đột khi 2 máy xong cùng lúc.
        public async Task<PhongDau?> HoanThanhAsync(
            string maPhong, bool laNguoi1, int soCap, int soLuot, int thoiGianMs)
        {
            string sql = laNguoi1
                ? $@"
                    UPDATE public.phong_dau
                    SET so_cap_1 = @SoCap,
                        so_luot_1 = @SoLuot,
                        thoi_gian_ms_1 = @ThoiGianMs,
                        trang_thai = CASE WHEN thoi_gian_ms_2 IS NOT NULL THEN 'ket_thuc' ELSE trang_thai END,
                        nguoi_thang = CASE
                            WHEN thoi_gian_ms_2 IS NULL THEN nguoi_thang
                            WHEN @ThoiGianMs < thoi_gian_ms_2 THEN ten_nguoi_1
                            WHEN @ThoiGianMs > thoi_gian_ms_2 THEN ten_nguoi_2
                            WHEN @SoLuot < so_luot_2 THEN ten_nguoi_1
                            WHEN @SoLuot > so_luot_2 THEN ten_nguoi_2
                            ELSE 'HOA'
                        END,
                        nguoi_thua = CASE
                            WHEN thoi_gian_ms_2 IS NULL THEN nguoi_thua
                            WHEN @ThoiGianMs < thoi_gian_ms_2 THEN ten_nguoi_2
                            WHEN @ThoiGianMs > thoi_gian_ms_2 THEN ten_nguoi_1
                            WHEN @SoLuot < so_luot_2 THEN ten_nguoi_2
                            WHEN @SoLuot > so_luot_2 THEN ten_nguoi_1
                            ELSE 'HOA'
                        END
                    WHERE ma_phong = @MaPhong AND trang_thai = 'dang_choi'
                    RETURNING {CotPhong};"
                : $@"
                    UPDATE public.phong_dau
                    SET so_cap_2 = @SoCap,
                        so_luot_2 = @SoLuot,
                        thoi_gian_ms_2 = @ThoiGianMs,
                        trang_thai = CASE WHEN thoi_gian_ms_1 IS NOT NULL THEN 'ket_thuc' ELSE trang_thai END,
                        nguoi_thang = CASE
                            WHEN thoi_gian_ms_1 IS NULL THEN nguoi_thang
                            WHEN @ThoiGianMs < thoi_gian_ms_1 THEN ten_nguoi_2
                            WHEN @ThoiGianMs > thoi_gian_ms_1 THEN ten_nguoi_1
                            WHEN @SoLuot < so_luot_1 THEN ten_nguoi_2
                            WHEN @SoLuot > so_luot_1 THEN ten_nguoi_1
                            ELSE 'HOA'
                        END,
                        nguoi_thua = CASE
                            WHEN thoi_gian_ms_1 IS NULL THEN nguoi_thua
                            WHEN @ThoiGianMs < thoi_gian_ms_1 THEN ten_nguoi_1
                            WHEN @ThoiGianMs > thoi_gian_ms_1 THEN ten_nguoi_2
                            WHEN @SoLuot < so_luot_1 THEN ten_nguoi_1
                            WHEN @SoLuot > so_luot_1 THEN ten_nguoi_2
                            ELSE 'HOA'
                        END
                    WHERE ma_phong = @MaPhong AND trang_thai = 'dang_choi'
                    RETURNING {CotPhong};";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@SoCap", NpgsqlDbType.Integer).Value = soCap;
            lenh.Parameters.Add("@SoLuot", NpgsqlDbType.Integer).Value = soLuot;
            lenh.Parameters.Add("@ThoiGianMs", NpgsqlDbType.Integer).Value = Math.Max(1, thoiGianMs);

            await using var doc = await lenh.ExecuteReaderAsync();
            if (await doc.ReadAsync()) return DocPhong(doc);

            // Nếu đối thủ vừa bỏ cuộc trước đó 1 nhịp, đọc lại trạng thái đã kết thúc.
            await doc.DisposeAsync();
            return await LayPhongAsync(maPhong);
        }

        public async Task BoCuocAsync(string maPhong, bool laNguoi1)
        {
            string sql = laNguoi1
                ? @"
                    UPDATE public.phong_dau
                    SET bo_cuoc_1 = true,
                        trang_thai = CASE WHEN trang_thai = 'cho' THEN 'huy' ELSE 'ket_thuc' END,
                        nguoi_thang = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_2 ELSE nguoi_thang END,
                        nguoi_thua = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_1 ELSE nguoi_thua END
                    WHERE ma_phong = @MaPhong AND trang_thai IN ('cho', 'dang_choi');"
                : @"
                    UPDATE public.phong_dau
                    SET bo_cuoc_2 = true,
                        trang_thai = 'ket_thuc',
                        nguoi_thang = ten_nguoi_1,
                        nguoi_thua = ten_nguoi_2
                    WHERE ma_phong = @MaPhong AND trang_thai = 'dang_choi';";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            await lenh.ExecuteNonQueryAsync();
        }

        // Tái đấu trong cùng mã phòng: người bấm trước đặt lại phòng về 'cho', người bấm sau vào thẳng 'dang_choi'.
        public async Task<(PhongDau? Phong, bool LaNguoi1)> TaiDauAsync(
            string maPhong, string tenNguoiChoi, int kichThuocBan, int seedMoi)
        {
            maPhong = maPhong.Trim();
            tenNguoiChoi = tenNguoiChoi.Trim();
            if (maPhong.Length != 6)
                throw new ArgumentException("Mã phòng phải gồm đúng 6 chữ số.");
            if (tenNguoiChoi.Length is 0 or > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            string sqlDatLai = $@"
                UPDATE public.phong_dau
                SET trang_thai = 'cho',
                    kich_thuoc_ban = @KichThuocBan,
                    seed_ban = @SeedMoi,
                    ten_nguoi_1 = @TenNguoiChoi,
                    so_cap_1 = 0,
                    so_luot_1 = 0,
                    thoi_gian_ms_1 = NULL,
                    bo_cuoc_1 = false,
                    ten_nguoi_2 = NULL,
                    so_cap_2 = 0,
                    so_luot_2 = 0,
                    thoi_gian_ms_2 = NULL,
                    bo_cuoc_2 = false,
                    nguoi_thang = NULL,
                    nguoi_thua = NULL,
                    ngay_tao = now()
                WHERE ma_phong = @MaPhong
                  AND trang_thai = 'ket_thuc'
                RETURNING {CotPhong};";

            string sqlThamGia = $@"
                UPDATE public.phong_dau
                SET ten_nguoi_2 = @TenNguoiChoi,
                    trang_thai = 'dang_choi'
                WHERE ma_phong = @MaPhong
                  AND trang_thai = 'cho'
                  AND ten_nguoi_2 IS NULL
                RETURNING {CotPhong};";

            await using var ketNoi = _ketNoiDuLieu.TaoKetNoi();
            await ketNoi.OpenAsync();

            await using (var lenhDatLai = new NpgsqlCommand(sqlDatLai, ketNoi))
            {
                lenhDatLai.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenhDatLai.Parameters.Add("@TenNguoiChoi", NpgsqlDbType.Text).Value = tenNguoiChoi;
                lenhDatLai.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = kichThuocBan;
                lenhDatLai.Parameters.Add("@SeedMoi", NpgsqlDbType.Integer).Value = seedMoi;

                await using var doc = await lenhDatLai.ExecuteReaderAsync();
                if (await doc.ReadAsync()) return (DocPhong(doc), true);
            }

            await using (var lenhThamGia = new NpgsqlCommand(sqlThamGia, ketNoi))
            {
                lenhThamGia.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenhThamGia.Parameters.Add("@TenNguoiChoi", NpgsqlDbType.Text).Value = tenNguoiChoi;

                await using var doc = await lenhThamGia.ExecuteReaderAsync();
                if (await doc.ReadAsync()) return (DocPhong(doc), false);
            }

            return (null, false);
        }

        private static PhongDau DocPhong(NpgsqlDataReader doc) => new()
        {
            MaPhong = doc.GetString(0),
            KichThuocBan = doc.GetInt32(1),
            SeedBan = doc.GetInt32(2),
            TrangThai = doc.GetString(3),
            TenNguoi1 = doc.GetString(4),
            SoCap1 = doc.GetInt32(5),
            SoLuot1 = doc.GetInt32(6),
            ThoiGianMs1 = doc.IsDBNull(7) ? null : doc.GetInt32(7),
            BoCuoc1 = doc.GetBoolean(8),
            TenNguoi2 = doc.IsDBNull(9) ? null : doc.GetString(9),
            SoCap2 = doc.GetInt32(10),
            SoLuot2 = doc.GetInt32(11),
            ThoiGianMs2 = doc.IsDBNull(12) ? null : doc.GetInt32(12),
            BoCuoc2 = doc.GetBoolean(13),
            NguoiThang = doc.IsDBNull(14) ? null : doc.GetString(14),
            NguoiThua = doc.IsDBNull(15) ? null : doc.GetString(15),
            NgayTao = doc.GetDateTime(16).ToLocalTime()
        };
    }
}
