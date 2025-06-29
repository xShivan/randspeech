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

        public static void ProcessBatchFile(string inputFilePath, string outputDirectory, string prependFile, string appendFile)
        {
            try
            {
                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get the filename for the output
                string fileName = Path.GetFileNameWithoutExtension(inputFilePath);
                string outputPath = Path.Combine(outputDirectory, $"{fileName}.wav");

                // Define target sample rate (16kHz is commonly used for speech)
                int targetSampleRate = 16000;

                // Create temporary files for resampled audio
                string tempPrepend = Path.GetTempFileName();
                string tempMain = Path.GetTempFileName();
                string tempAppend = Path.GetTempFileName();

                try
                {
                    // Resample prepend file
                    using (var prependAudio = new AudioFileReader(prependFile))
                    using (var prependResampler = new MediaFoundationResampler(prependAudio, new WaveFormat(targetSampleRate, prependAudio.WaveFormat.Channels)))
                    {
                        WaveFileWriter.CreateWaveFile(tempPrepend, prependResampler);
                    }

                    // Resample main file
                    using (var mainAudio = new AudioFileReader(inputFilePath))
                    using (var mainResampler = new MediaFoundationResampler(mainAudio, new WaveFormat(targetSampleRate, mainAudio.WaveFormat.Channels)))
                    {
                        WaveFileWriter.CreateWaveFile(tempMain, mainResampler);
                    }

                    // Resample append file
                    using (var appendAudio = new AudioFileReader(appendFile))
                    using (var appendResampler = new MediaFoundationResampler(appendAudio, new WaveFormat(targetSampleRate, appendAudio.WaveFormat.Channels)))
                    {
                        WaveFileWriter.CreateWaveFile(tempAppend, appendResampler);
                    }

                    // Now concatenate the resampled files
                    using var resampledPrepend = new AudioFileReader(tempPrepend);
                    using var resampledMain = new AudioFileReader(tempMain);
                    using var resampledAppend = new AudioFileReader(tempAppend);

                    // Concatenate: prepend + main + append
                    var concatenated = resampledPrepend.FollowedBy(resampledMain).FollowedBy(resampledAppend);

                    // Save the final result
                    WaveFileWriter.CreateWaveFile(outputPath, concatenated.ToWaveProvider16());
                }
                finally
                {
                    // Clean up temporary files
                    if (File.Exists(tempPrepend)) File.Delete(tempPrepend);
                    if (File.Exists(tempMain)) File.Delete(tempMain);
                    if (File.Exists(tempAppend)) File.Delete(tempAppend);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error processing file {inputFilePath}: {ex.Message}", ex);
            }
        }
    }
}
