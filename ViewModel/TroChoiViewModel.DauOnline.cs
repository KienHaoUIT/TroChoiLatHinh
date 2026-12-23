using System.Windows;
using System.Windows.Threading;
using TroChoiLatHinh.DuLieu;
using TroChoiLatHinh.Lenh;
using TroChoiLatHinh.MoHinh;

namespace TroChoiLatHinh.ViewModel
{
    // Điều phối chế độ đấu 1 vs 1 online qua bảng public.phong_dau trên Supabase.
    public partial class TroChoiViewModel
    {
        private readonly KhoPhongDau _khoPhongDau = new();
        private readonly DispatcherTimer _dongHoDauOnline = new();

        private bool _dangDauOnline;
        private bool _dangTaiDauOnline;
        private bool _dangDongBoOnline;
        private bool _laNguoi1;
        private bool _daHoanThanh1v1;
        private int _buocDauOnline; // 0: chọn phòng, 1: chờ đối thủ, 2: kết quả 1v1

        private string _maPhongNhap = string.Empty;
        private string _maPhongHienTai = string.Empty;
        private string _maPhongVuaDau = string.Empty;
        private int _kichThuocBanVuaDau = 2;
        private bool _doiThuMoiTaiDau;
        private string _thongBaoDauOnline = string.Empty;
        private string _tenDoiThu = string.Empty;
        private int _soCapDoiThu;
        private int _thoiGianHoanThanhMs;

        private string _tieuDeChoDoiThu = string.Empty;
        private string _moTaChoDoiThu = string.Empty;
        private bool _hienNutSaoChepMa;

        private string _tieuDeKetQua1v1 = string.Empty;
        private string _phuDeKetQua1v1 = string.Empty;
        private bool _coPhaoGiay1v1;
        private string _nhanBenTrai = string.Empty;
        private string _tenBenTrai = string.Empty;
        private string _thoiGianBenTrai = string.Empty;
        private string _luotBenTrai = string.Empty;
        private string _nhanBenPhai = string.Empty;
        private string _tenBenPhai = string.Empty;
        private string _thoiGianBenPhai = string.Empty;
        private string _luotBenPhai = string.Empty;

        public LenhCoBan MoDauOnlineCommand { get; private set; } = null!;
        public LenhBatDongBo TaoPhongCommand { get; private set; } = null!;
        public LenhBatDongBo VaoPhongCommand { get; private set; } = null!;
        public LenhCoBan SaoChepMaPhongCommand { get; private set; } = null!;
        public LenhBatDongBo RoiPhongCommand { get; private set; } = null!;
        public LenhCoBan DauLaiOnlineCommand { get; private set; } = null!;
        public LenhBatDongBo TaiDauOnlineCommand { get; private set; } = null!;

        public bool CoTheTaiDau => !string.IsNullOrEmpty(_maPhongVuaDau);
        public bool DoiThuMoiTaiDau => _doiThuMoiTaiDau;
        public string NhanNutTaiDau => _doiThuMoiTaiDau ? "⚔  CHẤP NHẬN TÁI ĐẤU!" : "🔁  TÁI ĐẤU";

        public bool DangDauOnline
        {
            get => _dangDauOnline;
            private set
            {
                if (SetProperty(ref _dangDauOnline, value))
                {
                    OnPropertyChanged(nameof(LaCheDoChoiDon));
                    OnPropertyChanged(nameof(CoGoiYTrongVan));
                    OnPropertyChanged(nameof(CoTamDungTrongVan));
                    ChoiLaiCommand.CapNhatTrangThai();
                    CapNhatLenhChoi();
                }
            }
        }

        public bool LaCheDoChoiDon => !DangDauOnline;

        public bool DangTaiDauOnline
        {
            get => _dangTaiDauOnline;
            private set
            {
                if (SetProperty(ref _dangTaiDauOnline, value))
                {
                    OnPropertyChanged(nameof(CoTheThaoTacDauOnline));
                    CapNhatLenhDauOnline();
                }
            }
        }

        public bool CoTheThaoTacDauOnline => !DangTaiDauOnline;
        public bool LaBuocChonPhong => _buocDauOnline == 0;
        public bool LaBuocChoDoiThu => _buocDauOnline == 1;
        public bool LaBuocKetQua1v1 => _buocDauOnline == 2;

