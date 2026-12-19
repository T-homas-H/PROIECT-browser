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

        private void CoreWebView2_NavigationStarting(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs e)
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

        private void NavigateFromAddressBar()
        {
            if (wvBrowser.CoreWebView2 == null)
            {
                return;
            }

            string adresa = txtURL.Text.Trim();

            if (string.IsNullOrWhiteSpace(adresa))
            {
                return;
            }

            bool areHttps = adresa.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            bool areHttp = adresa.StartsWith("http://", StringComparison.OrdinalIgnoreCase);

            if (areHttps == false && areHttp == false)
            {
                adresa = "https://" + adresa;
            }

            wvBrowser.CoreWebView2.Navigate(adresa);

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

        private void adaugareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AddKeywordForm dialog = new AddKeywordForm())
            {
                DialogResult result = dialog.ShowDialog(this);

                if (result != DialogResult.OK)
                {
                    return;
                }

                string newKeyword = dialog.Keyword;

                if (string.IsNullOrWhiteSpace(newKeyword))
                {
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

                _blockedKeywords.Add(newKeyword);
            }
        }

    }
}
