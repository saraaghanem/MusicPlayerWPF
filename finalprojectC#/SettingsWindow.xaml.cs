using finalprojectC_.models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using MessageBox = System.Windows.MessageBox;

namespace finalprojectC_
{
    public partial class Settings : Window
    {
        private AppSettings currentSettings;

        // Event to send tracks back to MusicPlayer
        public event Action<List<MusicTrack>>? OnScanCompleted;

        public Settings()
        {
            InitializeComponent();
            currentSettings = AppSettings.Load();
            RefreshFolderList();
        }

        private void RefreshFolderList()
        {
            lstFolders.ItemsSource = null;
            lstFolders.ItemsSource = currentSettings.MusicFolders;
        }

        private void BtnAddFolder_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = false,
                CheckPathExists = true,
                FileName = "Select Folder"
            };

            if (dialog.ShowDialog() == true)
            {
                string folder = Path.GetDirectoryName(dialog.FileName)!;

                if (!currentSettings.MusicFolders.Contains(folder))
                {
                    currentSettings.MusicFolders.Add(folder);
                    AppSettings.Save(currentSettings);
                    RefreshFolderList();
                }
            }
        }


        private void BtnRemoveFolder_Click(object sender, RoutedEventArgs e)
        {
            if (lstFolders.SelectedItem is string folder)
            {
                currentSettings.MusicFolders.Remove(folder);
                AppSettings.Save(currentSettings);
                RefreshFolderList();
            }
        }

        private void BtnScan_Click(object sender, RoutedEventArgs e)
        {
            List<MusicTrack> foundTracks = new List<MusicTrack>();

            foreach (string folderPath in currentSettings.MusicFolders)
            {
                if (!Directory.Exists(folderPath))
                    continue;

                string[] files = Directory.GetFiles(folderPath, "*.mp3", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    foundTracks.Add(new MusicTrack
                    {
                        Title = Path.GetFileNameWithoutExtension(file),
                        FilePath = file
                    });
                }
            }

            // ✅ invoke ONCE
            OnScanCompleted?.Invoke(foundTracks);

            MessageBox.Show($"Scan Complete! Found {foundTracks.Count} songs.");
            Close();
        }
    }
}