        public string MaPhongNhap
        {
            get => _maPhongNhap;
            set
            {
                string moi = value ?? string.Empty;
                if (SetProperty(ref _maPhongNhap, moi))
                    VaoPhongCommand.CapNhatTrangThai();
            }
        }

        public string MaPhongHienTai
        {
            get => _maPhongHienTai;
            private set
            {
                if (SetProperty(ref _maPhongHienTai, value))
                    SaoChepMaPhongCommand?.CapNhatTrangThai();
            }
        }

        public string ThongBaoDauOnline
        {
            get => _thongBaoDauOnline;
            private set => SetProperty(ref _thongBaoDauOnline, value);
        }

        public string TenDoiThu
        {
            get => _tenDoiThu;
            private set
            {
                if (SetProperty(ref _tenDoiThu, value))
                    OnPropertyChanged(nameof(TienDoDoiThuHienThi));
            }
        }

        public int SoCapDoiThu
        {
            get => _soCapDoiThu;
            private set
            {
                if (SetProperty(ref _soCapDoiThu, value))
                    OnPropertyChanged(nameof(TienDoDoiThuHienThi));
            }
        }

        public string TienDoDoiThuHienThi => string.IsNullOrEmpty(TenDoiThu)
            ? "Đang đồng bộ đối thủ..."
            : $"Đối thủ {TenDoiThu}: {SoCapDoiThu}/{SoCapCanTim} cặp";

        public string TieuDeChoDoiThu
        {
            get => _tieuDeChoDoiThu;
            private set => SetProperty(ref _tieuDeChoDoiThu, value);
        }

        public string MoTaChoDoiThu
        {
            get => _moTaChoDoiThu;
            private set => SetProperty(ref _moTaChoDoiThu, value);
        }

        public bool HienNutSaoChepMa
        {
            get => _hienNutSaoChepMa;
            private set => SetProperty(ref _hienNutSaoChepMa, value);
        }

        public string TieuDeKetQua1v1
        {
            get => _tieuDeKetQua1v1;
            private set => SetProperty(ref _tieuDeKetQua1v1, value);
        }

        public string PhuDeKetQua1v1
        {
            get => _phuDeKetQua1v1;
            private set => SetProperty(ref _phuDeKetQua1v1, value);
        }

        public bool HienPhaoGiay1v1 => _coPhaoGiay1v1 && BatHieuUngChuyenDong;

        public string NhanBenTrai { get => _nhanBenTrai; private set => SetProperty(ref _nhanBenTrai, value); }
        public string TenBenTrai { get => _tenBenTrai; private set => SetProperty(ref _tenBenTrai, value); }
        public string ThoiGianBenTrai { get => _thoiGianBenTrai; private set => SetProperty(ref _thoiGianBenTrai, value); }
        public string LuotBenTrai { get => _luotBenTrai; private set => SetProperty(ref _luotBenTrai, value); }

        public string NhanBenPhai { get => _nhanBenPhai; private set => SetProperty(ref _nhanBenPhai, value); }
        public string TenBenPhai { get => _tenBenPhai; private set => SetProperty(ref _tenBenPhai, value); }
        public string ThoiGianBenPhai { get => _thoiGianBenPhai; private set => SetProperty(ref _thoiGianBenPhai, value); }
        public string LuotBenPhai { get => _luotBenPhai; private set => SetProperty(ref _luotBenPhai, value); }

