using PowerArgs;

namespace xShivan.Randspeech
{
    public class ConversionCmdlineArgs
    {
        [ArgRange(1, 180)]
        public decimal? Duration { get; set; }

        public string? OutputPath { get; set; }

        public string? Mode { get; set; }
    }
}
