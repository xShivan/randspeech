using xShivan.Randspeech.Batch;

namespace xShivan.Randspeech
{
    public partial class BatchConversionParamsWindow : Form
    {
        private BatchParams? _batchParams;
        private string? _sourceDirectory;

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
                        _sourceDirectory = fbd.SelectedPath;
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

            lvFiles.Items.Clear();
            foreach (var batchFile in _batchParams.Files)
            {
                lvFiles
                    .Items.Add(batchFile.Filename)
                    .SubItems.AddRange([string.Format("{0:N2}", batchFile.Length) + "s"]);
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (_batchParams == null || _sourceDirectory == null)
            {
                return;
            }

            // Define the prepend and append files
            string prependFile = Path.Combine("Beeps", "v_msgstart.wav");
            string appendFile = Path.Combine("Beeps", "v_msgend.wav");

            // Check if the prepend and append files exist
            if (!File.Exists(prependFile))
            {
                MessageBox.Show(
                    $"Prepend file not found: {prependFile}",
                    "File Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (!File.Exists(appendFile))
            {
                MessageBox.Show(
                    $"Append file not found: {appendFile}",
                    "File Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Create output directory path
            string outputDirectory = Path.Combine(_sourceDirectory, "output");

            try
            {
                // Disable the convert button during processing
                btnConvert.Enabled = false;
                btnConvert.Text = "Converting...";

                int processedCount = 0;
                int totalCount = _batchParams.Files.Count;

                foreach (var batchFile in _batchParams.Files)
                {
                    try
                    {
                        AudioConcatenator.ProcessBatchFile(
                            batchFile.Path,
                            outputDirectory,
                            prependFile,
                            appendFile,
                            checkBox1.Checked,
                            cbxOgg.Checked
                        );
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Error processing {batchFile.Filename}: {ex.Message}",
                            "Processing Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }

                MessageBox.Show(
                    $"Successfully processed {processedCount} out of {totalCount} files.\nOutput saved to: {outputDirectory}",
                    "Conversion Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error during conversion: {ex.Message}",
                    "Conversion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Re-enable the convert button
                btnConvert.Enabled = true;
                btnConvert.Text = "Convert";
            }
        }
    }
}
