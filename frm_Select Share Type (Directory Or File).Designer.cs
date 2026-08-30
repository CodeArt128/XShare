namespace XShare
{
    partial class frm_Select_Share_Type__Directory_Or_File_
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Select_Share_Type__Directory_Or_File_));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_ShareFolder = new System.Windows.Forms.Button();
            this.btn_ShareFile = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btn_ShareFolder);
            this.groupBox1.Controls.Add(this.btn_ShareFile);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox1.Location = new System.Drawing.Point(8, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(199, 280);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Select";
            // 
            // btn_ShareFolder
            // 
            this.btn_ShareFolder.Location = new System.Drawing.Point(26, 229);
            this.btn_ShareFolder.Name = "btn_ShareFolder";
            this.btn_ShareFolder.Size = new System.Drawing.Size(147, 45);
            this.btn_ShareFolder.TabIndex = 1;
            this.btn_ShareFolder.Text = "Share a Folder";
            this.btn_ShareFolder.UseVisualStyleBackColor = true;
            this.btn_ShareFolder.Click += new System.EventHandler(this.btn_ShareFolder_Click);
            // 
            // btn_ShareFile
            // 
            this.btn_ShareFile.Location = new System.Drawing.Point(26, 103);
            this.btn_ShareFile.Name = "btn_ShareFile";
            this.btn_ShareFile.Size = new System.Drawing.Size(147, 45);
            this.btn_ShareFile.TabIndex = 0;
            this.btn_ShareFile.Text = "Share a File";
            this.btn_ShareFile.UseVisualStyleBackColor = true;
            this.btn_ShareFile.Click += new System.EventHandler(this.btn_ShareFile_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::XShare.Properties.Resources.Folder;
            this.pictureBox2.Location = new System.Drawing.Point(26, 154);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(147, 69);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::XShare.Properties.Resources.File;
            this.pictureBox1.Location = new System.Drawing.Point(26, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(147, 69);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // frm_Select_Share_Type__Directory_Or_File_
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(215, 304);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_Select_Share_Type__Directory_Or_File_";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XShare";
            this.Load += new System.EventHandler(this.frm_Select_Share_Type__Directory_Or_File__Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_ShareFolder;
        private System.Windows.Forms.Button btn_ShareFile;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}