        private void KhoiTaoDauOnline()
        {
            // Hỏi trạng thái phòng mỗi 1 giây khi đang chờ hoặc đang thi đấu.
            _dongHoDauOnline.Interval = TimeSpan.FromSeconds(1);
            _dongHoDauOnline.Tick += (_, _) => _ = DongBoPhongOnlineAsync();

            MoDauOnlineCommand = new LenhCoBan(
                _ => MoManHinhDauOnline(),
                _ => !string.IsNullOrWhiteSpace(TenNguoiChoi)
                     && !DangLuuKetQua && !DangTaiLichSu && !DangTaiBangXepHang
                     && !DangTaiThongKe && !DangTaiDauOnline);

            TaoPhongCommand = new LenhBatDongBo(
                _ => TaoPhongAsync(), BaoLoiLenh,
                _ => !DangTaiDauOnline && !string.IsNullOrWhiteSpace(TenNguoiChoi));

            VaoPhongCommand = new LenhBatDongBo(
                _ => VaoPhongAsync(), BaoLoiLenh,
                _ => !DangTaiDauOnline && MaPhongNhap.Trim().Length == 6);

            SaoChepMaPhongCommand = new LenhCoBan(
                _ => SaoChepMaPhong(),
                _ => !string.IsNullOrEmpty(MaPhongHienTai));

            RoiPhongCommand = new LenhBatDongBo(
                _ => RoiPhongVeSanhAsync(), BaoLoiLenh,
                _ => !DangTaiDauOnline);

            DauLaiOnlineCommand = new LenhCoBan(_ => MoManHinhDauOnline());

            TaiDauOnlineCommand = new LenhBatDongBo(
                _ => TaiDauOnlineAsync(), BaoLoiLenh,
                _ => !DangTaiDauOnline
                     && !string.IsNullOrEmpty(_maPhongVuaDau)
                     && !string.IsNullOrWhiteSpace(TenNguoiChoi));
        }

        private void CapNhatTrangThaiTaiDau()
        {
            OnPropertyChanged(nameof(CoTheTaiDau));
            OnPropertyChanged(nameof(DoiThuMoiTaiDau));
            OnPropertyChanged(nameof(NhanNutTaiDau));
            TaiDauOnlineCommand?.CapNhatTrangThai();
        }

        private void DatBuocDauOnline(int buoc)
        {
            _buocDauOnline = buoc;
            OnPropertyChanged(nameof(LaBuocChonPhong));
            OnPropertyChanged(nameof(LaBuocChoDoiThu));
            OnPropertyChanged(nameof(LaBuocKetQua1v1));
        }

        private void CapNhatLenhDauOnline()
        {
            MoDauOnlineCommand?.CapNhatTrangThai();
            TaoPhongCommand?.CapNhatTrangThai();
            VaoPhongCommand?.CapNhatTrangThai();
            RoiPhongCommand?.CapNhatTrangThai();
            TaiDauOnlineCommand?.CapNhatTrangThai();
            QuayLaiCommand?.CapNhatTrangThai();
            VeTrangChuCommand?.CapNhatTrangThai();
        }

        private void MoManHinhDauOnline()
        {
            if (string.IsNullOrWhiteSpace(TenNguoiChoi)) return;
            TenNguoiChoi = TenNguoiChoi.Trim();

            DungTrangThaiDauOnline();
            MaPhongNhap = string.Empty;
            ThongBaoDauOnline = "Chọn chế độ để tạo phòng mới, hoặc nhập mã 6 số để vào phòng của bạn bè.";
            DatBuocDauOnline(0);

            ChuyenManHinh(ManHinh.DauOnline);
        }

        private async Task TaoPhongAsync()
        {
            if (DangTaiDauOnline) return;
            DangTaiDauOnline = true;
            ThongBaoDauOnline = "Đang tạo phòng trên Supabase...";
            try
            {
                int seed = Random.Shared.Next(1, int.MaxValue);
                var phong = await _khoPhongDau.TaoPhongAsync(TenNguoiChoi, KichThuocBan, seed);

                _laNguoi1 = true;
                _daHoanThanh1v1 = false;
                MaPhongHienTai = phong.MaPhong;
                TenDoiThu = string.Empty;
                SoCapDoiThu = 0;
                HienNutSaoChepMa = true;
                TieuDeChoDoiThu = "ĐANG CHỜ ĐỐI THỦ VÀO PHÒNG...";
                MoTaChoDoiThu = $"Chế độ {TenCheDo} • Chia sẻ mã phòng bên trên cho bạn bè để bắt đầu ngay.";
                ThongBaoDauOnline = "Phòng đã sẵn sàng. Trận đấu tự bắt đầu ngay khi đối thủ vào phòng.";
                DatBuocDauOnline(1);
                _dongHoDauOnline.Start();
            }
            catch (Exception loi)
            {
                ThongBaoDauOnline = "Không tạo được phòng: " + loi.Message;
            }
            finally { DangTaiDauOnline = false; }
        }

