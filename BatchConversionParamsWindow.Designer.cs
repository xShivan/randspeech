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
            checkBox1 = new CheckBox();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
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
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox1.Controls.Add(cbxOgg);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbxBeep);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Location = new Point(652, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(264, 550);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Conversion options";
            // 
            // cbxOgg
            // 
            cbxOgg.AutoSize = true;
            cbxOgg.Location = new Point(6, 110);
            cbxOgg.Name = "cbxOgg";
            cbxOgg.Size = new Size(111, 24);
            cbxOgg.TabIndex = 3;
            cbxOgg.Text = "Save as ogg";
            cbxOgg.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 53);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 2;
            label1.Text = "Beep style";
            // 
            // cbxBeep
            // 
            cbxBeep.FormattingEnabled = true;
            cbxBeep.Items.AddRange(new object[] { "None", "Terran", "Vasudan" });
            cbxBeep.Location = new Point(6, 76);
            cbxBeep.Name = "cbxBeep";
            cbxBeep.Size = new Size(252, 28);
            cbxBeep.TabIndex = 1;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(6, 26);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(168, 24);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Add Vasudan speech";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // BatchConversionParamsWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 592);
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
        private CheckBox checkBox1;
        private Label label1;
        private ComboBox cbxBeep;
        private CheckBox cbxOgg;
    }
}