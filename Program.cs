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

            Form window =
                parsed.BatchMode == true
                    ? new BatchConversionParamsWindow()
                    : new ConversionParamsWindow();
            Application.Run(window);
        }
    }
}
