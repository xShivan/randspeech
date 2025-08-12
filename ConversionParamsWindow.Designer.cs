namespace xShivan.Randspeech
{
    partial class ConversionParamsWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConversionParamsWindow));
            btnSelectSrc = new Button();
            groupBox1 = new GroupBox();
            lblPath = new Label();
            groupBox2 = new GroupBox();
            ctrlLength = new NumericUpDown();
            label1 = new Label();
            btnGenerate = new Button();
            saveFileDialog = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ctrlLength).BeginInit();
            SuspendLayout();
            // 
            // btnSelectSrc
            // 
            btnSelectSrc.Enabled = false;
            btnSelectSrc.Location = new Point(6, 57);
            btnSelectSrc.Name = "btnSelectSrc";
            btnSelectSrc.Size = new Size(94, 29);
            btnSelectSrc.TabIndex = 0;
            btnSelectSrc.Text = "Change path";
            btnSelectSrc.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblPath);
            groupBox1.Controls.Add(btnSelectSrc);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(690, 92);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Source files";
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(6, 23);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(37, 20);
            lblPath.TabIndex = 1;
            lblPath.Text = "Path";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ctrlLength);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(18, 110);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(684, 92);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Params";
            // 
            // ctrlLength
            // 
            ctrlLength.Location = new Point(6, 59);
            ctrlLength.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            ctrlLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ctrlLength.Name = "ctrlLength";
            ctrlLength.Size = new Size(88, 27);
            ctrlLength.TabIndex = 2;
            ctrlLength.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(209, 20);
            label1.TabIndex = 1;
            label1.Text = "Approximate length (seconds)";
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(18, 208);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(684, 65);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // saveFileDialog
            // 
            saveFileDialog.DefaultExt = "wav";
            saveFileDialog.FileName = "output.wav";
            saveFileDialog.Filter = "wave files (*.wav)|*.wav|All files (*.*)|*.*";
            // 
            // ConversionParamsWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 285);
            Controls.Add(btnGenerate);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "ConversionParamsWindow";
            Text = "Vasudan speech generator";
            Load += ConversionParamsWindow_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ctrlLength).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnSelectSrc;
        private GroupBox groupBox1;
        private Label lblPath;
        private GroupBox groupBox2;
        private NumericUpDown ctrlLength;
        private Label label1;
        private Button btnGenerate;
        private SaveFileDialog saveFileDialog;
    }
}
