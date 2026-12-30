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

        private sealed record KetQuaChoGuiOnline(
            string MaPhong, bool LaNguoi1, int MaLuot, int SoCap, int SoLuot, int ThoiGianMs);

        private string _maPhongNhap = string.Empty;
        private string _maPhongHienTai = string.Empty;
        private int _maLuotHienTai = 1;
        private string _maPhongVuaDau = string.Empty;
        private int _maLuotVuaDau;
        private int _kichThuocBanVuaDau = 2;
        private bool _doiThuMoiTaiDau;
        private bool _toiDaXacNhanTaiDau;
        private KetQuaChoGuiOnline? _ketQuaChoGui;
        private int _soLanLoiMangLienTiep;
        private string _thongBaoDauOnline = string.Empty;
        private string _tenDoiThu = string.Empty;
        private int _soCapDoiThu;
        private int _thoiGianHoanThanhMs;

        private string _tieuDeChoDoiThu = string.Empty;
        private string _moTaChoDoiThu = string.Empty;
        private bool _hienNutSaoChepMa;

        private string _tieuDeKetQua1v1 = string.Empty;
        private string _phuDeKetQua1v1 = string.Empty;
        private string _trangThaiKetQua1v1 = "thang";
        private string _nhanHuyHieu1v1 = "🏆 VICTORY";
        private string _tenNguoiThang1v1 = string.Empty;
        private string _diemChienThang1v1 = string.Empty;
        private string _thongSoChienThang1v1 = string.Empty;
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

        public string TrangThaiKetQua1v1
        {
            get => _trangThaiKetQua1v1;
            private set => SetProperty(ref _trangThaiKetQua1v1, value);
        }

        public string NhanHuyHieu1v1
        {
            get => _nhanHuyHieu1v1;
            private set => SetProperty(ref _nhanHuyHieu1v1, value);
        }

        public string TenNguoiThang1v1
        {
            get => _tenNguoiThang1v1;
            private set => SetProperty(ref _tenNguoiThang1v1, value);
        }

        public string DiemChienThang1v1
        {
            get => _diemChienThang1v1;
            private set => SetProperty(ref _diemChienThang1v1, value);
        }

        public string ThongSoChienThang1v1
        {
            get => _thongSoChienThang1v1;
            private set => SetProperty(ref _thongSoChienThang1v1, value);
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
                _toiDaXacNhanTaiDau = false;
                _ketQuaChoGui = null;
                _soLanLoiMangLienTiep = 0;
                _maLuotHienTai = phong.MaLuot;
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
            _toiDaXacNhanTaiDau = false;
            _ketQuaChoGui = null;
            _soLanLoiMangLienTiep = 0;
            _maPhongVuaDau = string.Empty;
            _maLuotVuaDau = 0;
            _doiThuMoiTaiDau = false;
            CapNhatTrangThaiTaiDau();

            DatLaiHoTroChoi();
            KichThuocBan = phong.KichThuocBan;
            _maLuotHienTai = phong.MaLuot;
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
            int maLuot = _maLuotHienTai;
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                await _khoPhongDau.CapNhatTienDoAsync(ma, _laNguoi1, maLuot, soCap, soLuot);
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
            _ketQuaChoGui = new KetQuaChoGuiOnline(
                MaPhongHienTai, _laNguoi1, _maLuotHienTai, SoCapDaTim, SoLuotLat, _thoiGianHoanThanhMs);
            DangLuuKetQua = true;
            CapNhatLenhChoi();

            try
            {
                if (BatHieuUngChuyenDong) await Task.Delay(520);
                if (_daDong) return;

                var choGui = _ketQuaChoGui;
                var phong = await _khoPhongDau.HoanThanhAsync(
                    choGui.MaPhong, choGui.LaNguoi1, choGui.MaLuot,
                    choGui.SoCap, choGui.SoLuot, choGui.ThoiGianMs);

                if (_daDong) return;

                _ketQuaChoGui = null;
                _soLanLoiMangLienTiep = 0;
                ChuyenManHinh(ManHinh.DauOnline);

                if (phong != null && phong.TrangThai == "ket_thuc")
                {
                    HienKetQua1v1(phong);
                }
                else
                {
                    HienManHinhChoSauHoanThanh();
                }
            }
            catch (Exception loi)
            {
                if (_daDong) return;
                ChuyenManHinh(ManHinh.DauOnline);
                HienNutSaoChepMa = false;
                TieuDeChoDoiThu = "MẤT KẾT NỐI — ĐANG THỬ GỬI LẠI KẾT QUẢ...";
                MoTaChoDoiThu = $"Thời gian đã chốt của bạn: {PhongDau.DinhDangThoiGian(_thoiGianHoanThanhMs, false)} ({SoLuotLat} lượt). " +
                                "Hệ thống đang tự động gửi lại kết quả lên máy chủ...";
                ThongBaoDauOnline = "Mất kết nối khi gửi kết quả, đang tự thử lại: " + loi.Message;
                DatBuocDauOnline(1);
                _dongHoDauOnline.Start();
            }
            finally
            {
                DangLuuKetQua = false;
            }
        }

        private void HienManHinhChoSauHoanThanh()
        {
            HienNutSaoChepMa = false;
            TieuDeChoDoiThu = "BẠN ĐÃ HOÀN THÀNH!";
            MoTaChoDoiThu = $"Thời gian của bạn: {PhongDau.DinhDangThoiGian(_thoiGianHoanThanhMs, false)} ({SoLuotLat} lượt). " +
                            $"Đang chờ {TenDoiThu} ({SoCapDoiThu}/{SoCapCanTim} cặp)...";
            ThongBaoDauOnline = "Kết quả sẽ tự động hiển thị ngay khi đối thủ hoàn thành (hoặc quá hạn mất kết nối).";
            DatBuocDauOnline(1);
            _dongHoDauOnline.Start();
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
                        _maLuotVuaDau = 0;
                        _doiThuMoiTaiDau = false;
                        ThongBaoDauOnline = "Đối thủ đã rời phòng. Bạn có thể bấm 'Phòng mới' để tạo trận khác.";
                        CapNhatTrangThaiTaiDau();
                    }
                    else if (phongVuaDau.MaLuot == _maLuotVuaDau && phongVuaDau.TrangThai == "ket_thuc")
                    {
                        bool doiThuSanSang = _laNguoi1 ? phongVuaDau.SanSangTaiDau2 : phongVuaDau.SanSangTaiDau1;
                        if (doiThuSanSang && !_doiThuMoiTaiDau)
                        {
                            string tenDoiThuMoi = _laNguoi1 ? (phongVuaDau.TenNguoi2 ?? "Đối thủ") : phongVuaDau.TenNguoi1;
                            _doiThuMoiTaiDau = true;
                            ThongBaoDauOnline = $"🔥 {tenDoiThuMoi} muốn tái đấu (Ván #{phongVuaDau.MaLuot + 1})! Bấm 'CHẤP NHẬN TÁI ĐẤU' để vào trận ngay!";
                            CapNhatTrangThaiTaiDau();
                        }
                        else if (!doiThuSanSang && _doiThuMoiTaiDau)
                        {
                            _doiThuMoiTaiDau = false;
                            ThongBaoDauOnline = "Đối thủ đã hủy lời mời tái đấu. Bạn có thể bấm 'Tái đấu' hoặc 'Phòng mới'.";
                            CapNhatTrangThaiTaiDau();
                        }
                    }
                    return;
                }

                if (_ketQuaChoGui is { } choGui)
                {
                    var phongGuiLai = await _khoPhongDau.HoanThanhAsync(
                        choGui.MaPhong, choGui.LaNguoi1, choGui.MaLuot,
                        choGui.SoCap, choGui.SoLuot, choGui.ThoiGianMs);
                    if (_daDong) return;

                    _ketQuaChoGui = null;
                    _soLanLoiMangLienTiep = 0;

                    if (phongGuiLai != null && phongGuiLai.TrangThai == "ket_thuc")
                    {
                        HienKetQua1v1(phongGuiLai);
                    }
                    else if (phongGuiLai != null && phongGuiLai.TrangThai == "huy")
                    {
                        DungTrangThaiDauOnline();
                        ThongBaoDauOnline = "Trận đấu đã bị hủy do cả hai bên mất kết nối quá thời hạn.";
                        DatBuocDauOnline(0);
                        ChuyenManHinh(ManHinh.DauOnline);
                    }
                    else
                    {
                        HienManHinhChoSauHoanThanh();
                    }
                    return;
                }

                var phong = _toiDaXacNhanTaiDau
                    ? await _khoPhongDau.LayPhongAsync(MaPhongHienTai)
                    : await _khoPhongDau.NhipTimAsync(MaPhongHienTai, _laNguoi1, _maLuotHienTai);
                if (_daDong || phong == null || phong.MaPhong != MaPhongHienTai) return;

                _soLanLoiMangLienTiep = 0;

                if (phong.TrangThai == "huy")
                {
                    DungTrangThaiDauOnline();
                    ThongBaoDauOnline = "Phòng đấu đã bị hủy do mất kết nối hoặc chủ phòng rời đi.";
                    DatBuocDauOnline(0);
                    ChuyenManHinh(ManHinh.DauOnline);
                    return;
                }

                if (LaManHinhDauOnline && LaBuocChoDoiThu && !DangDauOnline)
                {
                    if (_toiDaXacNhanTaiDau)
                    {
                        if (phong.MaLuot > _maLuotHienTai && phong.TrangThai == "dang_choi")
                            BatDauTran1v1(phong);
                        return;
                    }

                    if (phong.TrangThai == "dang_choi")
                    {
                        BatDauTran1v1(phong);
                        return;
                    }
                    if (phong.TrangThai == "ket_thuc" && phong.MaLuot == _maLuotHienTai)
                    {
                        HienKetQua1v1(phong);
                        return;
                    }
                }

                if (DangDauOnline && phong.MaLuot == _maLuotHienTai)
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
                _soLanLoiMangLienTiep++;
                if (_soLanLoiMangLienTiep >= 3 && !_daDong)
                {
                    ThongBaoDauOnline = _ketQuaChoGui is not null
                        ? $"⚠ Mất kết nối mạng (thử lại lần {_soLanLoiMangLienTiep}). Kết quả của bạn đã được giữ lại và sẽ tự gửi khi có mạng..."
                        : $"⚠ Mất kết nối mạng (lần {_soLanLoiMangLienTiep}). Đang tự động kết nối lại...";
                }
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
            string tg1 = PhongDau.DinhDangThoiGian(phong.ThoiGianMs1, phong.BoCuoc1, phong.MatKetNoi1);
            string tg2 = PhongDau.DinhDangThoiGian(phong.ThoiGianMs2, phong.BoCuoc2, phong.MatKetNoi2);
            string luot1 = $"{phong.SoLuot1} lượt";
            string luot2 = $"{phong.SoLuot2} lượt";

            bool toiThang = (slotThang == 1 && _laNguoi1) || (slotThang == 2 && !_laNguoi1);
            bool doiThuBoCuoc = (_laNguoi1 && phong.BoCuoc2) || (!_laNguoi1 && phong.BoCuoc1);
            bool doiThuMatKetNoi = (_laNguoi1 && phong.MatKetNoi2) || (!_laNguoi1 && phong.MatKetNoi1);
            bool toiMatKetNoi = (_laNguoi1 && phong.MatKetNoi1) || (!_laNguoi1 && phong.MatKetNoi2);

            string phuDeThang = doiThuMatKetNoi
                ? "Đối thủ đã mất kết nối quá thời hạn — bạn được xử thắng!"
                : (doiThuBoCuoc ? "Đối thủ đã bỏ cuộc — bạn được xử thắng!" : "Chúc mừng, bạn đã giải nhanh hơn đối thủ!");
            string phuDeThua = toiMatKetNoi
                ? "Bạn đã bị xử thua do mất kết nối quá thời hạn."
                : "Bạn đã thua trận này — thử phục thù ván mới nhé!";

            int diem1 = phong.ThoiGianMs1.HasValue
                ? DichVu.TinhDiem.Tinh(phong.SoLuot1, (int)Math.Round(phong.ThoiGianMs1.Value / 1000.0), 0, 0)
                : 0;
            int diem2 = phong.ThoiGianMs2.HasValue
                ? DichVu.TinhDiem.Tinh(phong.SoLuot2, (int)Math.Round(phong.ThoiGianMs2.Value / 1000.0), 0, 0)
                : 0;

            if (slotThang == 0)
            {
                TrangThaiKetQua1v1 = "hoa";
                NhanHuyHieu1v1 = "🤝 DRAW • HÒA";
                TenNguoiThang1v1 = $"{ten1}  &  {ten2}";
                DiemChienThang1v1 = $"{Math.Max(diem1, diem2):N0} ĐIỂM";
                ThongSoChienThang1v1 = $"⏱ {tg1}  •  🔄 {luot1}";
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
                TrangThaiKetQua1v1 = toiThang ? "thang" : "thua";
                NhanHuyHieu1v1 = toiThang ? "🏆 VICTORY" : "💔 DEFEAT";
                TenNguoiThang1v1 = toiThang
                    ? $"👑 {ten1.ToUpperInvariant()}"
                    : $"🏆 NGƯỜI THẮNG: {ten1.ToUpperInvariant()}";
                DiemChienThang1v1 = phong.ThoiGianMs1.HasValue ? $"{diem1:N0} ĐIỂM" : "CHIẾN THẮNG";
                ThongSoChienThang1v1 = phong.ThoiGianMs1.HasValue
                    ? $"⏱ {tg1}  •  🔄 {luot1}"
                    : (phong.MatKetNoi2 ? "Đối thủ mất kết nối" : "Đối thủ bỏ cuộc");
                TieuDeKetQua1v1 = $"🏆 {ten1.ToUpperInvariant()} CHIẾN THẮNG!";
                PhuDeKetQua1v1 = toiThang ? phuDeThang : phuDeThua;
                NhanBenTrai = "🏆 WINNER";
                TenBenTrai = ten1; ThoiGianBenTrai = tg1; LuotBenTrai = luot1;
                NhanBenPhai = "LOSER";
                TenBenPhai = ten2; ThoiGianBenPhai = tg2; LuotBenPhai = luot2;
                _coPhaoGiay1v1 = toiThang;
                if (toiThang) _amThanh.Phat("victory-1v1");
                else _amThanh.Phat("defeat-1v1");
            }
            else
            {
                TrangThaiKetQua1v1 = toiThang ? "thang" : "thua";
                NhanHuyHieu1v1 = toiThang ? "🏆 VICTORY" : "💔 DEFEAT";
                TenNguoiThang1v1 = toiThang
                    ? $"👑 {ten2.ToUpperInvariant()}"
                    : $"🏆 NGƯỜI THẮNG: {ten2.ToUpperInvariant()}";
                DiemChienThang1v1 = phong.ThoiGianMs2.HasValue ? $"{diem2:N0} ĐIỂM" : "CHIẾN THẮNG";
                ThongSoChienThang1v1 = phong.ThoiGianMs2.HasValue
                    ? $"⏱ {tg2}  •  🔄 {luot2}"
                    : (phong.MatKetNoi1 ? "Đối thủ mất kết nối" : "Đối thủ bỏ cuộc");
                TieuDeKetQua1v1 = $"🏆 {ten2.ToUpperInvariant()} CHIẾN THẮNG!";
                PhuDeKetQua1v1 = toiThang ? phuDeThang : phuDeThua;
                NhanBenTrai = "🏆 WINNER";
                TenBenTrai = ten2; ThoiGianBenTrai = tg2; LuotBenTrai = luot2;
                NhanBenPhai = "LOSER";
                TenBenPhai = ten1; ThoiGianBenPhai = tg1; LuotBenPhai = luot1;
                _coPhaoGiay1v1 = toiThang;
                if (toiThang) _amThanh.Phat("victory-1v1");
                else _amThanh.Phat("defeat-1v1");
            }

            OnPropertyChanged(nameof(HienPhaoGiay1v1));

            bool doiThuDaMoi = _laNguoi1 ? phong.SanSangTaiDau2 : phong.SanSangTaiDau1;
            string tenDoiThu = _laNguoi1 ? ten2 : ten1;

            DangDauOnline = false;
            MaPhongHienTai = string.Empty;
            _maPhongVuaDau = phong.MaPhong;
            _maLuotVuaDau = phong.MaLuot;
            _kichThuocBanVuaDau = phong.KichThuocBan;
            _doiThuMoiTaiDau = doiThuDaMoi;
            _toiDaXacNhanTaiDau = false;

            ThongBaoDauOnline = doiThuDaMoi
                ? $"🔥 {tenDoiThu} muốn tái đấu (Ván #{phong.MaLuot + 1})! Bấm 'CHẤP NHẬN TÁI ĐẤU' để vào trận ngay!"
                : $"Phòng {phong.MaPhong} • Ván #{phong.MaLuot} đã kết thúc. Bấm Tái đấu để chơi ván mới!";

            ChuyenManHinh(ManHinh.DauOnline);
            DatBuocDauOnline(2);
            CapNhatTrangThaiTaiDau();
            _dongHoDauOnline.Start();
        }

        private async Task TaiDauOnlineAsync()
        {
            if (DangTaiDauOnline || string.IsNullOrEmpty(_maPhongVuaDau) || _maLuotVuaDau < 1) return;
            string maPhong = _maPhongVuaDau;
            int maLuot = _maLuotVuaDau;
            int kichThuoc = _kichThuocBanVuaDau;

            DangTaiDauOnline = true;
            ThongBaoDauOnline = "Đang xác nhận tái đấu...";
            try
            {
                int seedMoi = Random.Shared.Next(1, int.MaxValue);
                var (phong, daBatDauLuotMoi) = await _khoPhongDau.TaiDauAsync(
                    maPhong, _laNguoi1, maLuot, kichThuoc, seedMoi);
                if (phong == null)
                {
                    _dongHoDauOnline.Stop();
                    _maPhongVuaDau = string.Empty;
                    _maLuotVuaDau = 0;
                    _doiThuMoiTaiDau = false;
                    CapNhatTrangThaiTaiDau();
                    ThongBaoDauOnline = "Phòng cũ không còn khả dụng để tái đấu. Hãy bấm 'Phòng mới'.";
                    return;
                }

                if (daBatDauLuotMoi)
                {
                    BatDauTran1v1(phong);
                }
                else
                {
                    _maPhongVuaDau = string.Empty;
                    _maLuotVuaDau = 0;
                    _doiThuMoiTaiDau = false;
                    _toiDaXacNhanTaiDau = true;
                    _daHoanThanh1v1 = false;
                    _maLuotHienTai = phong.MaLuot;
                    KichThuocBan = phong.KichThuocBan;
                    MaPhongHienTai = phong.MaPhong;
                    TenDoiThu = _laNguoi1 ? (phong.TenNguoi2 ?? "Đối thủ") : phong.TenNguoi1;
                    SoCapDoiThu = 0;
                    HienNutSaoChepMa = false;
                    TieuDeChoDoiThu = "ĐANG CHỜ ĐỐI THỦ XÁC NHẬN TÁI ĐẤU...";
                    MoTaChoDoiThu = $"Phòng {phong.MaPhong} • Ván #{phong.MaLuot + 1} sẽ tự bắt đầu ngay khi {TenDoiThu} xem xong kết quả và bấm Tái đấu!";
                    ThongBaoDauOnline = "Đã gửi xác nhận tái đấu. Kết quả ván trước vẫn được giữ cho đối thủ xem.";
                    CapNhatTrangThaiTaiDau();
                    DatBuocDauOnline(1);
                    _dongHoDauOnline.Start();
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
            int maLuot = _maLuotHienTai;
            DungTrangThaiDauOnline();
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                await _khoPhongDau.BoCuocAsync(ma, la1, maLuot);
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
            _toiDaXacNhanTaiDau = false;
            _ketQuaChoGui = null;
            _soLanLoiMangLienTiep = 0;
            MaPhongHienTai = string.Empty;
            _maLuotHienTai = 1;
            _maPhongVuaDau = string.Empty;
            _maLuotVuaDau = 0;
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
            int maLuot = _maLuotHienTai;
            DungTrangThaiDauOnline();
            if (string.IsNullOrEmpty(ma)) return;
            try
            {
                Task.Run(() => _khoPhongDau.BoCuocAsync(ma, la1, maLuot)).Wait(1500);
            }
            catch
            {
                // Không chặn đóng cửa sổ nếu mất mạng.
            }
        }
    }
}
