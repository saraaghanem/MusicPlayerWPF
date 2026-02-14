using finalprojectC_.models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;
using System.IO;
using System.Linq;


namespace finalprojectC_.ViewModels
{
    public class EditSongViewModel : INotifyPropertyChanged
    {
        public SongMetadata Metadata { get; }

        public ObservableCollection<string> ExtraImages { get; }

        private string _trackName;
        public string TrackName
        {
            get => _trackName;
            set { _trackName = value; OnPropertyChanged(); }
        }

        private BitmapImage? _currentImage;
        public BitmapImage? CurrentImage
        {
            get => _currentImage;
            set { _currentImage = value; OnPropertyChanged(); }
        }

        public EditSongViewModel(SongMetadata metadata)
        {
            Metadata = metadata;
            TrackName = metadata.TrackName ?? "";
            ExtraImages = new ObservableCollection<string>(metadata.ExtraImages ?? new());

            RefreshCurrentImage();
        }

        public void RefreshCurrentImage()
        {
            var first = ExtraImages.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(first) && File.Exists(first))
                CurrentImage = new BitmapImage(new Uri(first));
            else if (!string.IsNullOrWhiteSpace(Metadata.ArtworkUrl))
                CurrentImage = new BitmapImage(new Uri(Metadata.ArtworkUrl));
            else
                CurrentImage = null;
        }

        public void SaveBackToMetadata()
        {
            Metadata.TrackName = TrackName;
            Metadata.ExtraImages = ExtraImages.ToList();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
