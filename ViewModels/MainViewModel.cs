using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using RingtoneInfoEditor.Models;
using RingtoneInfoEditor.Services;

namespace RingtoneInfoEditor.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IAudioFileService audioFileService;
        private AudioMetadata? currentMetadata;
        private bool hasUnsavedChanges;
        private string statusMessage = string.Empty;

        public MainViewModel() : this(new AudioFileService())
        {
        }

        public MainViewModel(IAudioFileService audioFileService)
        {
            this.audioFileService = audioFileService;
            OpenFileCommand = new RelayCommand(ExecuteOpenFile);
            SaveFileCommand = new RelayCommand(ExecuteSaveFile, CanExecuteSaveFile);
            SaveAsFileCommand = new RelayCommand(ExecuteSaveAsFile, CanExecuteSaveFile);
            StatusMessage = "请打开或拖拽音频文件";
        }

        public AudioMetadata? CurrentMetadata
        {
            get => currentMetadata;
            set
            {
                if (currentMetadata != value)
                {
                    if (currentMetadata != null)
                    {
                        currentMetadata.PropertyChanged -= OnMetadataPropertyChanged;
                    }
                    currentMetadata = value;
                    if (currentMetadata != null)
                    {
                        currentMetadata.PropertyChanged += OnMetadataPropertyChanged;
                    }
                    OnPropertyChanged(nameof(CurrentMetadata));
                    OnPropertyChanged(nameof(HasFile));
                    HasUnsavedChanges = false;
                }
            }
        }

        public bool HasFile => CurrentMetadata != null;

        public bool HasUnsavedChanges
        {
            get => hasUnsavedChanges;
            set
            {
                if (hasUnsavedChanges != value)
                {
                    hasUnsavedChanges = value;
                    OnPropertyChanged(nameof(HasUnsavedChanges));
                }
            }
        }

        public string StatusMessage
        {
            get => statusMessage;
            set
            {
                if (statusMessage != value)
                {
                    statusMessage = value;
                    OnPropertyChanged(nameof(StatusMessage));
                }
            }
        }

        public ICommand OpenFileCommand { get; }
        public ICommand SaveFileCommand { get; }
        public ICommand SaveAsFileCommand { get; }

        private void ExecuteOpenFile(object? parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "音频文件 (*.mp3;*.ogg)|*.mp3;*.ogg|MP3 文件 (*.mp3)|*.mp3|OGG 文件 (*.ogg)|*.ogg|所有文件 (*.*)|*.*",
                Title = "选择音频文件"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var metadata = audioFileService.ReadMetadata(openFileDialog.FileName);
                    CurrentMetadata = metadata;
                    StatusMessage = $"已加载：{metadata.FileName}";
                }
                catch (Exception ex)
                {
                    ShowError($"加载文件失败：{ex.Message}");
                }
            }
        }

        private bool CanExecuteSaveFile(object? parameter)
        {
            return CurrentMetadata != null;
        }

        private void ExecuteSaveFile(object? parameter)
        {
            if (CurrentMetadata == null)
            {
                return;
            }
            try
            {
                audioFileService.WriteMetadata(CurrentMetadata);
                HasUnsavedChanges = false;
                StatusMessage = $"已保存：{CurrentMetadata.FileName}";
            }
            catch (Exception ex)
            {
                ShowError($"保存文件失败：{ex.Message}");
            }
        }

        private void ExecuteSaveAsFile(object? parameter)
        {
            if (CurrentMetadata == null)
            {
                return;
            }
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "音频文件 (*.mp3;*.ogg)|*.mp3;*.ogg|MP3 文件 (*.mp3)|*.mp3|OGG 文件 (*.ogg)|*.ogg|所有文件 (*.*)|*.*",
                Title = "音频文件另存为",
                FileName = CurrentMetadata.FileName
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    System.IO.File.Copy(CurrentMetadata.FilePath, saveFileDialog.FileName, true);
                    CurrentMetadata.FilePath = saveFileDialog.FileName;
                    audioFileService.WriteMetadata(CurrentMetadata);
                    HasUnsavedChanges = false;
                    StatusMessage = $"已另存为：{CurrentMetadata.FileName}";
                }
                catch (Exception ex)
                {
                    ShowError($"另存为失败：{ex.Message}");
                }
            }
        }

        public void LoadFileFromPath(string filePath)
        {
            if (!audioFileService.IsSupportedFile(filePath))
            {
                ShowError($"不支持的文件格式：{Path.GetExtension(filePath)}");
                return;
            }
            try
            {
                var metadata = audioFileService.ReadMetadata(filePath);
                CurrentMetadata = metadata;
                StatusMessage = $"已加载：{metadata.FileName}";
            }
            catch (Exception ex)
            {
                ShowError($"加载文件失败：{ex.Message}");
            }
        }

        private void OnMetadataPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(AudioMetadata.FileName))
            {
                HasUnsavedChanges = true;
                StatusMessage = "已修改（未保存）";
            }
        }

        private void ShowError(string message)
        {
            StatusMessage = $"错误：{message}";
            MessageBox.Show(message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
