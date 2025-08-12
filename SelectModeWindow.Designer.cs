namespace xShivan.Randspeech;

partial class SelectModeWindow
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnBatch = new Button();
        btnSpeech = new Button();
        SuspendLayout();
        // 
        // btnBatch
        // 
        btnBatch.Location = new Point(12, 12);
        btnBatch.Name = "btnBatch";
        btnBatch.Size = new Size(276, 44);
        btnBatch.TabIndex = 0;
        btnBatch.Text = "Batch mode";
        btnBatch.UseVisualStyleBackColor = true;
        btnBatch.Click += btnBatch_Click;
        // 
        // btnSpeech
        // 
        btnSpeech.Location = new Point(12, 62);
        btnSpeech.Name = "btnSpeech";
        btnSpeech.Size = new Size(276, 44);
        btnSpeech.TabIndex = 1;
        btnSpeech.Text = "Speech mode";
        btnSpeech.UseVisualStyleBackColor = true;
        btnSpeech.Click += btnSpeech_Click;
        // 
        // SelectModeWindow
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(300, 112);
        Controls.Add(btnSpeech);
        Controls.Add(btnBatch);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SelectModeWindow";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Randspeech";
        ResumeLayout(false);
    }

    #endregion

    private Button btnBatch;
    private Button btnSpeech;
}