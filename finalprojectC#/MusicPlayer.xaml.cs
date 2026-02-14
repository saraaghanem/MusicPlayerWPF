using finalprojectC_.models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.IO;
using finalprojectC_.Services;
using System.Threading;
using System.Windows.Media.Imaging;




namespace finalprojectC_
{
    /// <summary>
    /// Interaction logic for MusicPlayer.xaml
    /// </summary>
    public partial class MusicPlayer : Window
    {
        private MediaPlayer mediaPlayer = new MediaPlayer();
        private DispatcherTimer timer = new DispatcherTimer();
        private List<MusicTrack> library = new List<MusicTrack>();
        private bool isDragging = false;
        private const string FILE_NAME = "library.json";
        private ITunesService api = new ITunesService();
        private CancellationTokenSource cts;
        private const string METADATA_FILE = "metadata.json";
        private List<SongMetadata> metadataCache = new();



        public MusicPlayer()
        {
            //--init all Hardcoded xaml into Elements Tree
            InitializeComponent();
         
            SetDefaultImage();


            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += new EventHandler(Timer_Tick);

            this.Loaded += MusicPlayer_Loaded;
            // this.MouseDoubleClick += MusicPlayer_MouseDoubleClick;
            // this.MouseDoubleClick += new MouseButtonEventHandler(MusicPlayer_MouseDoubleClick);
        }

        private void MusicPlayer_Loaded(object sender, RoutedEventArgs e)
        {
            this.LoadLibrary();
            LoadMetadata();
        }
        private void SetDefaultImage()
        {
            imgArtwork.Source = new BitmapImage(
            new Uri("/Assets/selinagomez.png", UriKind.Relative));

        }
        private void LoadMetadata()
        {
            if (File.Exists(METADATA_FILE))
            {
                string json = File.ReadAllText(METADATA_FILE);
                metadataCache = JsonSerializer.Deserialize<List<SongMetadata>>(json) ?? new();
            }
        }

        private void SaveMetadata()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(METADATA_FILE,
                JsonSerializer.Serialize(metadataCache, options));
        }

