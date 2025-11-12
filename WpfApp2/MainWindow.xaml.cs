using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace ReideN
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // === 🔄 Yardımcı Fonksiyon: Grid Geçiş Animasyonu ===
        private void SwitchGrid(Grid showGrid, Grid hideGrid)
        {
            // Önce gizlenecek grid'e fade out
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180));
            fadeOut.Completed += (s, e) =>
            {
                hideGrid.Visibility = Visibility.Collapsed;

                // Yeni grid fade in
                showGrid.Visibility = Visibility.Visible;
                DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180));
                showGrid.BeginAnimation(OpacityProperty, fadeIn);
            };

            hideGrid.BeginAnimation(OpacityProperty, fadeOut);
        }

        // === 🏠 Anasayfa Butonu ===
        private void Anasayfa_Click(object sender, RoutedEventArgs e)
        {
            if (HomeGrid.Visibility == Visibility.Visible)
                return;

            SwitchGrid(HomeGrid, IslemlerGrid);
        }

        // === ⚒️ İşlemler Butonu ===
        private void Islemler_Click(object sender, RoutedEventArgs e)
        {
            if (IslemlerGrid.Visibility == Visibility.Visible)
                return;

            SwitchGrid(IslemlerGrid, HomeGrid);
        }

        // === 🎮 Oyun Ekle Butonu ===
        private void OyunEkle_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🕹️ Yeni oyun ekleme arayüzü yakında eklenecek!", "ReideN Launcher", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
