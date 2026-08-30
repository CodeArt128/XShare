namespace XShare
{
    partial class QRCode_Generator_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QRCode_Generator_Form));
            this.txt_value = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.QR_Code = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.QR_Code)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_value
            // 
            this.txt_value.Location = new System.Drawing.Point(20, 299);
            this.txt_value.Margin = new System.Windows.Forms.Padding(4);
            this.txt_value.Name = "txt_value";
            this.txt_value.ReadOnly = true;
            this.txt_value.Size = new System.Drawing.Size(198, 27);
            this.txt_value.TabIndex = 1;
            this.txt_value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_value.TextChanged += new System.EventHandler(this.txt_value_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "1- Connect to this network ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(76, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "2- Scan it";
            // 
            // btn_Stop
            // 
            this.btn_Stop.Location = new System.Drawing.Point(17, 333);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(200, 33);
            this.btn_Stop.TabIndex = 4;
            this.btn_Stop.Text = "Stop";
            this.btn_Stop.UseVisualStyleBackColor = true;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(81, 274);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "Address:";
            // 
            // QR_Code
            // 
            this.QR_Code.Location = new System.Drawing.Point(17, 66);
            this.QR_Code.Margin = new System.Windows.Forms.Padding(4);
            this.QR_Code.Name = "QR_Code";
            this.QR_Code.Size = new System.Drawing.Size(200, 200);
            this.QR_Code.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.QR_Code.TabIndex = 0;
            this.QR_Code.TabStop = false;
            // 
            // QRCode_Generator_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(235, 378);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_Stop);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_value);
            this.Controls.Add(this.QR_Code);
            this.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QRCode_Generator_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Scan it";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.QRCode_Generator_Form_FormClosing);
            this.Load += new System.EventHandler(this.QRCode_Generator_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.QR_Code)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox QR_Code;
        private System.Windows.Forms.TextBox txt_value;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Label label3;
    }
}