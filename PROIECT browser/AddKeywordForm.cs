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
        private readonly IReadOnlyList<string> _existingKeywords;
        public string Keyword { get; private set; } = string.Empty;
        public AddKeywordForm(IReadOnlyList<string> existingKeywords)
        {
            InitializeComponent();
            _existingKeywords = existingKeywords;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                errorProvider1.SetError(txtKeyword, "Cuvantul nu poate fi gol.");
                DialogResult = DialogResult.None;
                return;
            }

            if (keyword.Length > 64)
            {
                errorProvider1.SetError(txtKeyword, "Lungimea maxima este de 64 de caractere.");
                DialogResult = DialogResult.None;
                return;
            }

            for (int i = 0; i < _existingKeywords.Count; i++)
            {
                if (string.Equals(_existingKeywords[i], keyword, StringComparison.OrdinalIgnoreCase))
                {
                    errorProvider1.SetError(txtKeyword, "Acest cuvant exista deja.");
                    DialogResult = DialogResult.None;
                    return;
                }
            }

            errorProvider1.SetError(txtKeyword, string.Empty);
            Keyword = keyword;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtKeyword, string.Empty);
        }
    }
}
