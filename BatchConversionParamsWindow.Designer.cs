namespace xShivan.Randspeech
{
    partial class BatchConversionParamsWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BatchConversionParamsWindow));
            lvFiles = new ListView();
            ColHeaderFilename = new ColumnHeader();
            ColHeaderLength = new ColumnHeader();
            toolStrip1 = new ToolStrip();
            btnOpenDir = new ToolStripButton();
            btnConvert = new ToolStripButton();
            openFileDialog = new OpenFileDialog();
            groupBox1 = new GroupBox();
            cbxOgg = new CheckBox();
            label1 = new Label();
            cbxBeep = new ComboBox();
            chBoxVasudanSpeech = new CheckBox();
            groupBox2 = new GroupBox();
            tackBarVasudanSpeech = new TrackBar();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tackBarVasudanSpeech).BeginInit();
            SuspendLayout();
            // 
            // lvFiles
            // 
            lvFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvFiles.Columns.AddRange(new ColumnHeader[] { ColHeaderFilename, ColHeaderLength });
            lvFiles.Location = new Point(12, 30);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(634, 550);
            lvFiles.TabIndex = 0;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            // 
            // ColHeaderFilename
            // 
            ColHeaderFilename.Text = "Filename";
            ColHeaderFilename.Width = 400;
            // 
            // ColHeaderLength
            // 
            ColHeaderLength.Text = "Length";
            ColHeaderLength.Width = 120;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnOpenDir, btnConvert });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(928, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnOpenDir
            // 
            btnOpenDir.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnOpenDir.Image = (Image)resources.GetObject("btnOpenDir.Image");
            btnOpenDir.ImageTransparentColor = Color.Magenta;
            btnOpenDir.Name = "btnOpenDir";
            btnOpenDir.Size = new Size(29, 24);
            btnOpenDir.Text = "Open directory";
            btnOpenDir.Click += btnOpenDir_Click;
            // 
            // btnConvert
            // 
            btnConvert.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnConvert.Image = (Image)resources.GetObject("btnConvert.Image");
            btnConvert.ImageTransparentColor = Color.Magenta;
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(29, 24);
            btnConvert.Text = "Convert";
            btnConvert.Click += btnConvert_Click;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.Controls.Add(cbxOgg);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbxBeep);
            groupBox1.Location = new Point(652, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(264, 119);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Conversion options";
            // 
            // cbxOgg
            // 
            cbxOgg.AutoSize = true;
            cbxOgg.Location = new Point(6, 80);
            cbxOgg.Name = "cbxOgg";
            cbxOgg.Size = new Size(111, 24);
            cbxOgg.TabIndex = 3;
            cbxOgg.Text = "Save as ogg";
            cbxOgg.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 2;
            label1.Text = "Beep style";
            // 
            // cbxBeep
            // 
            cbxBeep.FormattingEnabled = true;
            cbxBeep.Items.AddRange(new object[] { "None", "Terran", "Vasudan" });
            cbxBeep.Location = new Point(6, 46);
            cbxBeep.Name = "cbxBeep";
            cbxBeep.Size = new Size(252, 28);
            cbxBeep.TabIndex = 1;
            // 
            // chBoxVasudanSpeech
            // 
            chBoxVasudanSpeech.AutoSize = true;
            chBoxVasudanSpeech.Location = new Point(6, 26);
            chBoxVasudanSpeech.Name = "chBoxVasudanSpeech";
            chBoxVasudanSpeech.Size = new Size(210, 24);
            chBoxVasudanSpeech.TabIndex = 0;
            chBoxVasudanSpeech.Text = "Add Vasudan speech (55%)";
            chBoxVasudanSpeech.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.Controls.Add(tackBarVasudanSpeech);
            groupBox2.Controls.Add(chBoxVasudanSpeech);
            groupBox2.Location = new Point(652, 155);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(264, 125);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Vasudan speech";
            // 
            // tackBarVasudanSpeech
            // 
            tackBarVasudanSpeech.LargeChange = 10;
            tackBarVasudanSpeech.Location = new Point(6, 56);
            tackBarVasudanSpeech.Maximum = 100;
            tackBarVasudanSpeech.Name = "tackBarVasudanSpeech";
            tackBarVasudanSpeech.Size = new Size(252, 56);
            tackBarVasudanSpeech.TabIndex = 1;
            tackBarVasudanSpeech.Value = 55;
            tackBarVasudanSpeech.Scroll += tackBarVasudanSpeech_Scroll;
            // 
            // BatchConversionParamsWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 592);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(toolStrip1);
            Controls.Add(lvFiles);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "BatchConversionParamsWindow";
            Text = "Batch speech processing";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tackBarVasudanSpeech).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvFiles;
        private ToolStrip toolStrip1;
        private ToolStripButton btnOpenDir;
        private OpenFileDialog openFileDialog;
        private ColumnHeader ColHeaderFilename;
        private ColumnHeader ColHeaderLength;
        private ToolStripButton btnConvert;
        private GroupBox groupBox1;
        private CheckBox chBoxVasudanSpeech;
        private Label label1;
        private ComboBox cbxBeep;
        private CheckBox cbxOgg;
        private GroupBox groupBox2;
        private TrackBar tackBarVasudanSpeech;
    }
}