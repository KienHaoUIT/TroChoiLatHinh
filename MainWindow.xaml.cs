using System;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using TroChoiLatHinh.ViewModel;

namespace TroChoiLatHinh
{
    // Cửa sổ chính của ứng dụng.
    // DataContext kết nối giao diện với TroChoiViewModel.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                // Lưu cả InnerException để tìm chính xác lỗi XAML trên máy Windows.
                string chiTiet = ex.ToString();
                if (ex is XamlParseException loiXaml)
                {
                    chiTiet = $"XAML: dòng {loiXaml.LineNumber}, cột {loiXaml.LinePosition}\n" + chiTiet;
                }
                string tepLoi = Path.Combine(Path.GetTempPath(), "TroChoiLatHinh_XamlError.txt");
                try
                {
                    File.WriteAllText(tepLoi, chiTiet);
                    chiTiet = $"File chi tiết: {tepLoi}\n\n" + chiTiet;
                }
                catch (Exception)
                {
                    // Vẫn hiện ngoại lệ gốc nếu không thể ghi file.
                }
                MessageBox.Show(chiTiet, "Lỗi khởi tạo giao diện (XAML)",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                throw; // Giữ nguyên ngoại lệ gốc cho trình gỡ lỗi.
            }

            // Giới hạn kích thước ban đầu theo vùng làm việc màn hình.
            var vungLamViec = SystemParameters.WorkArea;
            MinWidth = Math.Min(MinWidth, vungLamViec.Width);
            MinHeight = Math.Min(MinHeight, vungLamViec.Height);
            Width = Math.Min(Width, vungLamViec.Width);
            Height = Math.Min(Height, vungLamViec.Height);

            // Gắn ViewModel làm nguồn dữ liệu cho giao diện.
            var viewModel = new TroChoiViewModel();
            DataContext = viewModel;
            Closed += (_, _) => viewModel.DongUngDung();
        }
    }
}
