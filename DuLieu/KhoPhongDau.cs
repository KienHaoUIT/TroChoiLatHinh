using Npgsql;
using NpgsqlTypes;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.DuLieu
{
    // Truy cập bảng public.phong_dau trên Supabase cho chế độ đấu 1 vs 1.
    // Hỗ trợ mã lượt riêng (ma_luot), tái đấu xác nhận 2 chiều, gửi kết quả an toàn (idempotent) và heartbeat timeout.
    public class KhoPhongDau
    {
        private const int ThoiHanMatKetNoiGiay = 25;

        private const string CotPhong = @"
            ma_phong, ma_luot, kich_thuoc_ban, seed_ban, trang_thai,
            ten_nguoi_1, so_cap_1, so_luot_1, thoi_gian_ms_1, bo_cuoc_1, mat_ket_noi_1, san_sang_1, san_sang_tai_dau_1,
            ten_nguoi_2, so_cap_2, so_luot_2, thoi_gian_ms_2, bo_cuoc_2, mat_ket_noi_2, san_sang_2, san_sang_tai_dau_2,
            nguoi_thang, nguoi_thua, ngay_tao,
            CASE
                WHEN bat_dau_luc IS NOT NULL AND bat_dau_luc > now()
                THEN LEAST(10000, FLOOR(EXTRACT(EPOCH FROM (bat_dau_luc - now())) * 1000)::integer)
                ELSE 0
            END AS cho_bat_dau_ms";

        private readonly KetNoiDuLieu _ketNoiDuLieu = new();

        public async Task<PhongDau> TaoPhongAsync(string tenNguoi1, int kichThuocBan, int seedBan)
        {
            tenNguoi1 = tenNguoi1.Trim();
            if (tenNguoi1.Length is 0 or > 50)
                throw new ArgumentException("Tên người chơi phải từ 1 đến 50 ký tự.");
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            string sql = $@"
                INSERT INTO public.phong_dau (ma_phong, ma_luot, kich_thuoc_ban, seed_ban, ten_nguoi_1, nhip_tim_1)
                VALUES (@MaPhong, 1, @KichThuocBan, @SeedBan, @TenNguoi1, now())
                RETURNING {CotPhong};";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();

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
                    trang_thai = 'cho',
                    san_sang_1 = false,
                    san_sang_2 = false,
                    bat_dau_luc = NULL,
                    nhip_tim_1 = COALESCE(nhip_tim_1, now()),
                    nhip_tim_2 = now()
                WHERE ma_phong = @MaPhong
                  AND trang_thai = 'cho'
                  AND ten_nguoi_2 IS NULL
                RETURNING {CotPhong};";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@TenNguoi2", NpgsqlDbType.Text).Value = tenNguoi2;

            await using var doc = await lenh.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocPhong(doc) : null;
        }

        // Cập nhật trạng thái sẵn sàng của một người chơi.
        // Khi cả hai cùng sẵn sàng, chuyển phòng sang 'dang_choi' và đặt mốc đếm ngược đồng bộ 2 giây phía server.
        public async Task<PhongDau?> CapNhatSanSangAsync(string maPhong, bool laNguoi1, int maLuot, bool sanSang)
        {
            maPhong = maPhong.Trim();
            if (maLuot < 1) return null;

            string sql = laNguoi1
                ? $@"
                    UPDATE public.phong_dau
                    SET san_sang_1 = @SanSang,
                        nhip_tim_1 = now(),
                        trang_thai = CASE WHEN @SanSang AND san_sang_2 THEN 'dang_choi' ELSE 'cho' END,
                        bat_dau_luc = CASE WHEN @SanSang AND san_sang_2 THEN now() + interval '2 seconds' ELSE NULL END,
                        nhip_tim_2 = CASE WHEN @SanSang AND san_sang_2 THEN now() ELSE nhip_tim_2 END
                    WHERE ma_phong = @MaPhong
                      AND ma_luot = @MaLuot
                      AND trang_thai = 'cho'
                      AND ten_nguoi_2 IS NOT NULL
                    RETURNING {CotPhong};"
                : $@"
                    UPDATE public.phong_dau
                    SET san_sang_2 = @SanSang,
                        nhip_tim_2 = now(),
                        trang_thai = CASE WHEN @SanSang AND san_sang_1 THEN 'dang_choi' ELSE 'cho' END,
                        bat_dau_luc = CASE WHEN @SanSang AND san_sang_1 THEN now() + interval '2 seconds' ELSE NULL END,
                        nhip_tim_1 = CASE WHEN @SanSang AND san_sang_1 THEN now() ELSE nhip_tim_1 END
                    WHERE ma_phong = @MaPhong
                      AND ma_luot = @MaLuot
                      AND trang_thai = 'cho'
                      AND ten_nguoi_2 IS NOT NULL
                    RETURNING {CotPhong};";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
            lenh.Parameters.Add("@SanSang", NpgsqlDbType.Boolean).Value = sanSang;

            await using var doc = await lenh.ExecuteReaderAsync();
            if (await doc.ReadAsync()) return DocPhong(doc);

            await doc.DisposeAsync();
            return await DocPhongTheoMaAsync(ketNoi, maPhong);
        }

        public async Task<PhongDau?> LayPhongAsync(string maPhong)
        {
            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await KiemTraHetHanMatKetNoiAsync(ketNoi, maPhong.Trim());
            return await DocPhongTheoMaAsync(ketNoi, maPhong.Trim());
        }

        // Gửi nhịp tim định kỳ, kiểm tra timeout mất kết nối phía server và trả trạng thái mới nhất.
        public async Task<PhongDau?> NhipTimAsync(string maPhong, bool laNguoi1, int maLuot)
        {
            maPhong = maPhong.Trim();
            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();

            if (maLuot >= 1)
            {
                string sqlNhipTim = laNguoi1
                    ? "UPDATE public.phong_dau SET nhip_tim_1 = now() WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai IN ('cho', 'dang_choi');"
                    : "UPDATE public.phong_dau SET nhip_tim_2 = now() WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai IN ('cho', 'dang_choi');";

                await using var lenh = new NpgsqlCommand(sqlNhipTim, ketNoi);
                lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenh.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
                await lenh.ExecuteNonQueryAsync();
            }

            await KiemTraHetHanMatKetNoiAsync(ketNoi, maPhong);
            return await DocPhongTheoMaAsync(ketNoi, maPhong);
        }

        public async Task CapNhatTienDoAsync(string maPhong, bool laNguoi1, int maLuot, int soCap, int soLuot)
        {
            if (maLuot < 1) return;

            string sql = laNguoi1
                ? "UPDATE public.phong_dau SET so_cap_1 = @SoCap, so_luot_1 = @SoLuot, nhip_tim_1 = now() WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'dang_choi';"
                : "UPDATE public.phong_dau SET so_cap_2 = @SoCap, so_luot_2 = @SoLuot, nhip_tim_2 = now() WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'dang_choi';";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong.Trim();
            lenh.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
            lenh.Parameters.Add("@SoCap", NpgsqlDbType.Integer).Value = soCap;
            lenh.Parameters.Add("@SoLuot", NpgsqlDbType.Integer).Value = soLuot;
            await lenh.ExecuteNonQueryAsync();
        }

        // Ai giải xong trước sẽ thắng ngay lập tức (nguyên tử): bên còn lại tự dừng và xử thua khi đồng bộ.
        public async Task<PhongDau?> HoanThanhAsync(
            string maPhong, bool laNguoi1, int maLuot, int soCap, int soLuot, int thoiGianMs)
        {
            string sql = laNguoi1
                ? $@"
                    UPDATE public.phong_dau
                    SET so_cap_1 = @SoCap,
                        so_luot_1 = @SoLuot,
                        thoi_gian_ms_1 = @ThoiGianMs,
                        nhip_tim_1 = now(),
                        trang_thai = 'ket_thuc',
                        nguoi_thang = ten_nguoi_1,
                        nguoi_thua = ten_nguoi_2
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'dang_choi'
                    RETURNING {CotPhong};"
                : $@"
                    UPDATE public.phong_dau
                    SET so_cap_2 = @SoCap,
                        so_luot_2 = @SoLuot,
                        thoi_gian_ms_2 = @ThoiGianMs,
                        nhip_tim_2 = now(),
                        trang_thai = 'ket_thuc',
                        nguoi_thang = ten_nguoi_2,
                        nguoi_thua = ten_nguoi_1
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'dang_choi'
                    RETURNING {CotPhong};";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong.Trim();
            lenh.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
            lenh.Parameters.Add("@SoCap", NpgsqlDbType.Integer).Value = soCap;
            lenh.Parameters.Add("@SoLuot", NpgsqlDbType.Integer).Value = soLuot;
            lenh.Parameters.Add("@ThoiGianMs", NpgsqlDbType.Integer).Value = Math.Max(1, thoiGianMs);

            await using var doc = await lenh.ExecuteReaderAsync();
            if (await doc.ReadAsync()) return DocPhong(doc);

            await doc.DisposeAsync();
            await KiemTraHetHanMatKetNoiAsync(ketNoi, maPhong.Trim());
            return await DocPhongTheoMaAsync(ketNoi, maPhong.Trim());
        }

        public async Task BoCuocAsync(string maPhong, bool laNguoi1, int maLuot)
        {
            if (maLuot < 1) return;

            string sql = laNguoi1
                ? @"
                    UPDATE public.phong_dau
                    SET bo_cuoc_1 = CASE WHEN trang_thai IN ('cho', 'dang_choi') THEN true ELSE bo_cuoc_1 END,
                        san_sang_1 = CASE WHEN trang_thai = 'cho' THEN false ELSE san_sang_1 END,
                        san_sang_2 = CASE WHEN trang_thai = 'cho' THEN false ELSE san_sang_2 END,
                        bat_dau_luc = CASE WHEN trang_thai = 'cho' THEN NULL ELSE bat_dau_luc END,
                        san_sang_tai_dau_1 = false,
                        trang_thai = CASE
                            WHEN trang_thai = 'cho' THEN 'huy'
                            WHEN trang_thai = 'dang_choi' THEN 'ket_thuc'
                            ELSE trang_thai
                        END,
                        nguoi_thang = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_2 ELSE nguoi_thang END,
                        nguoi_thua = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_1 ELSE nguoi_thua END
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai IN ('cho', 'dang_choi', 'ket_thuc');"
                : @"
                    UPDATE public.phong_dau
                    SET ten_nguoi_2 = CASE WHEN trang_thai = 'cho' THEN NULL ELSE ten_nguoi_2 END,
                        san_sang_1 = CASE WHEN trang_thai = 'cho' THEN false ELSE san_sang_1 END,
                        san_sang_2 = CASE WHEN trang_thai = 'cho' THEN false ELSE san_sang_2 END,
                        bat_dau_luc = CASE WHEN trang_thai = 'cho' THEN NULL ELSE bat_dau_luc END,
                        nhip_tim_2 = CASE WHEN trang_thai = 'cho' THEN NULL ELSE nhip_tim_2 END,
                        bo_cuoc_2 = CASE WHEN trang_thai = 'dang_choi' THEN true ELSE bo_cuoc_2 END,
                        san_sang_tai_dau_2 = false,
                        trang_thai = CASE WHEN trang_thai = 'dang_choi' THEN 'ket_thuc' ELSE trang_thai END,
                        nguoi_thang = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_1 ELSE nguoi_thang END,
                        nguoi_thua = CASE WHEN trang_thai = 'dang_choi' THEN ten_nguoi_2 ELSE nguoi_thua END
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai IN ('cho', 'dang_choi', 'ket_thuc');";

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong.Trim();
            lenh.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
            await lenh.ExecuteNonQueryAsync();
        }

        // Tái đấu xác nhận 2 chiều: giữ nguyên kết quả lượt cũ (ket_thuc) đến khi cả hai bên đều bấm Tái đấu.
        public async Task<(PhongDau? Phong, bool DaBatDauLuotMoi)> TaiDauAsync(
            string maPhong, bool laNguoi1, int maLuot, int kichThuocBan, int seedMoi)
        {
            maPhong = maPhong.Trim();
            if (maPhong.Length != 6)
                throw new ArgumentException("Mã phòng phải gồm đúng 6 chữ số.");
            if (maLuot < 1)
                throw new ArgumentOutOfRangeException(nameof(maLuot));
            if (kichThuocBan is < 2 or > 6)
                throw new ArgumentOutOfRangeException(nameof(kichThuocBan));

            await using var ketNoi = await _ketNoiDuLieu.MoKetNoiAsync();
            await using var giaoDich = await ketNoi.BeginTransactionAsync();

            string sqlXacNhan = laNguoi1
                ? $@"
                    UPDATE public.phong_dau
                    SET san_sang_tai_dau_1 = true
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'ket_thuc'
                    RETURNING {CotPhong};"
                : $@"
                    UPDATE public.phong_dau
                    SET san_sang_tai_dau_2 = true
                    WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot AND trang_thai = 'ket_thuc'
                    RETURNING {CotPhong};";

            PhongDau? phongHienTai = null;
            await using (var lenhXacNhan = new NpgsqlCommand(sqlXacNhan, ketNoi, giaoDich))
            {
                lenhXacNhan.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenhXacNhan.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;

                await using var doc = await lenhXacNhan.ExecuteReaderAsync();
                if (await doc.ReadAsync()) phongHienTai = DocPhong(doc);
            }

            if (phongHienTai is null)
            {
                await giaoDich.RollbackAsync();
                var hienTai = await DocPhongTheoMaAsync(ketNoi, maPhong);
                if (hienTai is not null && hienTai.MaLuot > maLuot && hienTai.TrangThai == "dang_choi")
                    return (hienTai, true);
                return (null, false);
            }

            if (!phongHienTai.SanSangTaiDau1 || !phongHienTai.SanSangTaiDau2)
            {
                await giaoDich.CommitAsync();
                return (phongHienTai, false);
            }

            // Đủ 2 xác nhận -> lưu kết quả lượt cũ vào luot_dau_online, rồi tăng ma_luot sang lượt mới.
            const string sqlLuuLuotCu = @"
                INSERT INTO public.luot_dau_online
                    (ma_phong, ma_luot, kich_thuoc_ban, seed_ban,
                     ten_nguoi_1, so_cap_1, so_luot_1, thoi_gian_ms_1, bo_cuoc_1, mat_ket_noi_1,
                     ten_nguoi_2, so_cap_2, so_luot_2, thoi_gian_ms_2, bo_cuoc_2, mat_ket_noi_2,
                     nguoi_thang, nguoi_thua)
                SELECT ma_phong, ma_luot, kich_thuoc_ban, seed_ban,
                       ten_nguoi_1, so_cap_1, so_luot_1, thoi_gian_ms_1, bo_cuoc_1, mat_ket_noi_1,
                       ten_nguoi_2, so_cap_2, so_luot_2, thoi_gian_ms_2, bo_cuoc_2, mat_ket_noi_2,
                       nguoi_thang, nguoi_thua
                FROM public.phong_dau
                WHERE ma_phong = @MaPhong AND ma_luot = @MaLuot
                ON CONFLICT (ma_phong, ma_luot) DO NOTHING;";

            await using (var lenhLuu = new NpgsqlCommand(sqlLuuLuotCu, ketNoi, giaoDich))
            {
                lenhLuu.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenhLuu.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
                await lenhLuu.ExecuteNonQueryAsync();
            }

            string sqlSangLuotMoi = $@"
                UPDATE public.phong_dau
                SET ma_luot = ma_luot + 1,
                    kich_thuoc_ban = @KichThuocBan,
                    seed_ban = @SeedMoi,
                    trang_thai = 'dang_choi',
                    so_cap_1 = 0,
                    so_luot_1 = 0,
                    thoi_gian_ms_1 = NULL,
                    bo_cuoc_1 = false,
                    mat_ket_noi_1 = false,
                    san_sang_1 = true,
                    san_sang_tai_dau_1 = false,
                    nhip_tim_1 = now(),
                    so_cap_2 = 0,
                    so_luot_2 = 0,
                    thoi_gian_ms_2 = NULL,
                    bo_cuoc_2 = false,
                    mat_ket_noi_2 = false,
                    san_sang_2 = true,
                    san_sang_tai_dau_2 = false,
                    nhip_tim_2 = now(),
                    nguoi_thang = NULL,
                    nguoi_thua = NULL,
                    bat_dau_luc = now() + interval '2 seconds',
                    ngay_tao = now()
                WHERE ma_phong = @MaPhong
                  AND ma_luot = @MaLuot
                  AND trang_thai = 'ket_thuc'
                RETURNING {CotPhong};";

            PhongDau? phongMoi = null;
            await using (var lenhMoi = new NpgsqlCommand(sqlSangLuotMoi, ketNoi, giaoDich))
            {
                lenhMoi.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
                lenhMoi.Parameters.Add("@MaLuot", NpgsqlDbType.Integer).Value = maLuot;
                lenhMoi.Parameters.Add("@KichThuocBan", NpgsqlDbType.Integer).Value = kichThuocBan;
                lenhMoi.Parameters.Add("@SeedMoi", NpgsqlDbType.Integer).Value = seedMoi;

                await using var doc = await lenhMoi.ExecuteReaderAsync();
                if (await doc.ReadAsync()) phongMoi = DocPhong(doc);
            }

            await giaoDich.CommitAsync();
            return (phongMoi, phongMoi is not null);
        }

        private static async Task KiemTraHetHanMatKetNoiAsync(NpgsqlConnection ketNoi, string maPhong)
        {
            const string sql = @"
                UPDATE public.phong_dau
                SET mat_ket_noi_1 = CASE
                        WHEN nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan) THEN true
                        ELSE mat_ket_noi_1
                    END,
                    mat_ket_noi_2 = CASE
                        WHEN nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan) THEN true
                        ELSE mat_ket_noi_2
                    END,
                    bo_cuoc_1 = CASE
                        WHEN nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan) THEN true
                        ELSE bo_cuoc_1
                    END,
                    bo_cuoc_2 = CASE
                        WHEN nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan) THEN true
                        ELSE bo_cuoc_2
                    END,
                    trang_thai = CASE
                        WHEN (nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan))
                         AND (nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan)) THEN 'huy'
                        ELSE 'ket_thuc'
                    END,
                    nguoi_thang = CASE
                        WHEN (nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan))
                         AND (nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan)) THEN NULL
                        WHEN nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan) THEN ten_nguoi_2
                        ELSE ten_nguoi_1
                    END,
                    nguoi_thua = CASE
                        WHEN (nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan))
                         AND (nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan)) THEN NULL
                        WHEN nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan) THEN ten_nguoi_1
                        ELSE ten_nguoi_2
                    END
                WHERE ma_phong = @MaPhong
                  AND trang_thai = 'dang_choi'
                  AND (
                        (nhip_tim_1 IS NOT NULL AND nhip_tim_1 < now() - make_interval(secs => @ThoiHan))
                     OR (nhip_tim_2 IS NOT NULL AND nhip_tim_2 < now() - make_interval(secs => @ThoiHan))
                  );";

            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            lenh.Parameters.Add("@ThoiHan", NpgsqlDbType.Integer).Value = ThoiHanMatKetNoiGiay;
            await lenh.ExecuteNonQueryAsync();
        }

        private static async Task<PhongDau?> DocPhongTheoMaAsync(NpgsqlConnection ketNoi, string maPhong)
        {
            string sql = $"SELECT {CotPhong} FROM public.phong_dau WHERE ma_phong = @MaPhong;";
            await using var lenh = new NpgsqlCommand(sql, ketNoi);
            lenh.Parameters.Add("@MaPhong", NpgsqlDbType.Text).Value = maPhong;
            await using var doc = await lenh.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocPhong(doc) : null;
        }

        private static PhongDau DocPhong(NpgsqlDataReader doc) => new()
        {
            MaPhong = doc.GetString(0),
            MaLuot = doc.GetInt32(1),
            KichThuocBan = doc.GetInt32(2),
            SeedBan = doc.GetInt32(3),
            TrangThai = doc.GetString(4),
            TenNguoi1 = doc.GetString(5),
            SoCap1 = doc.GetInt32(6),
            SoLuot1 = doc.GetInt32(7),
            ThoiGianMs1 = doc.IsDBNull(8) ? null : doc.GetInt32(8),
            BoCuoc1 = doc.GetBoolean(9),
            MatKetNoi1 = doc.GetBoolean(10),
            SanSang1 = doc.GetBoolean(11),
            SanSangTaiDau1 = doc.GetBoolean(12),
            TenNguoi2 = doc.IsDBNull(13) ? null : doc.GetString(13),
            SoCap2 = doc.GetInt32(14),
            SoLuot2 = doc.GetInt32(15),
            ThoiGianMs2 = doc.IsDBNull(16) ? null : doc.GetInt32(16),
            BoCuoc2 = doc.GetBoolean(17),
            MatKetNoi2 = doc.GetBoolean(18),
            SanSang2 = doc.GetBoolean(19),
            SanSangTaiDau2 = doc.GetBoolean(20),
            NguoiThang = doc.IsDBNull(21) ? null : doc.GetString(21),
            NguoiThua = doc.IsDBNull(22) ? null : doc.GetString(22),
            NgayTao = doc.GetDateTime(23).ToLocalTime(),
            ChoBatDauMs = doc.GetInt32(24)
        };
    }
}
