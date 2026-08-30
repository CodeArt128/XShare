using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XShare
{
    public static class Form_MaxDisabler
    {
        public static void Disable(Form f) {
            f.MaximizeBox = false;
            f.MaximumSize = f.Size;
            f.MinimumSize = f.Size;
        }
    }
}
