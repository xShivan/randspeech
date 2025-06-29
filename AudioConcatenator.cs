using NAudio.Wave;

namespace xShivan.Randspeech
{
    public class AudioConcatenator
    {
        public static void ConcatenateWavFiles(string inputFolder, string outputPath, double minLengthInSeconds)
        {
            var files = Directory.GetFiles(inputFolder, "*.wav");
            if (files.Length == 0)
            {
                throw new InvalidOperationException("No WAV files found in the input folder.");
            }

            Random random = new Random();
            var workingIndex = 0;
            var tempFiles = new List<string>();
            AudioFileReader? outputFile = null;

            try
            {
                // Start with the first random snippet
                var fileIndex = random.Next(0, files.Length);
                string currentSnippetPath = $"snippet{workingIndex}.wav";
                tempFiles.Add(currentSnippetPath);

                // Resample the first snippet
                using (var snippetFile = new AudioFileReader(files[fileIndex]))
                using (var resampler = new MediaFoundationResampler(snippetFile, new WaveFormat(16000, snippetFile.WaveFormat.Channels)))
                {
                    WaveFileWriter.CreateWaveFile(currentSnippetPath, resampler);
                }

                // Load the resampled snippet as our starting point
                outputFile = new AudioFileReader(currentSnippetPath);

                // Keep adding snippets until we reach the desired length
                while (outputFile.TotalTime.TotalSeconds < minLengthInSeconds)
                {
                    workingIndex++;
                    fileIndex = random.Next(0, files.Length);

                    string newSnippetPath = $"snippet{workingIndex}.wav";
                    string partialPath = $"partial{workingIndex}.wav";
                    tempFiles.Add(newSnippetPath);
                    tempFiles.Add(partialPath);

                    // Resample the new snippet
                    using (var snippetFile = new AudioFileReader(files[fileIndex]))
                    using (var resampler = new MediaFoundationResampler(snippetFile, new WaveFormat(16000, outputFile.WaveFormat.Channels)))
                    {
                        WaveFileWriter.CreateWaveFile(newSnippetPath, resampler);
                    }

                    // Load the resampled snippet and concatenate
                    using (var newSnippetFile = new AudioFileReader(newSnippetPath))
                    {
                        var mergedFile = outputFile.FollowedBy(newSnippetFile);
                        WaveFileWriter.CreateWaveFile(partialPath, mergedFile.ToWaveProvider16());
                    }

                    // Dispose the current output file and load the new partial
                    outputFile.Dispose();
                    outputFile = new AudioFileReader(partialPath);
                }

                // Create the final output file
                var finalOutput = outputFile.ToMono().ToWaveProvider16();
                WaveFileWriter.CreateWaveFile(outputPath, finalOutput);
            }
            finally
            {
                // Dispose the output file if it exists
                outputFile?.Dispose();

                // Clean up all temporary files
                foreach (var tempFile in tempFiles)
                {
                    try
                    {
                        if (File.Exists(tempFile))
                        {
                            File.Delete(tempFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't throw - we don't want cleanup failures to mask the main operation
                        System.Diagnostics.Debug.WriteLine($"Failed to delete temporary file {tempFile}: {ex.Message}");
                    }
                }
            }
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
