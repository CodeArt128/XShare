using System;
using System.Windows.Forms;

namespace XShare
{
    public partial class frm_Select_Share_Type__Directory_Or_File_ : Form
    {
        public frm_Select_Share_Type__Directory_Or_File_()
        {
            InitializeComponent();
        }

        private void frm_Select_Share_Type__Directory_Or_File__Load(object sender, EventArgs e)
        {
            Form_MaxDisabler.Disable(this);
        }

        private void btn_ShareFile_Click(object sender, EventArgs e)
        {
            ShareOptions shareOptions = new ShareOptions();
            shareOptions.SetType = ShareOptions.ShareType.File;
            shareOptions.ShowDialog();
        }

        private void btn_ShareFolder_Click(object sender, EventArgs e)
        {
            ShareOptions shareOptions = new ShareOptions();
            shareOptions.SetType = ShareOptions.ShareType.Folder;
            shareOptions.ShowDialog();
        }
    }
}