        private void LstLibrary_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstLibrary.SelectedItem is not MusicTrack track)
                return;

            txtCurrentSong.Text = track.Title;
            txtStatus.Text = track.FilePath;
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (lstLibrary.SelectedItem is not MusicTrack track)
                return;

            var meta = metadataCache.FirstOrDefault(m => m.FilePath == track.FilePath);

            // אם אין metadata עדיין, ניצור "שלד" כדי שיהיה מה לערוך (בלי API בחלון)
            if (meta == null)
            {
                meta = new SongMetadata
                {
                    FilePath = track.FilePath,
                    TrackName = track.Title,
                    ArtistName = "",
                    AlbumName = "",
                    ArtworkUrl = ""
                };
                metadataCache.Add(meta);
                SaveMetadata();
            }

            EditSongWindow win = new EditSongWindow(meta);
            if (win.ShowDialog() == true)
            {
                SaveMetadata(); // שומר אחרי עריכה
                txtCurrentSong.Text = meta.TrackName; // מציג את השם החדש
            }
        }





        private void Timer_Tick(object? sender, EventArgs e)
        {
            // Update slider ONLY if music is loaded AND user is NOT holding the handle
            if (mediaPlayer.Source != null && mediaPlayer.NaturalDuration.HasTimeSpan && !isDragging)
            {
                sliderProgress.Maximum = mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                sliderProgress.Value = mediaPlayer.Position.TotalSeconds;
            }
        }

        // --- EMPTY PLACEHOLDERS TO MAKE IT BUILD ---
        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            //if (sender is Button btn)
            //{
            //    btn.Background = Brushes.LightGreen;
            //}
            

            mediaPlayer.Play();
            timer.Start();
            txtStatus.Text = "Playing";
        }
        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Pause();
            txtStatus.Text = "Paused";
        }
        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Stop();
            timer.Stop();
            sliderProgress.Value = 0;
            txtStatus.Text = "Stopped";
        }

        private void SliderVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            mediaPlayer.Volume = sliderVolume.Value;
        }

        private void Slider_DragStarted(object sender, MouseButtonEventArgs e)
        {
            isDragging = true; // Stop timer updates
        }

        private void Slider_DragCompleted(object sender, MouseButtonEventArgs e)
        {
            isDragging = false; // Resume timer updates
            mediaPlayer.Position = TimeSpan.FromSeconds(sliderProgress.Value);
        }


        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "MP3 Files|*.mp3"
            };

            if (ofd.ShowDialog() == true)
            {
                foreach (string file in ofd.FileNames)
                {
                    // 🔒 Prevent duplicates by FilePath
                    if (library.Any(t => t.FilePath == file))
                        continue;

                    MusicTrack track = new MusicTrack
                    {
                        Title = System.IO.Path.GetFileNameWithoutExtension(file),
                        FilePath = file
                    };

                    library.Add(track);
                }

                UpdateLibraryUI();
                SaveLibrary();
            }
        }



        private void UpdateLibraryUI()
        {
            //Take All library list as Source to the listbox
            //diaplay tostring for inner object whithin list
            lstLibrary.ItemsSource = null;
            lstLibrary.ItemsSource = library;
        }

        private void SaveLibrary()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(library, options);
            File.WriteAllText(FILE_NAME, json);
        }

        private void LoadLibrary()
        {
            if (File.Exists(FILE_NAME))
            {
                //read File
                string json = File.ReadAllText(FILE_NAME);
                //Create List Of MusicTrack from json
                library = JsonSerializer.Deserialize<List<MusicTrack>>(json) ?? new List<MusicTrack>();
                //Show All loaded MusicTrack in List Box
                UpdateLibraryUI();
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (lstLibrary.SelectedItem is MusicTrack track)
            {
                library.Remove(track);
                UpdateLibraryUI();
                SaveLibrary();
            }
        }
        private async void LstLibrary_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstLibrary.SelectedItem is not MusicTrack track)
                return;

            // 🎵 ניגון מיידי
            mediaPlayer.Open(new Uri(track.FilePath));
            mediaPlayer.Play();
            timer.Start();

            txtCurrentSong.Text = track.Title;
            txtStatus.Text = "Playing";

            SetDefaultImage();

            // 🔍 בדיקה קודם בקובץ metadata.json
            var cached = metadataCache
                .FirstOrDefault(m => m.FilePath == track.FilePath);

            if (cached != null)
            {
                txtStatus.Text = $"{cached.ArtistName} | {cached.AlbumName}";

                if (!string.IsNullOrWhiteSpace(cached.ArtworkUrl))
                    imgArtwork.Source = new BitmapImage(new Uri(cached.ArtworkUrl));
                else
                    SetDefaultImage();

                return; // ❗ לא פונים ל-API
            }

            // ❌ אין cache → פונים ל-API

            cts?.Cancel();
            cts = new CancellationTokenSource();

            try
            {
                var song = await api.SearchSongAsync(track.Title, cts.Token);

                if (cts.IsCancellationRequested)
                    return;

                if (song != null)
                {
                    txtStatus.Text = $"{song.artistName} | {song.collectionName}";

                    if (!string.IsNullOrWhiteSpace(song.artworkUrl100))
                        imgArtwork.Source = new BitmapImage(new Uri(song.artworkUrl100));
                    else
                        SetDefaultImage();

                    // 💾 שמירה ל-cache
                    var meta = new SongMetadata
                    {
                        FilePath = track.FilePath,
                        TrackName = song.trackName,
                        ArtistName = song.artistName,
                        AlbumName = song.collectionName,
                        ArtworkUrl = song.artworkUrl100
                    };

                    metadataCache.Add(meta);
                    SaveMetadata();
                }
                else
                {
                    txtStatus.Text = $"{track.Title} | No metadata";
                    SetDefaultImage();
                }
            }
            catch (OperationCanceledException)
            {
                // תקין - מעבר שיר
            }
            catch
            {
                txtStatus.Text = $"{System.IO.Path.GetFileNameWithoutExtension(track.FilePath)}";
                txtCurrentSong.Text = track.FilePath;
                SetDefaultImage();
            }
        }




        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            //1) Create Settings Window Instance
            Settings settingsWin = new Settings();

            //2) Subscribe/register to OnScanCompleted Event
            settingsWin.OnScanCompleted += SettingsWin_OnScanCompleted;

            settingsWin.ShowDialog();

        }

        private void SettingsWin_OnScanCompleted(List<MusicTrack> newTracksEventData)
        {
            foreach (var track in newTracksEventData)
            {
                // Prevent duplicates based on FilePath
                if (!library.Any(x => x.FilePath == track.FilePath))
                {
                    library.Add(track);
                }
            }

            UpdateLibraryUI();
            SaveLibrary();
        }
    }
}
