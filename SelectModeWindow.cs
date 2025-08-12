namespace xShivan.Randspeech;

public partial class SelectModeWindow : Form
{
    public SelectModeWindow()
    {
        InitializeComponent();
    }

    private void btnBatch_Click(object sender, EventArgs e) =>
        ShowForm(new BatchConversionParamsWindow());

    private void btnSpeech_Click(object sender, EventArgs e) =>
        ShowForm(new ConversionParamsWindow());

    private void ShowForm(Form form)
    {
        Hide();
        form.FormClosed += (sender, e) => Close();
        form.Show();
    }
}
