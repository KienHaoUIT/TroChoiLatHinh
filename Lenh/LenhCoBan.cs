using System;
using System.Windows.Input;

namespace TroChoiLatHinh.Lenh
{
    // Lớp LenhCoBan triển khai ICommand.
    // Lớp này giúp các nút giao diện gọi chức năng trong ViewModel.
    public class LenhCoBan : ICommand
    {
        // Hành động sẽ được thực hiện khi người dùng gọi lệnh.
        private readonly Action<object?> _hanhDong;

        // Điều kiện kiểm tra lệnh có được phép thực hiện hay không.
        private readonly Predicate<object?>? _dieuKien;

        // Hàm khởi tạo nhận hành động và điều kiện thực hiện.
        public LenhCoBan(
            Action<object?> hanhDong,
            Predicate<object?>? dieuKien = null)
        {
            _hanhDong = hanhDong;
            _dieuKien = dieuKien;
        }

        // Kiểm tra lệnh có được phép thực hiện hay không.
        public bool CanExecute(object? parameter)
        {
            return _dieuKien == null || _dieuKien(parameter);
        }

        // Thực hiện chức năng khi người dùng nhấn nút.
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                _hanhDong(parameter);
            }
        }

        // Sự kiện thông báo khi điều kiện thực hiện lệnh thay đổi.
        public event EventHandler? CanExecuteChanged;

        // Yêu cầu WPF kiểm tra lại CanExecute().
        public void CapNhatTrangThai()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
