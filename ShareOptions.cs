using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XShare
{
    public partial class ShareOptions : Form
    {
        public ShareType SetType;
        public enum ShareType { 
        Folder,
        File
        }
        public ShareOptions()
        {
            InitializeComponent();
        }

        private void ShareOptions_Load(object sender, EventArgs e)
        {
            Form_MaxDisabler.Disable(this);
        }

        private void btn_SelectLocation_Click(object sender, EventArgs e)
        {
            if (SetType == ShareType.Folder)
            {
                FolderBrowserDialog fb = new FolderBrowserDialog();
                if (fb.ShowDialog() == DialogResult.OK) { 
                    txt_location.Text = fb.SelectedPath;
                }
            }
            else {
                OpenFileDialog op = new OpenFileDialog();
                if (op.ShowDialog() == DialogResult.OK) {
                    txt_location.Text = op.FileName;
                }
            }
        }

        private void btn_Share_Click(object sender, EventArgs e)
        {
            if (txt_Port.Text != "" && txt_location.Text != "")
            {
                ShareMethods.Share(txt_Port.Text, txt_location.Text, SetType);
            }
            else {
                MessageBox.Show("Please Enter Location And Port", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
