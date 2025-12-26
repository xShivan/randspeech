using xShivan.Randspeech.Batch;

namespace xShivan.Randspeech
{
    public partial class BatchConversionParamsWindow : Form
    {
        private BatchParams? _batchParams;
        private string? _sourceDirectory;
        int VasudanSpeechVolume = AppConst.VasudanSpeechDefaultVolume;   

        public BatchConversionParamsWindow()
        {
            InitializeComponent();
        }

        private void btnOpenDir_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            fbd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            if (!string.IsNullOrWhiteSpace(_sourceDirectory))
            {
                fbd.InitialDirectory = _sourceDirectory;
            }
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

            string? prependFile = null;
            string? appendFile = null;

            if (cbxBeep.SelectedItem == "Vasudan")
            {
                prependFile = Path.Combine("Beeps", "v_msgstart.wav");
                appendFile = Path.Combine("Beeps", "v_msgend.wav");
            }

            if (cbxBeep.SelectedItem == "Terran")
            {
                prependFile = Path.Combine("Beeps", "tcap_msgstart.wav");
                appendFile = Path.Combine("Beeps", "tcap_msgend.wav");
            }

            string outputDirectory = Path.Combine(_sourceDirectory, "output");

            try
            {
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
                            chBoxVasudanSpeech.Checked,
                            VasudanSpeechVolume,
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
                btnConvert.Enabled = true;
                btnConvert.Text = "Convert";
            }
        }

        private void tackBarVasudanSpeech_Scroll(object sender, EventArgs e)
        {
            VasudanSpeechVolume = tackBarVasudanSpeech.Value;
            chBoxVasudanSpeech.Text = $"Vasudan Speech Volume ({VasudanSpeechVolume}%)";
        }
    }
}