        private async Task VaoPhongAsync()
        {
            if (DangTaiDauOnline) return;
            string ma = MaPhongNhap.Trim();
            if (ma.Length != 6)
            {
                ThongBaoDauOnline = "Mã phòng phải gồm đúng 6 chữ số.";
                return;
            }

            DangTaiDauOnline = true;
            ThongBaoDauOnline = "Đang tham gia phòng...";
            try
            {
                var phong = await _khoPhongDau.VaoPhongAsync(ma, TenNguoiChoi);
                if (phong == null)
                {
                    ThongBaoDauOnline = "Không tìm thấy phòng, hoặc phòng đã đủ người / đã bị hủy.";
                    return;
                }

                _laNguoi1 = false;
                BatDauTran1v1(phong);
            }
            catch (Exception loi)
            {
                ThongBaoDauOnline = "Không vào được phòng: " + loi.Message;
            }
            finally { DangTaiDauOnline = false; }
        }

        private void BatDauTran1v1(PhongDau phong)
        {
            _dongHo.Stop();
            _dongHoLatSai.Stop();

            _dangChoLatLai = false;
            _laBaiThuNhat = null;
            _laBaiThuHai = null;
            _daHoanThanh1v1 = false;

            DatLaiHoTroChoi();
            KichThuocBan = phong.KichThuocBan;
            MaPhongHienTai = phong.MaPhong;
            TenDoiThu = _laNguoi1 ? (phong.TenNguoi2 ?? "Đối thủ") : phong.TenNguoi1;
            SoCapDoiThu = 0;

            SoLuotLat = 0;
            SoCapDaTim = 0;
            ThoiGianGiay = 0;
            DiemSo = 0;
            DangDauOnline = true;

            // Hai máy dùng chung seed -> bàn bài giống hệt nhau.
            TaoBoBai(phong.SeedBan);

            ChuyenManHinh(ManHinh.Choi);

            _dongHoDauOnline.Start();
            BatDauDongHoHoacShowSom();
        }

        private async Task CapNhatTienDoOnlineAsync(int soCap, int soLuot)
        {
            string ma = MaPhongHienTai;
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                await _khoPhongDau.CapNhatTienDoAsync(ma, _laNguoi1, soCap, soLuot);
            }
            catch
            {
                // Lỗi mạng thoáng qua không làm gián đoạn ván đang lật.
            }
        }

        private async Task HoanThanhDauOnlineAsync()
        {
            _dongHo.Stop();
            _dongHoLatSai.Stop();
            _thoiGianHoatDong.Stop();
            CapNhatThoiGian();

            _thoiGianHoanThanhMs = (int)Math.Max(1, _thoiGianHoatDong.ElapsedMilliseconds);
            _dangChoLatLai = true;
            _daHoanThanh1v1 = true;
            DangLuuKetQua = true;
            CapNhatLenhChoi();

            try
            {
                if (BatHieuUngChuyenDong) await Task.Delay(520);
                if (_daDong) return;

                var phong = await _khoPhongDau.HoanThanhAsync(
                    MaPhongHienTai, _laNguoi1, SoCapDaTim, SoLuotLat, _thoiGianHoanThanhMs);

                if (_daDong) return;

                ChuyenManHinh(ManHinh.DauOnline);

                if (phong != null && phong.TrangThai == "ket_thuc")
                {
                    HienKetQua1v1(phong);
                }
                else
                {
                    HienNutSaoChepMa = false;
                    TieuDeChoDoiThu = "BẠN ĐÃ HOÀN THÀNH!";
                    MoTaChoDoiThu = $"Thời gian của bạn: {PhongDau.DinhDangThoiGian(_thoiGianHoanThanhMs, false)} ({SoLuotLat} lượt). " +
                                    $"Đang chờ {TenDoiThu} ({SoCapDoiThu}/{SoCapCanTim} cặp)...";
                    ThongBaoDauOnline = "Kết quả sẽ tự động hiển thị ngay khi đối thủ hoàn thành.";
                    DatBuocDauOnline(1);
                    _dongHoDauOnline.Start();
                }
            }
            catch (Exception loi)
            {
                ChuyenManHinh(ManHinh.DauOnline);
                ThongBaoDauOnline = "Không gửi được kết quả lên Supabase: " + loi.Message;
                DatBuocDauOnline(1);
            }
            finally
            {
                DangLuuKetQua = false;
            }
        }

