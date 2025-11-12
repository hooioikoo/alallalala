using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace ReideN
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly DispatcherTimer _heroRotationTimer;
        private GameInfo _selectedGame;

        public ObservableCollection<GameInfo> Games { get; } = new ObservableCollection<GameInfo>();

        public GameInfo SelectedGame
        {
            get => _selectedGame;
            set
            {
                if (_selectedGame == value)
                {
                    return;
                }

                _selectedGame = value;
                OnPropertyChanged(nameof(SelectedGame));

                _heroRotationTimer.Stop();
                _heroRotationTimer.Start();
            }
        }

        public MainWindow()
        {
            InitializeComponent();

            _heroRotationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(10)
            };
            _heroRotationTimer.Tick += HeroRotationTimerOnTick;

            DataContext = this;

            SeedGames();

            if (Games.Count > 0)
            {
                SelectedGame = Games[0];
            }

            _heroRotationTimer.Start();
        }

        // Helper to animate grid switching between sections
        private void SwitchGrid(Grid showGrid, Grid hideGrid)
        {
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180));
            fadeOut.Completed += (s, e) =>
            {
                hideGrid.Visibility = Visibility.Collapsed;

                showGrid.Visibility = Visibility.Visible;
                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180));
                showGrid.BeginAnimation(OpacityProperty, fadeIn);
            };

            hideGrid.BeginAnimation(OpacityProperty, fadeOut);
        }

        private void Anasayfa_Click(object sender, RoutedEventArgs e)
        {
            if (HomeGrid.Visibility == Visibility.Visible)
            {
                return;
            }

            SwitchGrid(HomeGrid, IslemlerGrid);
        }

        private void Islemler_Click(object sender, RoutedEventArgs e)
        {
            if (IslemlerGrid.Visibility == Visibility.Visible)
            {
                return;
            }

            SwitchGrid(IslemlerGrid, HomeGrid);
        }

        private void OyunEkle_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("🕹️ Yeni oyun ekleme arayüzü yakında eklenecek!", "ReideN Launcher", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Kutuphane_Click(object sender, RoutedEventArgs e)
        {
        }
        private void HeroRotationTimerOnTick(object sender, EventArgs e)
        {
            if (Games.Count == 0 || SelectedGame == null)
            {
                return;
            }

            var currentIndex = Games.IndexOf(SelectedGame);
            if (currentIndex < 0)
            {
                currentIndex = 0;
            }

            var nextIndex = (currentIndex + 1) % Games.Count;
            SelectedGame = Games[nextIndex];
        }

        private void SeedGames()
        {
            Games.Clear();

            Games.Add(new GameInfo
            {
                Title = "Lies of P",
                Subtitle = "Yalan mı, doğrudur mu? Lies of P parket kitaphanende!",
                Description = "Yalanların gölgesindeki Krat şehrini kurtarmak için kukla gibi savaş, kaderini kendin yaz.",
                Category = "Öne Çıkan",
                Tagline = "Soulslike",
                HeroImage = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1627720/header.jpg?t=1754552654",
                ThumbnailImage = "https://cdn.cloudflare.steamstatic.com/steam/apps/1627720/logo.png",
                Features = new[] { "Soulslike", "Tek Oyunculu", "Gamepad Destekli" },
                PlayerCount = "128.420",
                ReviewScore = "4,8 / 5",
                UpdateInfo = "12 Saat Önce"
            });

            Games.Add(new GameInfo
            {
                Title = "Red Dead Redemption 2",
                Subtitle = "Arthur Morgan ile Vahşi Batı'da hayatta kal.",
                Description = "Dutch Van Der Linde çetesinin çöküşünü sinematik bir anlatımla yaşa ve Amerika'nın vahşi kalbine tanıklık et.",
                Category = "Kütüphanemde",
                Tagline = "Rockstar",
                HeroImage = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1174180/header.jpg?t=1720558643",
                ThumbnailImage = "https://cdn.cloudflare.steamstatic.com/steam/apps/1174180/logo.png",
                Features = new[] { "Açık Dünya", "Hikaye Odaklı", "Çevrimdışı" },
                PlayerCount = "86.912",
                ReviewScore = "97 Metacritic",
                UpdateInfo = "3 Gün Önce"
            });

            Games.Add(new GameInfo
            {
                Title = "Final Fantasy XVI",
                Subtitle = "Valisthea kristallerinin kaderini değiştir.",
                Description = "Dominant'ların gücünü kullan, ikonik Eikon savaşlarına katıl ve Clive Rosfield'ın hikâyesine yön ver.",
                Category = "Yeni",
                Tagline = "JRPG",
                HeroImage = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/2515020/header.jpg?t=1749182199",
                ThumbnailImage = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/1608070/capsule_184x69.jpg",
                Features = new[] { "JRPG", "Sinematik", "Gamepad" },
                PlayerCount = "42.650",
                ReviewScore = "90 OpenCritic",
                UpdateInfo = "1 Hafta Önce"
            });

            Games.Add(new GameInfo
            {
                Title = "Doom Eternal",
                Subtitle = "Cehennem ordularını yok et.",
                Description = "Slayer'ın cephaneliğini konuştur, platform aksiyonuyla şeytanları parçala ve dünyayı kurtar.",
                Category = "Favoriler",
                Tagline = "FPS",
                HeroImage = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/782330/header.jpg?t=1755109910",
                ThumbnailImage = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/782330/logo.png",
                Features = new[] { "Hızlı FPS", "Ultra Şiddet", "Ray Tracing" },
                PlayerCount = "23.104",
                ReviewScore = "Çok Olumlu",
                UpdateInfo = "5 Gün Önce"
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public class GameInfo
        {
            public string Title { get; set; } = string.Empty;

            public string Subtitle { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public string Category { get; set; } = string.Empty;

            public string Tagline { get; set; } = string.Empty;

            public string HeroImage { get; set; } = string.Empty;

            public string ThumbnailImage { get; set; } = string.Empty;

            public string[] Features { get; set; } = new string[0];

            public string PlayerCount { get; set; } = string.Empty;

            public string ReviewScore { get; set; } = string.Empty;

            public string UpdateInfo { get; set; } = string.Empty;
        }
    }
}
