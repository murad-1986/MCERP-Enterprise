using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MCERP.Helpers;

namespace MCERP.Forms.Security
{
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }
    }
}