        private async Task DongBoPhongOnlineAsync()
        {
            bool dangChoTaiDau = LaManHinhDauOnline && LaBuocKetQua1v1
                && string.IsNullOrEmpty(MaPhongHienTai) && !string.IsNullOrEmpty(_maPhongVuaDau);
            if (_daDong || _dangDongBoOnline || (string.IsNullOrEmpty(MaPhongHienTai) && !dangChoTaiDau)) return;
            _dangDongBoOnline = true;
            try
            {
                if (dangChoTaiDau)
                {
                    var phongVuaDau = await _khoPhongDau.LayPhongAsync(_maPhongVuaDau);
                    if (_daDong || !LaManHinhDauOnline || !LaBuocKetQua1v1) return;
                    if (phongVuaDau == null || phongVuaDau.TrangThai == "huy")
                    {
                        _dongHoDauOnline.Stop();
                        _maPhongVuaDau = string.Empty;
                        _doiThuMoiTaiDau = false;
                        ThongBaoDauOnline = "Đối thủ đã rời phòng. Bạn có thể bấm 'Phòng mới' để tạo trận khác.";
                        CapNhatTrangThaiTaiDau();
                    }
                    else if (phongVuaDau.TrangThai == "cho" && phongVuaDau.TenNguoi2 == null && !_doiThuMoiTaiDau)
                    {
                        _doiThuMoiTaiDau = true;
                        ThongBaoDauOnline = $"🔥 {phongVuaDau.TenNguoi1} muốn tái đấu ở phòng {phongVuaDau.MaPhong}! Bấm 'CHẤP NHẬN TÁI ĐẤU' để vào trận ngay!";
                        CapNhatTrangThaiTaiDau();
                    }
                    return;
                }

                var phong = await _khoPhongDau.LayPhongAsync(MaPhongHienTai);
                if (_daDong || phong == null || phong.MaPhong != MaPhongHienTai) return;

                // Chủ phòng đang chờ khách -> khách vừa vào (hoặc đã kết thúc ngay do bỏ cuộc).
                if (LaManHinhDauOnline && LaBuocChoDoiThu && !DangDauOnline)
                {
                    if (phong.TrangThai == "dang_choi")
                    {
                        BatDauTran1v1(phong);
                        return;
                    }
                    if (phong.TrangThai == "ket_thuc")
                    {
                        HienKetQua1v1(phong);
                        return;
                    }
                }

                // Cập nhật tiến độ đối thủ trong lúc chơi hoặc lúc chờ đối thủ xong.
                if (DangDauOnline)
                {
                    TenDoiThu = _laNguoi1 ? (phong.TenNguoi2 ?? "Đối thủ") : phong.TenNguoi1;
                    SoCapDoiThu = _laNguoi1 ? phong.SoCap2 : phong.SoCap1;

                    if (_daHoanThanh1v1 && LaManHinhDauOnline && LaBuocChoDoiThu)
                    {
                        MoTaChoDoiThu = $"Thời gian của bạn: {PhongDau.DinhDangThoiGian(_thoiGianHoanThanhMs, false)} ({SoLuotLat} lượt). " +
                                        $"Đang chờ {TenDoiThu} ({SoCapDoiThu}/{SoCapCanTim} cặp)...";
                    }

                    if (phong.TrangThai == "ket_thuc")
                    {
                        HienKetQua1v1(phong);
                    }
                }
            }
            catch
            {
                // Bỏ qua lỗi poll tạm thời, chu kỳ tiếp theo sẽ thử lại.
            }
            finally { _dangDongBoOnline = false; }
        }

