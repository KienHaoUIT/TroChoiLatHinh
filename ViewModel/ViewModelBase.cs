using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TroChoiLatHinh.ViewModel
{
    // Lớp cơ sở dùng chung cho các ViewModel.
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        // Sự kiện thông báo dữ liệu thay đổi cho giao diện.
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? tenThuocTinh = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(tenThuocTinh));
        }
        protected bool SetProperty<T>(ref T truong, T giaTri,
            [CallerMemberName] string? tenThuocTinh = null)
        {
            if (EqualityComparer<T>.Default.Equals(truong, giaTri)) return false;
            truong = giaTri;
            OnPropertyChanged(tenThuocTinh);
            return true;
        }
    }
}
