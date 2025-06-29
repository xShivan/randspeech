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
            toolStrip1 = new ToolStrip();
            btnOpenDir = new ToolStripButton();
            openFileDialog = new OpenFileDialog();
            ColHeaderLength = new ColumnHeader();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lvFiles
            // 
            lvFiles.Columns.AddRange(new ColumnHeader[] { ColHeaderFilename, ColHeaderLength });
            lvFiles.Location = new Point(12, 30);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(387, 550);
            lvFiles.TabIndex = 0;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            // 
            // ColHeaderFilename
            // 
            ColHeaderFilename.Text = "Filename";
            ColHeaderFilename.Width = 200;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnOpenDir });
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
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog";
            // 
            // ColHeaderLength
            // 
            ColHeaderLength.Text = "Length";
            ColHeaderLength.Width = 90;
            // 
            // BatchConversionParamsWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 592);
            Controls.Add(toolStrip1);
            Controls.Add(lvFiles);
            Name = "BatchConversionParamsWindow";
            Text = "BatchConversionParamsWindow";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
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
    }
}