        private void HienKetQua1v1(PhongDau phong)
        {
            _dongHo.Stop();
            _dongHoLatSai.Stop();
            _dongHoDauOnline.Stop();
            _thoiGianHoatDong.Stop();

            int slotThang = phong.XacDinhSlotThang();
            string ten1 = phong.TenNguoi1;
            string ten2 = phong.TenNguoi2 ?? "Đối thủ";
            string tg1 = PhongDau.DinhDangThoiGian(phong.ThoiGianMs1, phong.BoCuoc1);
            string tg2 = PhongDau.DinhDangThoiGian(phong.ThoiGianMs2, phong.BoCuoc2);
            string luot1 = $"{phong.SoLuot1} lượt";
            string luot2 = $"{phong.SoLuot2} lượt";

            bool toiThang = (slotThang == 1 && _laNguoi1) || (slotThang == 2 && !_laNguoi1);
            bool doiThuBoCuoc = (_laNguoi1 && phong.BoCuoc2) || (!_laNguoi1 && phong.BoCuoc1);

            if (slotThang == 0)
            {
                TieuDeKetQua1v1 = "🤝 HÒA NHAU!";
                PhuDeKetQua1v1 = "Hai bạn có cùng thời gian và số lượt lật!";
                NhanBenTrai = "🤝 HÒA";
                TenBenTrai = ten1; ThoiGianBenTrai = tg1; LuotBenTrai = luot1;
                NhanBenPhai = "🤝 HÒA";
                TenBenPhai = ten2; ThoiGianBenPhai = tg2; LuotBenPhai = luot2;
                _coPhaoGiay1v1 = true;
                _amThanh.Phat("chien-thang");
            }
            else if (slotThang == 1)
            {
                TieuDeKetQua1v1 = $"🏆 {ten1.ToUpperInvariant()} CHIẾN THẮNG!";
                PhuDeKetQua1v1 = toiThang
                    ? (doiThuBoCuoc ? "Đối thủ đã bỏ cuộc — bạn được xử thắng!" : "Chúc mừng, bạn đã giải nhanh hơn đối thủ!")
                    : "Bạn đã thua trận này — thử phục thù ván mới nhé!";
                NhanBenTrai = "🏆 WINNER";
                TenBenTrai = ten1; ThoiGianBenTrai = tg1; LuotBenTrai = luot1;
                NhanBenPhai = "LOSER";
                TenBenPhai = ten2; ThoiGianBenPhai = tg2; LuotBenPhai = luot2;
                _coPhaoGiay1v1 = toiThang;
                if (toiThang) _amThanh.Phat("chien-thang");
            }
            else
            {
                TieuDeKetQua1v1 = $"🏆 {ten2.ToUpperInvariant()} CHIẾN THẮNG!";
                PhuDeKetQua1v1 = toiThang
                    ? (doiThuBoCuoc ? "Đối thủ đã bỏ cuộc — bạn được xử thắng!" : "Chúc mừng, bạn đã giải nhanh hơn đối thủ!")
                    : "Bạn đã thua trận này — thử phục thù ván mới nhé!";
                NhanBenTrai = "🏆 WINNER";
                TenBenTrai = ten2; ThoiGianBenTrai = tg2; LuotBenTrai = luot2;
                NhanBenPhai = "LOSER";
                TenBenPhai = ten1; ThoiGianBenPhai = tg1; LuotBenPhai = luot1;
                _coPhaoGiay1v1 = toiThang;
                if (toiThang) _amThanh.Phat("chien-thang");
            }

            OnPropertyChanged(nameof(HienPhaoGiay1v1));
            ThongBaoDauOnline = $"Mã phòng {phong.MaPhong} • Kết quả Winner / Loser đã lưu trên Supabase. Bấm Tái đấu để chơi lại ngay!";

            DangDauOnline = false;
            MaPhongHienTai = string.Empty;
            _maPhongVuaDau = phong.MaPhong;
            _kichThuocBanVuaDau = phong.KichThuocBan;
            _doiThuMoiTaiDau = false;
            ChuyenManHinh(ManHinh.DauOnline);
            DatBuocDauOnline(2);
            CapNhatTrangThaiTaiDau();
            _dongHoDauOnline.Start();
        }

