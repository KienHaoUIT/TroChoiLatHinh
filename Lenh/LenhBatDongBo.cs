using System.Windows.Input;

namespace TroChoiLatHinh.Lenh
{
    // ICommand bất đồng bộ: mỗi lệnh chỉ chạy một lần tại một thời điểm.
    // Execute là async void theo hợp đồng ICommand; mọi ngoại lệ Task đều được bắt.
    public sealed class LenhBatDongBo : ICommand
    {
        private readonly Func<object?, Task> _hanhDong;
        private readonly Action<Exception> _baoLoi;
        private readonly Predicate<object?>? _dieuKien;
        private bool _dangChay;

        public LenhBatDongBo(Func<object?, Task> hanhDong, Action<Exception> baoLoi,
            Predicate<object?>? dieuKien = null)
        {
            _hanhDong = hanhDong;
            _baoLoi = baoLoi;
            _dieuKien = dieuKien;
        }

        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => !_dangChay && (_dieuKien?.Invoke(parameter) ?? true);
        public void CapNhatTrangThai() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;
            _dangChay = true;
            try
            {
                CapNhatTrangThai();
                await _hanhDong(parameter);
            }
            catch (Exception loi) { _baoLoi(loi); }
            finally
            {
                _dangChay = false;
                CapNhatTrangThai();
            }
        }
    }
}
