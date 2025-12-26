using FFMpegCore;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace xShivan.Randspeech
{
    public class AudioConcatenator
    {
        public static void ConcatenateWavFiles(
            string inputFolder,
            string outputPath,
            double minLengthInSeconds
        )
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
                using (
                    var resampler = new MediaFoundationResampler(
                        snippetFile,
                        new WaveFormat(16000, snippetFile.WaveFormat.Channels)
                    )
                )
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
                    using (
                        var resampler = new MediaFoundationResampler(
                            snippetFile,
                            new WaveFormat(16000, outputFile.WaveFormat.Channels)
                        )
                    )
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
                        System.Diagnostics.Debug.WriteLine(
                            $"Failed to delete temporary file {tempFile}: {ex.Message}"
                        );
                    }
                }
            }
        }

        public static void ProcessBatchFile(
            string inputFilePath,
            string outputDirectory,
            string? prependFile,
            string? appendFile,
            bool addAlienSpeech,
            int alienSpeechVolume,
            bool asOgg
        )
        {
            try
            {
                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get the filename for the output
                string fileName = Path.GetFileNameWithoutExtension(inputFilePath);
                string outputPath = Path.Combine(outputDirectory, $"{fileName}.wav");
                string oggPath = Path.Combine(outputDirectory, $"{fileName}.ogg");

                // Define target sample rate (16kHz is commonly used for speech)
                int targetSampleRate = 16000;

                // Create temporary files for resampled audio
                string? tempPrepend = prependFile != null ? Path.GetTempFileName() : null;
                string tempMain = Path.GetTempFileName();
                string? tempAppend = appendFile != null ? Path.GetTempFileName() : null;
                string tempAlienSpeech = Path.GetTempFileName();

                try
                {
                    // Resample prepend file if present
                    if (prependFile != null && tempPrepend != null)
                    {
                        using (var prependAudio = new AudioFileReader(prependFile))
                        using (
                            var prependResampler = new MediaFoundationResampler(
                                prependAudio,
                                new WaveFormat(targetSampleRate, prependAudio.WaveFormat.Channels)
                            )
                        )
                        {
                            WaveFileWriter.CreateWaveFile(tempPrepend, prependResampler);
                        }
                    }

                    // Resample main file
                    using (var mainAudio = new AudioFileReader(inputFilePath))
                    using (
                        var mainResampler = new MediaFoundationResampler(
                            mainAudio,
                            new WaveFormat(targetSampleRate, mainAudio.WaveFormat.Channels)
                        )
                    )
                    {
                        WaveFileWriter.CreateWaveFile(tempMain, mainResampler);
                    }

                    // Resample append file if present
                    if (appendFile != null && tempAppend != null)
                    {
                        using (var appendAudio = new AudioFileReader(appendFile))
                        using (
                            var appendResampler = new MediaFoundationResampler(
                                appendAudio,
                                new WaveFormat(targetSampleRate, appendAudio.WaveFormat.Channels)
                            )
                        )
                        {
                            WaveFileWriter.CreateWaveFile(tempAppend, appendResampler);
                        }
                    }

                    if (addAlienSpeech)
                    {
                        // Get the duration of the main file
                        using var mainAudioForDuration = new AudioFileReader(tempMain);
                        double mainDuration = mainAudioForDuration.TotalTime.TotalSeconds;

                        // Generate alien speech that's 2 seconds shorter than the main file
                        double alienSpeechDuration = Math.Max(0, mainDuration - 2.0);

                        // Generate alien speech
                        GenerateAlienSpeech(tempAlienSpeech, alienSpeechDuration, targetSampleRate);
                    }

                    // Prepare the list of audio segments to concatenate
                    var audioSegments = new List<AudioFileReader>();
                    if (tempPrepend != null && File.Exists(tempPrepend))
                        audioSegments.Add(new AudioFileReader(tempPrepend));
                    var resampledMain = new AudioFileReader(tempMain);
                    var resampledAppend = tempAppend != null && File.Exists(tempAppend) ? new AudioFileReader(tempAppend) : null;

                    if (addAlienSpeech)
                    {
                        // Load the alien speech
                        using var alienSpeech = new AudioFileReader(tempAlienSpeech);

                        var backgroundVolume = (float)alienSpeechVolume / 100;
                        // Mix the alien speech with the main content (alien speech as background)
                        var mixedContent = MixAudioProviders(
                            alienSpeech,
                            resampledMain,
                            backgroundVolume,
                            1.0f
                        );

                        // Final concatenation: [prepend?] + mixed content + [append?]
                        var concatenated = audioSegments
                            .Select(seg => seg.ToSampleProvider())
                            .Concat(new[] { mixedContent.ToSampleProvider() })
                            .Concat(resampledAppend != null ? new[] { resampledAppend.ToSampleProvider() } : Array.Empty<ISampleProvider>())
                            .Aggregate((prev, next) => prev.FollowedBy(next));

                        // Save the final result
                        WaveFileWriter.CreateWaveFile(outputPath, concatenated.ToWaveProvider16());

                        // Convert to OGG if requested
                        if (asOgg)
                        {
                            FFMpegArguments
                                .FromFileInput(outputPath)
                                .OutputToFile(
                                    oggPath,
                                    overwrite: true,
                                    options => options.WithAudioCodec("libvorbis")
                                )
                                .ProcessSynchronously();
                            // Optionally delete the intermediate WAV file
                            if (File.Exists(outputPath))
                                File.Delete(outputPath);
                        }
                    }
                    else
                    {
                        // Original simple concatenation: [prepend?] + main + [append?]
                        var concatenated = audioSegments
                            .Select(seg => seg.ToSampleProvider())
                            .Concat(new[] { resampledMain.ToSampleProvider() })
                            .Concat(resampledAppend != null ? new[] { resampledAppend.ToSampleProvider() } : Array.Empty<ISampleProvider>())
                            .Aggregate((prev, next) => prev.FollowedBy(next));

                        // Save the final result
                        WaveFileWriter.CreateWaveFile(outputPath, concatenated.ToWaveProvider16());

                        // Convert to OGG if requested
                        if (asOgg)
                        {
                            FFMpegArguments
                                .FromFileInput(outputPath)
                                .OutputToFile(
                                    oggPath,
                                    overwrite: true,
                                    options => options.WithAudioCodec("libvorbis")
                                )
                                .ProcessSynchronously();
                            // Optionally delete the intermediate WAV file
                            if (File.Exists(outputPath))
                                File.Delete(outputPath);
                        }
                    }

                    // Dispose all AudioFileReaders in audioSegments
                    foreach (var seg in audioSegments)
                        seg.Dispose();
                    resampledMain.Dispose();
                    resampledAppend?.Dispose();
                }
                finally
                {
                    // Clean up temporary files
                    if (tempPrepend != null && File.Exists(tempPrepend))
                        File.Delete(tempPrepend);
                    if (File.Exists(tempMain))
                        File.Delete(tempMain);
                    if (tempAppend != null && File.Exists(tempAppend))
                        File.Delete(tempAppend);
                    if (File.Exists(tempAlienSpeech))
                        File.Delete(tempAlienSpeech);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error processing file {inputFilePath}: {ex.Message}",
                    ex
                );
            }
        }

        private static void GenerateAlienSpeech(
            string outputPath,
            double durationSeconds,
            int sampleRate
        )
        {
            // Use the existing ConcatenateWavFiles logic but for a specific duration
            var snippetsFolder = Path.GetFullPath("Snippets");
            if (!Directory.Exists(snippetsFolder))
            {
                throw new InvalidOperationException(
                    "Snippets folder not found for alien speech generation."
                );
            }

            // Create a temporary file for the alien speech
            string tempAlienPath = Path.GetTempFileName();
            try
            {
                // Generate alien speech using the existing method
                ConcatenateWavFiles(snippetsFolder, tempAlienPath, durationSeconds);

                // Copy the generated file to the desired location
                File.Copy(tempAlienPath, outputPath, true);
            }
            finally
            {
                if (File.Exists(tempAlienPath))
                    File.Delete(tempAlienPath);
            }
        }

        private static IWaveProvider MixAudioProviders(
            IWaveProvider background,
            IWaveProvider foreground,
            float backgroundVolume,
            float foregroundVolume
        )
        {
            // Convert to sample providers
            var backgroundSampleProvider = background.ToSampleProvider();
            var foregroundSampleProvider = foreground.ToSampleProvider();

            // Apply volume adjustments
            var backgroundWithVolume = new VolumeSampleProvider(backgroundSampleProvider)
            {
                Volume = backgroundVolume,
            };
            var foregroundWithVolume = new VolumeSampleProvider(foregroundSampleProvider)
            {
                Volume = foregroundVolume,
            };

            // Create a mixing sample provider that adds the two audio streams together
            var mixedSamples = new MixingSampleProvider(
                new ISampleProvider[] { backgroundWithVolume, foregroundWithVolume }
            );

            return mixedSamples.ToWaveProvider16();
        }
    }
}