        private async Task TaiDauOnlineAsync()
        {
            if (DangTaiDauOnline || string.IsNullOrEmpty(_maPhongVuaDau)) return;
            string maPhong = _maPhongVuaDau;
            int kichThuoc = _kichThuocBanVuaDau;

            DangTaiDauOnline = true;
            ThongBaoDauOnline = "Đang chuẩn bị tái đấu...";
            try
            {
                int seedMoi = Random.Shared.Next(1, int.MaxValue);
                var (phong, laNguoi1) = await _khoPhongDau.TaiDauAsync(maPhong, TenNguoiChoi, kichThuoc, seedMoi);
                if (phong == null)
                {
                    _dongHoDauOnline.Stop();
                    _maPhongVuaDau = string.Empty;
                    _doiThuMoiTaiDau = false;
                    CapNhatTrangThaiTaiDau();
                    ThongBaoDauOnline = "Phòng cũ không còn khả dụng để tái đấu. Hãy bấm 'Phòng mới'.";
                    return;
                }

                _maPhongVuaDau = string.Empty;
                _doiThuMoiTaiDau = false;
                CapNhatTrangThaiTaiDau();
                _laNguoi1 = laNguoi1;

                if (laNguoi1)
                {
                    _daHoanThanh1v1 = false;
                    KichThuocBan = phong.KichThuocBan;
                    MaPhongHienTai = phong.MaPhong;
                    TenDoiThu = string.Empty;
                    SoCapDoiThu = 0;
                    HienNutSaoChepMa = true;
                    TieuDeChoDoiThu = "ĐANG CHỜ ĐỐI THỦ CHẤP NHẬN TÁI ĐẤU...";
                    MoTaChoDoiThu = $"Chế độ {TenCheDo} • Phòng {phong.MaPhong}. Trận đấu sẽ tự bắt đầu ngay khi đối thủ bấm Tái đấu!";
                    ThongBaoDauOnline = "Đã gửi lời mời tái đấu. Chờ đối thủ xác nhận...";
                    DatBuocDauOnline(1);
                    _dongHoDauOnline.Start();
                }
                else
                {
                    BatDauTran1v1(phong);
                }
            }
            catch (Exception loi)
            {
                ThongBaoDauOnline = "Không thể tái đấu: " + loi.Message;
            }
            finally { DangTaiDauOnline = false; }
        }

        private void SaoChepMaPhong()
        {
            if (string.IsNullOrEmpty(MaPhongHienTai)) return;
            try
            {
                Clipboard.SetText(MaPhongHienTai);
                ThongBaoDauOnline = $"Đã sao chép mã phòng {MaPhongHienTai}!";
            }
            catch
            {
                ThongBaoDauOnline = $"Mã phòng của bạn là: {MaPhongHienTai}";
            }
        }

        private async Task RoiPhongVeSanhAsync()
        {
            if (DangTaiDauOnline) return;
            if (!string.IsNullOrEmpty(MaPhongHienTai) && DangDauOnline && _daHoanThanh1v1)
            {
                if (MessageBox.Show("Bạn đã hoàn thành nhưng đối thủ chưa xong. Rời phòng ngay sẽ bị xử thua, bạn chắc chắn chứ?",
                    "Xác nhận rời phòng", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                    MessageBoxResult.No) != MessageBoxResult.Yes) return;
            }

            DangTaiDauOnline = true;
            try
            {
                await BoCuocHienTaiAsync();
            }
            finally
            {
                DangTaiDauOnline = false;
                MoManHinhDauOnline();
            }
        }

        private async Task BoCuocHienTaiAsync()
        {
            string ma = MaPhongHienTai;
            bool la1 = _laNguoi1;
            DungTrangThaiDauOnline();
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                await _khoPhongDau.BoCuocAsync(ma, la1);
            }
            catch
            {
                // Bỏ qua lỗi mạng khi rời phòng.
            }
        }

        private void DungTrangThaiDauOnline()
        {
            _dongHoDauOnline.Stop();
            _dangDongBoOnline = false;
            _daHoanThanh1v1 = false;
            MaPhongHienTai = string.Empty;
            _maPhongVuaDau = string.Empty;
            _doiThuMoiTaiDau = false;
            TenDoiThu = string.Empty;
            SoCapDoiThu = 0;
            DangDauOnline = false;
            CapNhatTrangThaiTaiDau();
        }

        // Gọi từ DongUngDung() trên UI thread: đẩy sang thread pool để tránh deadlock SynchronizationContext.
        private void BoCuocKhiDongUngDung()
        {
            string ma = MaPhongHienTai;
            bool la1 = _laNguoi1;
            DungTrangThaiDauOnline();
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                Task.Run(() => _khoPhongDau.BoCuocAsync(ma, la1)).Wait(1500);
            }
            catch
            {
                // Không chặn đóng cửa sổ nếu mất mạng.
            }
        }
    }
}
