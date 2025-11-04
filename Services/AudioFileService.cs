using System.IO;
using System.Linq;
using RingtoneInfoEditor.Models;
using TagLib;

namespace RingtoneInfoEditor.Services
{
    public interface IAudioFileService
    {
        AudioMetadata ReadMetadata(string filePath);
        void WriteMetadata(AudioMetadata metadata);
        bool IsSupportedFile(string filePath);
    }

    public class AudioFileService : IAudioFileService
    {
        private readonly string[] supportedExtensions = { ".mp3", ".ogg" };

        public bool IsSupportedFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return false;
            }
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return supportedExtensions.Contains(extension);
        }

        public AudioMetadata ReadMetadata(string filePath)
        {
            if (!IsSupportedFile(filePath))
            {
                throw new NotSupportedException($"File format not supported: {Path.GetExtension(filePath)}");
            }
            if (!System.IO.File.Exists(filePath))
            {
                throw new FileNotFoundException("Audio file not found", filePath);
            }
            var metadata = new AudioMetadata
            {
                FilePath = filePath
            };
            try
            {
                using var file = TagLib.File.Create(filePath);
                metadata.Title = file.Tag.Title ?? string.Empty;
                metadata.Artist = string.Join(", ", file.Tag.Performers ?? Array.Empty<string>());
                metadata.Album = file.Tag.Album ?? string.Empty;
                metadata.TrackName = file.Tag.Title ?? string.Empty;
                metadata.Year = file.Tag.Year > 0 ? file.Tag.Year : null;
                metadata.Track = file.Tag.Track > 0 ? file.Tag.Track : null;
                metadata.Genre = string.Join(", ", file.Tag.Genres ?? Array.Empty<string>());
                metadata.Comment = file.Tag.Comment ?? string.Empty;
                metadata.AlbumArtist = string.Join(", ", file.Tag.AlbumArtists ?? Array.Empty<string>());
                metadata.Composer = string.Join(", ", file.Tag.Composers ?? Array.Empty<string>());
                metadata.AndroidLoop = ReadAndroidLoopTag(file);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to read metadata from file: {filePath}", ex);
            }
            return metadata;
        }

        public void WriteMetadata(AudioMetadata metadata)
        {
            if (string.IsNullOrEmpty(metadata.FilePath))
            {
                throw new ArgumentException("File path is required", nameof(metadata));
            }
            if (!IsSupportedFile(metadata.FilePath))
            {
                throw new NotSupportedException($"File format not supported: {Path.GetExtension(metadata.FilePath)}");
            }
            if (!System.IO.File.Exists(metadata.FilePath))
            {
                throw new FileNotFoundException("Audio file not found", metadata.FilePath);
            }
            try
            {
                using var file = TagLib.File.Create(metadata.FilePath);
                file.Tag.Title = metadata.Title;
                file.Tag.Performers = SplitString(metadata.Artist);
                file.Tag.Album = metadata.Album;
                file.Tag.Year = metadata.Year ?? 0;
                file.Tag.Track = metadata.Track ?? 0;
                file.Tag.Genres = SplitString(metadata.Genre);
                file.Tag.Comment = metadata.Comment;
                file.Tag.AlbumArtists = SplitString(metadata.AlbumArtist);
                file.Tag.Composers = SplitString(metadata.Composer);
                WriteAndroidLoopTag(file, metadata.AndroidLoop);
                file.Save();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to write metadata to file: {metadata.FilePath}", ex);
            }
        }

        private bool ReadAndroidLoopTag(TagLib.File file)
        {
            try
            {
                if (file is TagLib.Mpeg.AudioFile mp3File)
                {
                    var id3v2Tag = mp3File.GetTag(TagLib.TagTypes.Id3v2) as TagLib.Id3v2.Tag;
                    if (id3v2Tag != null)
                    {
                        var frames = id3v2Tag.GetFrames<TagLib.Id3v2.UserTextInformationFrame>();
                        foreach (var frame in frames)
                        {
                            if (frame.Description == "ANDROID_LOOP")
                            {
                                return frame.Text.Length > 0 && frame.Text[0].ToLowerInvariant() == "true";
                            }
                        }
                    }
                }
                else if (file is TagLib.Ogg.File oggFile)
                {
                    var xiphComment = oggFile.GetTag(TagLib.TagTypes.Xiph) as TagLib.Ogg.XiphComment;
                    if (xiphComment != null)
                    {
                        var loopValue = xiphComment.GetFirstField("ANDROID_LOOP");
                        return !string.IsNullOrEmpty(loopValue) && loopValue.ToLowerInvariant() == "true";
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private void WriteAndroidLoopTag(TagLib.File file, bool androidLoop)
        {
            try
            {
                if (file is TagLib.Mpeg.AudioFile mp3File)
                {
                    var id3v2Tag = mp3File.GetTag(TagLib.TagTypes.Id3v2, true) as TagLib.Id3v2.Tag;
                    if (id3v2Tag != null)
                    {
                        var frames = id3v2Tag.GetFrames<TagLib.Id3v2.UserTextInformationFrame>().ToList();
                        var existingFrame = frames.FirstOrDefault(f => f.Description == "ANDROID_LOOP");
                        if (existingFrame != null)
                        {
                            id3v2Tag.RemoveFrame(existingFrame);
                        }
                        if (androidLoop)
                        {
                            var newFrame = TagLib.Id3v2.UserTextInformationFrame.Get(id3v2Tag, "ANDROID_LOOP", true);
                            newFrame.Text = new[] { "true" };
                        }
                    }
                }
                else if (file is TagLib.Ogg.File oggFile)
                {
                    var xiphComment = oggFile.GetTag(TagLib.TagTypes.Xiph, true) as TagLib.Ogg.XiphComment;
                    if (xiphComment != null)
                    {
                        xiphComment.SetField("ANDROID_LOOP", androidLoop ? "true" : null);
                    }
                }
            }
            catch
            {
            }
        }

        private string[] SplitString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Array.Empty<string>();
            }
            return value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToArray();
        }
    }
}
