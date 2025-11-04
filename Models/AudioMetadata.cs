using System.ComponentModel;
using System.IO;

namespace RingtoneInfoEditor.Models
{
    public class AudioMetadata : INotifyPropertyChanged
    {
        private string filePath = string.Empty;
        private string title = string.Empty;
        private string artist = string.Empty;
        private string album = string.Empty;
        private string trackName = string.Empty;
        private uint? year;
        private uint? track;
        private string genre = string.Empty;
        private string comment = string.Empty;
        private string albumArtist = string.Empty;
        private string composer = string.Empty;
        private bool androidLoop = false;

        public string FilePath
        {
            get => filePath;
            set
            {
                if (filePath != value)
                {
                    filePath = value;
                    OnPropertyChanged(nameof(FilePath));
                    OnPropertyChanged(nameof(FileName));
                }
            }
        }

        public string FileName => string.IsNullOrEmpty(FilePath) ? string.Empty : Path.GetFileName(FilePath);

        public string Title
        {
            get => title;
            set
            {
                if (title != value)
                {
                    title = value;
                    OnPropertyChanged(nameof(Title));
                }
            }
        }

        public string Artist
        {
            get => artist;
            set
            {
                if (artist != value)
                {
                    artist = value;
                    OnPropertyChanged(nameof(Artist));
                }
            }
        }

        public string Album
        {
            get => album;
            set
            {
                if (album != value)
                {
                    album = value;
                    OnPropertyChanged(nameof(Album));
                }
            }
        }

        public string TrackName
        {
            get => trackName;
            set
            {
                if (trackName != value)
                {
                    trackName = value;
                    OnPropertyChanged(nameof(TrackName));
                }
            }
        }

        public uint? Year
        {
            get => year;
            set
            {
                if (year != value)
                {
                    year = value;
                    OnPropertyChanged(nameof(Year));
                }
            }
        }

        public uint? Track
        {
            get => track;
            set
            {
                if (track != value)
                {
                    track = value;
                    OnPropertyChanged(nameof(Track));
                }
            }
        }

        public string Genre
        {
            get => genre;
            set
            {
                if (genre != value)
                {
                    genre = value;
                    OnPropertyChanged(nameof(Genre));
                }
            }
        }

        public string Comment
        {
            get => comment;
            set
            {
                if (comment != value)
                {
                    comment = value;
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }

        public string AlbumArtist
        {
            get => albumArtist;
            set
            {
                if (albumArtist != value)
                {
                    albumArtist = value;
                    OnPropertyChanged(nameof(AlbumArtist));
                }
            }
        }

        public string Composer
        {
            get => composer;
            set
            {
                if (composer != value)
                {
                    composer = value;
                    OnPropertyChanged(nameof(Composer));
                }
            }
        }

        public bool AndroidLoop
        {
            get => androidLoop;
            set
            {
                if (androidLoop != value)
                {
                    androidLoop = value;
                    OnPropertyChanged(nameof(AndroidLoop));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
