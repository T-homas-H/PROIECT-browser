using System.IO;

namespace PROIECT_browser
{
    public partial class Form1 : Form
    {
        private const string HomeUrl = "https://www.google.com";
        private readonly List<string> _blockedKeywords = new List<string>
        {
            "banana",
            "sixseven",
            "roblox"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGO_Click(object sender, EventArgs e)
        {
            NavigateFromAddressBar();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (wvBrowser.CoreWebView2 == null)
            {
                return;
            }

            if (wvBrowser.CoreWebView2.CanGoBack)
            {
                wvBrowser.CoreWebView2.GoBack();
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string dbPath = Path.Combine(AppContext.BaseDirectory, "blocked.db");
                KeywordRepository.Instance.Configure(dbPath);

                BlockedLogRepository.Instance.Configure(dbPath);
                await BlockedLogRepository.Instance.InitializeAsync();

                await KeywordRepository.Instance.InitializeAsync();
                List<string> savedKeywords = await KeywordRepository.Instance.GetAllAsync();

                _blockedKeywords.Clear();

                if (savedKeywords.Count == 0)
                {
                    string[] defaultKeywords = { "banana", "sixseven", "roblox" };
                    foreach (string keyword in defaultKeywords)
                    {
                        await KeywordRepository.Instance.AddAsync(keyword);
                    }

                    savedKeywords = await KeywordRepository.Instance.GetAllAsync();
                }

                _blockedKeywords.AddRange(savedKeywords);
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                MessageBox.Show(
                    "Eroare la baza de date SQLite: " + ex.Message,
                    "Eroare DB",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            await wvBrowser.EnsureCoreWebView2Async();
            wvBrowser.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
            wvBrowser.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
            wvBrowser.CoreWebView2.Navigate(HomeUrl);
        }

        private void CoreWebView2_NavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            if (wvBrowser.CoreWebView2 == null)
            {
                return;
            }

            btnBack.Enabled = wvBrowser.CoreWebView2.CanGoBack;
            btnForw.Enabled = wvBrowser.CoreWebView2.CanGoForward;
            txtURL.Text = wvBrowser.CoreWebView2.Source;
        }

        private async void CoreWebView2_NavigationStarting(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs e)
        {
            string uri = e.Uri;

            if (string.IsNullOrWhiteSpace(uri))
            {
                return;
            }

            foreach (string keyword in _blockedKeywords)
            {
                bool containsKeyword = uri.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                if (containsKeyword)
                {
                    e.Cancel = true;

                    try
                    {
                        await BlockedLogRepository.Instance.LogAsync(uri, keyword);
                    }
                    catch (Microsoft.Data.Sqlite.SqliteException ex)
                    {
                        MessageBox.Show(
                            "Eroare la salvarea in jurnalul de blocari: " + ex.Message,
                            "Eroare DB",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }

                    MessageBox.Show("Pagina blocata din cauza cuvantului: " + keyword);
                    return;
                }
            }
        }

        private void btnForw_Click(object sender, EventArgs e)
        {
            if (wvBrowser.CoreWebView2 == null)
            {
                return;
            }

            if (wvBrowser.CoreWebView2.CanGoForward)
            {
                wvBrowser.CoreWebView2.GoForward();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (wvBrowser.CoreWebView2 != null)
            {
                wvBrowser.CoreWebView2.Navigate(HomeUrl);
            }
        }

        private bool TryBuildValidUrl(string rawAddress, out string normalizedUrl, out string errorMessage)
        {
            normalizedUrl = string.Empty;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(rawAddress))
            {
                errorMessage = "Introdu o adresa URL.";
                return false;
            }

            string candidate = rawAddress.Trim();
            bool hasHttps = candidate.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            bool hasHttp = candidate.StartsWith("http://", StringComparison.OrdinalIgnoreCase);

            if (hasHttps == false && hasHttp == false)
            {
                candidate = "https://" + candidate;
            }

            Uri? uriResult;
            bool isValidUri = Uri.TryCreate(candidate, UriKind.Absolute, out uriResult);

            if (isValidUri == false || uriResult == null)
            {
                errorMessage = "Adresa URL nu este valida.";
                return false;
            }

            bool isHttpScheme = uriResult.Scheme == Uri.UriSchemeHttp;
            bool isHttpsScheme = uriResult.Scheme == Uri.UriSchemeHttps;

            if (isHttpScheme == false && isHttpsScheme == false)
            {
                errorMessage = "Sunt permise doar adresele http:// sau https://.";
                return false;
            }

            normalizedUrl = uriResult.AbsoluteUri;
            return true;
        }

        private void NavigateFromAddressBar()
        {
            if (wvBrowser.CoreWebView2 == null)
            {
                return;
            }

            string normalizedUrl;
            string errorMessage;
            bool isValid = TryBuildValidUrl(txtURL.Text, out normalizedUrl, out errorMessage);

            if (isValid == false)
            {
                MessageBox.Show(errorMessage, "Adresa invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            wvBrowser.CoreWebView2.Navigate(normalizedUrl);
        }

        private void txtURL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                NavigateFromAddressBar();
            }
        }

        private void vizualiareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (KeywordsForm dialog = new KeywordsForm(_blockedKeywords))
            {
                dialog.ShowDialog(this);
            }
        }

        private async void adaugareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AddKeywordForm dialog = new AddKeywordForm(_blockedKeywords))
            {
                DialogResult result = dialog.ShowDialog(this);

                if (result != DialogResult.OK)
                {
                    return;
                }

                string newKeyword = dialog.Keyword.Trim();

                if (string.IsNullOrWhiteSpace(newKeyword))
                {
                    return;
                }

                if (newKeyword.Length > 64)
                {
                    MessageBox.Show("Cuvantul poate avea maximum 64 de caractere.");
                    return;
                }

                bool alreadyExists = false;

                foreach (string keyword in _blockedKeywords)
                {
                    if (string.Equals(keyword, newKeyword, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (alreadyExists)
                {
                    MessageBox.Show("Cuvantul exista deja in lista !!");
                    return;
                }

                try
                {
                    bool added = await KeywordRepository.Instance.AddAsync(newKeyword);

                    if (!added)
                    {
                        MessageBox.Show("Cuvantul exista deja in baza de date.");
                        return;
                    }

                    _blockedKeywords.Clear();
                    List<string> savedKeywords = await KeywordRepository.Instance.GetAllAsync();
                    _blockedKeywords.AddRange(savedKeywords);
                }
                catch (Microsoft.Data.Sqlite.SqliteException ex)
                {
                    MessageBox.Show(
                        "Eroare la salvarea in baza de date: " + ex.Message,
                        "Eroare DB",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void jurnalBlocariToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using BlockedLogsForm dialog = new BlockedLogsForm();
            dialog.ShowDialog(this);
        }
    }
}