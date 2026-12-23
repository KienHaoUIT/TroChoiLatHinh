using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace TroChoiLatHinh.GiaoDien
{
    // Canvas trình diễn pháo giấy một lần mỗi khi màn hình kết quả xuất hiện.
    // Không truy cập ViewModel, SQL hoặc đồng hồ trò chơi.
    public class PhaoGiay : Canvas
    {
        private readonly Random _ngauNhien = new();
        private bool _daPhat;
        // Brush đã Freeze hài hòa với tông Xanh rừng, dùng chung cho mọi mảnh pháo giấy.
        private static readonly SolidColorBrush[] Mau = TaoBangMau(
            Color.FromRgb(31, 122, 90), Color.FromRgb(61, 184, 139),
            Color.FromRgb(245, 183, 53), Color.FromRgb(239, 111, 108),
            Color.FromRgb(92, 164, 219));

        private static SolidColorBrush[] TaoBangMau(params Color[] cacMau)
        {
            var ketQua = new SolidColorBrush[cacMau.Length];
            for (int i = 0; i < cacMau.Length; i++)
            {
                ketQua[i] = new SolidColorBrush(cacMau[i]);
                ketQua[i].Freeze();
            }
            return ketQua;
        }

        public PhaoGiay()
        {
            Width = 960;
            Height = 720;
            ClipToBounds = true;
            IsHitTestVisible = false;
            Loaded += (_, _) => CapNhat();
            IsVisibleChanged += (_, _) => CapNhat();
            Unloaded += (_, _) => Dung();
        }

        private void Dung()
        {
            Children.Clear();
            _daPhat = false;
        }

        private void CapNhat()
        {
            if (!IsVisible || !IsLoaded)
            {
                Dung();
                return;
            }
            if (_daPhat) return;
            _daPhat = true;

            for (int i = 0; i < 36; i++)
            {
                double x = 35 + _ngauNhien.NextDouble() * 890;
                double batDau = -25 - _ngauNhien.NextDouble() * 120;
                double dich = 430 + _ngauNhien.NextDouble() * 280;
                double giay = 1.25 + _ngauNhien.NextDouble() * 0.8;
                var manh = new Rectangle
                {
                    Width = 6 + _ngauNhien.Next(7),
                    Height = 10 + _ngauNhien.Next(9),
                    Fill = Mau[i % Mau.Length],
                    RadiusX = 2, RadiusY = 2,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    Opacity = 0.9
                };
                var xoay = new RotateTransform();
                manh.RenderTransform = xoay;
                SetLeft(manh, x);
                SetTop(manh, batDau);
                Children.Add(manh);

                var tre = TimeSpan.FromSeconds(_ngauNhien.NextDouble() * 0.25);
                var thoiLuong = new Duration(TimeSpan.FromSeconds(giay));
                manh.BeginAnimation(TopProperty, new DoubleAnimation(batDau, dich, thoiLuong)
                { BeginTime = tre, EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } });
                manh.BeginAnimation(LeftProperty, new DoubleAnimation(x, x + _ngauNhien.Next(-65, 66), thoiLuong)
                { BeginTime = tre });
                xoay.BeginAnimation(RotateTransform.AngleProperty,
                    new DoubleAnimation(0, _ngauNhien.Next(-480, 481), thoiLuong) { BeginTime = tre });
                var moDan = new DoubleAnimationUsingKeyFrames { BeginTime = tre, Duration = thoiLuong };
                moDan.KeyFrames.Add(new LinearDoubleKeyFrame(0.9, KeyTime.FromTimeSpan(TimeSpan.Zero)));
                moDan.KeyFrames.Add(new LinearDoubleKeyFrame(0.9, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(giay * 0.55))));
                moDan.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(giay))));
                manh.BeginAnimation(OpacityProperty, moDan);
            }
        }
    }
}
