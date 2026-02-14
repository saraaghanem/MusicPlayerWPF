using finalprojectC_.models;
using finalprojectC_.ViewModels;
using Microsoft.Win32;
using System.Windows;
using System.IO;
using System.Linq;

namespace finalprojectC_
{
    public partial class EditSongWindow : Window
    {
        private readonly EditSongViewModel vm;

        public EditSongWindow(SongMetadata metadata)
        {
            InitializeComponent();
            vm = new EditSongViewModel(metadata);
            DataContext = vm;
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.webp",
                Multiselect = false
            };

            if (dlg.ShowDialog() == true)
            {
                vm.ExtraImages.Add(dlg.FileName);
                vm.RefreshCurrentImage();
            }
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            if (vm.ExtraImages.Count > 0)
            {
                vm.ExtraImages.RemoveAt(vm.ExtraImages.Count - 1);
                vm.RefreshCurrentImage();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            vm.SaveBackToMetadata();
            DialogResult = true;
            Close();
        }
    }
}
