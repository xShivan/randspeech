using PowerArgs;

namespace xShivan.Randspeech
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            ConversionCmdlineArgs parsed;

            parsed = Args.Parse<ConversionCmdlineArgs>(args);
            if (parsed.Duration.HasValue && parsed.OutputPath != null)
            {
                AudioConcatenator.ConcatenateWavFiles(
                    "Snippets",
                    parsed.OutputPath,
                    Decimal.ToDouble(parsed.Duration.Value)
                );
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            if (parsed.Mode?.ToLower() == "batch")
            {
                Application.Run(new BatchConversionParamsWindow());
            }
            else if (parsed.Mode?.ToLower() == "speech")
            {
                Application.Run(new ConversionParamsWindow());
            }
            else if (parsed.Mode == null)
            {
                Application.Run(new SelectModeWindow());
            }
        }
    }
}
