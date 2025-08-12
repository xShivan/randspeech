namespace xShivan.Randspeech
{
    public partial class ConversionParamsWindow : Form
    {
        private string SnippetsPath = Path.GetFullPath("Snippets");

        public ConversionParamsWindow()
        {
            InitializeComponent();
            saveFileDialog.InitialDirectory = @"C:\";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var result = saveFileDialog.ShowDialog();

            if (result != DialogResult.OK)
                return;

            AudioConcatenator.ConcatenateWavFiles(
                SnippetsPath,
                saveFileDialog.FileName,
                Decimal.ToDouble(ctrlLength.Value)
            );
            saveFileDialog.InitialDirectory = Path.GetDirectoryName(saveFileDialog.FileName);
        }

        private void ConversionParamsWindow_Load(object sender, EventArgs e)
        {
            lblPath.Text = SnippetsPath;
        }
    }
}
