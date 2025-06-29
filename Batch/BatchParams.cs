using NAudio.Wave;

namespace xShivan.Randspeech.Batch
{
    public class BatchParams
    {
        public List<BatchFile> Files { get; private set; } = new List<BatchFile>();

        public static BatchParams Init(string path)
        {
            var files = Directory.GetFiles(path);

            if (files == null || files.Length == 0)
            {
                throw new ArgumentException(
                    "No files found in the specified directory.",
                    nameof(path)
                );
            }

            var audioFiles = files
                .Where(file =>
                    file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)
                    || file.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase)
                )
                .ToList();

            if (!audioFiles.Any())
            {
                throw new ArgumentException(
                    "No files found in the specified directory.",
                    nameof(path)
                );
            }

            return new BatchParams
            {
                Files = audioFiles
                    .Select(file =>
                    {
                        double length = 0;
                        try
                        {
                            using var audioFile = new AudioFileReader(file);
                            length = audioFile.TotalTime.TotalSeconds;
                        }
                        catch (Exception ex)
                        {
                            // Log or handle the error as needed
                            // For now, we'll keep length as 0 if we can't read the file
                            System.Diagnostics.Debug.WriteLine($"Could not read audio file {file}: {ex.Message}");
                        }

                        return new BatchFile
                        {
                            Path = file,
                            Filename = Path.GetFileName(file),
                            Length = length
                        };
                    })
                    .ToList(),
            };
        }
    }
}
