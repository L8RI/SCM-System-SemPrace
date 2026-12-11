using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace SportovniKlub.ViewModels
{
    public class BinarniObsahViewModel : INotifyPropertyChanged
    {
        private readonly IBinarniObsahService _binarniService;
        private readonly IHistorieZmenService _historieZmenService;
        private readonly ISessionService _sessionService;

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<BinarniObsah> Soubory { get; set; }
        public BinarniObsah VybranySoubor { get; set; }

        public BitmapImage ImagePreview { get; set; }

        public AsyncRelayCommand UploadCommand { get; }
        public AsyncRelayCommand UpdateCommand { get; }
        public AsyncRelayCommand LoadCommand { get; }
        public AsyncRelayCommand DeleteCommand { get; }
        public AsyncRelayCommand ExportExcelCommand { get; }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public BinarniObsahViewModel(IBinarniObsahService service, IHistorieZmenService historieZmenService, ISessionService sessionService)
        {
            _binarniService = service;

            Soubory = new ObservableCollection<BinarniObsah>();
            _historieZmenService = historieZmenService;
            _sessionService = sessionService; 

            UploadCommand = new AsyncRelayCommand(Upload);
            UpdateCommand = new AsyncRelayCommand(Update);
            LoadCommand = new AsyncRelayCommand(Load);
            DeleteCommand = new AsyncRelayCommand(Delete);
            ExportExcelCommand = new AsyncRelayCommand(ExportExcel);
        }

        private async Task ExportExcel()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.xlsx)|*.xlsx",
                FileName = "historie_zmen.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                await _historieZmenService.ExportToExcelAsync(dialog.FileName);
                await _binarniService.UploadFileAsync(dialog.FileName, _sessionService.CurrentUser.PrihlasovaciJmeno);
                await LoadList();
            }
        }

        private async Task Upload()
        {
            var dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                await _binarniService.UploadFileAsync(dialog.FileName, _sessionService.CurrentUser.PrihlasovaciJmeno);
                await LoadList();
            }
        }

        private async Task Update()
        {
            if (VybranySoubor == null) return;
            var dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                await _binarniService.UpdateFileAsync(VybranySoubor.Id, dialog.FileName, _sessionService.CurrentUser.PrihlasovaciJmeno);
                await LoadList();
            }
        }

        private async Task Load()
        {
            if (VybranySoubor == null) { return; }

            var soubor = await _binarniService.GetFileAsync(VybranySoubor.Id);

            if (soubor.MimeTyp.StartsWith("image"))
            {
                ImagePreview = ConvertToImage(soubor.Obsah);
                OnPropertyChanged(nameof(ImagePreview));
            }
            else if (soubor.MimeTyp == "text/csv")
            {
                var tempPath = Path.Combine(
                    Path.GetTempPath(),
                    soubor.NazevSouboru);

                await File.WriteAllBytesAsync(tempPath, soubor.Obsah);

                Process.Start(new ProcessStartInfo
                {
                    FileName = "excel.exe",
                    Arguments = $"\"{tempPath}\"",
                    UseShellExecute = true
                });
            }
            else
            {
                await File.WriteAllBytesAsync(soubor.NazevSouboru, soubor.Obsah);
                Process.Start(new ProcessStartInfo
                {
                    FileName = soubor.NazevSouboru,
                    UseShellExecute = true
                });
            }
        }

        public async Task LoadList()
        {
            Soubory.Clear();

            var files = await _binarniService.GetAllAsync();

            foreach (var f in files)
                Soubory.Add(f);
        }

        public async Task Delete()
        {
            if (VybranySoubor == null) { return; }
            Debug.WriteLine("[BinarniObsahViewMode] Delete Executed");
            await _binarniService.DeleteFileAsync(VybranySoubor.Id, _sessionService.CurrentUser.PrihlasovaciJmeno);
            Soubory.Remove(VybranySoubor);
        }

        private BitmapImage ConvertToImage(byte[] data)
        {
            using var ms = new MemoryStream(data);
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = ms;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            return image;
        }
    }

}
