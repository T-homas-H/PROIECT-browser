using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROIECT_browser
{
    public partial class KeywordsForm : Form
    {
        private readonly List<string> _keywords;

        public KeywordsForm(List<string> keywords)
        {
            InitializeComponent();
            _keywords = keywords;
            LoadKeywords();
        }

        private void KeywordsForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadKeywords()
        {
            listKeywords.Items.Clear();

            foreach (string keyword in _keywords)
            {
                listKeywords.Items.Add(keyword);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (listKeywords.SelectedItem == null)
            {
                MessageBox.Show("Selecteaza un cuvant pentru a-l stergere.");
                return;
            }

            string selectedKeyword = listKeywords.SelectedItem.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(selectedKeyword))
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Esti sigur vrei sa stergi cuvantul \"" + selectedKeyword + "\"?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = await KeywordRepository.Instance.DeleteAsync(selectedKeyword);

                if (!deleted)
                {
                    MessageBox.Show("Cuvantul nu a fost gasit in baza de date.");
                    return;
                }

                _keywords.RemoveAll(k =>
                    string.Equals(k, selectedKeyword, StringComparison.OrdinalIgnoreCase));

                LoadKeywords();
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                MessageBox.Show(
                    "Eroare la stergerea din baza de date: " + ex.Message,
                    "Eroare DB",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}