using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROIECT_browser
{
    public partial class BlockedLogsForm : Form
    {
        public BlockedLogsForm()
        {
            InitializeComponent();
        }

        private async void BlockedLogsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                List<BlockedLogEntry> logs = await BlockedLogRepository.Instance.GetAllAsync();
                dgvLogs.DataSource = logs;

                if (dgvLogs.Columns["Id"] != null)
                {
                    dgvLogs.Columns["Id"].Visible = false;
                }
                if (dgvLogs.Columns["BlockedAt"] != null)
                {
                    dgvLogs.Columns["BlockedAt"].HeaderText = "Data si ora";
                }
                if (dgvLogs.Columns["Url"] != null)
                {
                    dgvLogs.Columns["Url"].HeaderText = "Adresa URL";
                }
                if (dgvLogs.Columns["Keyword"] != null)
                {
                    dgvLogs.Columns["Keyword"].HeaderText = "Cuvant-cheie";
                }
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                MessageBox.Show(
                    "Eroare la citirea jurnalului: " + ex.Message,
                    "Eroare DB",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
