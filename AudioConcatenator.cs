using NAudio.Wave;

namespace xShivan.Randspeech
{
    public class AudioConcatenator
    {
        public static void ConcatenateWavFiles(string inputFolder, string outputPath, double minLengthInSeconds)
        {
            var files = Directory.GetFiles(inputFolder, "*.wav");
            Random random = new Random();
            var fileIndex = random.Next(0, files.Length);
            var workingIndex = 0;
            var snippetFile = new AudioFileReader(files[fileIndex]);
            using (var resampler = new MediaFoundationResampler(snippetFile, new WaveFormat(16000, snippetFile.WaveFormat.Channels)))
                WaveFileWriter.CreateWaveFile($"snippet{workingIndex}.wav", resampler);
            var outputFile = new AudioFileReader($"snippet{workingIndex}.wav");

            while (outputFile.TotalTime.TotalSeconds < minLengthInSeconds)
            {
                workingIndex++;
                fileIndex = random.Next(0, files.Length);
                snippetFile = new AudioFileReader(files[fileIndex]);
                using (var resampler = new MediaFoundationResampler(snippetFile, new WaveFormat(16000, outputFile.WaveFormat.Channels)))
                    WaveFileWriter.CreateWaveFile($"snippet{workingIndex}.wav", resampler);

                // Load resampled snippet again
                snippetFile = new AudioFileReader($"snippet{workingIndex}.wav");
                var mergedFile = outputFile.FollowedBy(snippetFile);

                WaveFileWriter.CreateWaveFile($"partial{workingIndex}.wav", mergedFile.ToWaveProvider16());
                outputFile = new AudioFileReader($"partial{workingIndex}.wav");
            }

            WaveFileWriter.CreateWaveFile(outputPath, outputFile.ToMono().ToWaveProvider16());
        }
    }
}
