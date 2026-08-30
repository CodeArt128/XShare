using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;

namespace XShare
{
    public partial class QRCode_Generator_Form : Form
    {
        public string Address;
        public QRCode_Generator_Form()
        {
            InitializeComponent();
        }

        private void QRCode_Generator_Form_Load(object sender, EventArgs e)
        {
            Form_MaxDisabler.Disable(this);
            GenerateQR_Code();
            txt_value.Text = Address;
        }
        private void GenerateQR_Code() {
            QRCodeGenerator generator = new QRCodeGenerator();
            QRCodeData data = generator.CreateQrCode(Address, QRCodeGenerator.ECCLevel.Q);
            QRCode qr = new QRCode(data);
            QR_Code.Image = qr.GetGraphic(20);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            ShareMethods.Stop();
            DialogResult = DialogResult.OK;
        }

        private void txt_value_TextChanged(object sender, EventArgs e)
        {

        }

        private void QRCode_Generator_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            ShareMethods.Stop();
        }
    }
}
