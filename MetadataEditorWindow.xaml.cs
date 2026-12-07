using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using TNMediaPlayer.Models;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class MetadataEditorWindow : Window
    {
        private readonly MediaItem _item;
        private readonly MainWindow _mainWindow;
        private byte[]? _coverArt;

        public MetadataEditorWindow(MainWindow mainWindow, MediaItem item)
        {
            InitializeComponent();
            Owner = mainWindow;
            _mainWindow = mainWindow;
            _item = item;
            TxtFilePath.Text = item.FilePath;
            var data = MediaMetadataService.Read(item.FilePath);
            TxtTitle.Text = data.Title;
            TxtArtist.Text = data.Artist;
            TxtAlbumArtist.Text = data.AlbumArtist;
            TxtAlbum.Text = data.Album;
            TxtGenre.Text = data.Genre;
            TxtYear.Text = data.Year;
            TxtTrack.Text = data.TrackNumber;
            _coverArt = data.CoverArt;
            RefreshCover();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void ChooseCover_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Image files|*.jpg;*.jpeg;*.png", Multiselect = false };
            if (dialog.ShowDialog(this) != true) return;
            byte[] bytes = File.ReadAllBytes(dialog.FileName);
            if (bytes.Length > 10 * 1024 * 1024)
            {
                MessageBox.Show(this, LocalizationService.Instance["MetadataCoverTooLarge"], LocalizationService.Instance["MetadataEditorTitle"], MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _coverArt = bytes;
            RefreshCover();
        }

        private void RemoveCover_Click(object sender, RoutedEventArgs e) { _coverArt = null; RefreshCover(); }

        private void RefreshCover()
        {
            ImgCover.Source = null;
            if (_coverArt?.Length > 0)
            {
                using var stream = new MemoryStream(_coverArt);
                var image = new BitmapImage();
                image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad; image.StreamSource = stream; image.EndInit(); image.Freeze();
                ImgCover.Source = image;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var answer = MessageBox.Show(this, LocalizationService.Instance["MetadataConfirmWrite"], LocalizationService.Instance["MetadataConfirmTitle"], MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
            if (answer != MessageBoxResult.Yes) return;
            try
            {
                _mainWindow.StopForMetadataEdit(_item.FilePath);
                var data = new MediaMetadata
                {
                    Title = TxtTitle.Text.Trim(), Artist = TxtArtist.Text.Trim(), AlbumArtist = TxtAlbumArtist.Text.Trim(),
                    Album = TxtAlbum.Text.Trim(), Genre = TxtGenre.Text.Trim(), Year = TxtYear.Text.Trim(),
                    TrackNumber = TxtTrack.Text.Trim(), CoverArt = _coverArt, HasTagData = true
                };
                MediaMetadataService.WriteMp3(_item.FilePath, data);
                MediaMetadataService.Apply(_item, data, true);
                _item.CoverArtData = _coverArt;
                _item.NotifyMetadataChanged();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, LocalizationService.Instance["MetadataSaveFailed"] + "\n\n" + ex.Message, LocalizationService.Instance["MetadataEditorTitle"], MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
