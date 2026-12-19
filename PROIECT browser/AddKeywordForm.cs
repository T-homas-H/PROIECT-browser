using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROIECT_browser
{
    public partial class AddKeywordForm : Form
    {
        public string Keyword { get; private set; }
        public AddKeywordForm()
        {
            InitializeComponent();
            Keyword = string.Empty;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string value = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Introdu un cuvânt-cheie.");
                DialogResult = DialogResult.None;
                return;
            }

            Keyword = value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
