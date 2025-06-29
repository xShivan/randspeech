using xShivan.Randspeech.Batch;

namespace xShivan.Randspeech
{
    public partial class BatchConversionParamsWindow : Form
    {
        private BatchParams? _batchParams;

        public BatchConversionParamsWindow()
        {
            InitializeComponent();
        }

        private void btnOpenDir_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var result = fbd.ShowDialog();

                if (result == DialogResult.OK && !String.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    try
                    {
                        _batchParams = BatchParams.Init(fbd.SelectedPath);
                        ShowBatch();
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show(
                            $"Error: {ex.Message}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void ShowBatch()
        {
            if (_batchParams == null)
                return;

            foreach (var batchFile in _batchParams.Files)
            {
                lvFiles
                    .Items.Add(batchFile.Filename)
                    .SubItems.AddRange([string.Format("{0:N2}", batchFile.Length) + "s"]);
            }
        }
    }
}
