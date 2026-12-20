namespace PROIECT_browser
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            btnBack = new ToolStripButton();
            btnForw = new ToolStripButton();
            btnHome = new ToolStripButton();
            txtURL = new ToolStripTextBox();
            btnGO = new ToolStripButton();
            wvBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
            menuStrip1 = new MenuStrip();
            cuvinteInterziseToolStripMenuItem = new ToolStripMenuItem();
            vizualiareToolStripMenuItem = new ToolStripMenuItem();
            adaugareToolStripMenuItem = new ToolStripMenuItem();
            jurnalBlocariToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)wvBrowser).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnBack, btnForw, btnHome, txtURL, btnGO });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(891, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnBack
            // 
            btnBack.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnBack.Image = (Image)resources.GetObject("btnBack.Image");
            btnBack.ImageTransparentColor = Color.Magenta;
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(29, 24);
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // btnForw
            // 
            btnForw.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnForw.Image = (Image)resources.GetObject("btnForw.Image");
            btnForw.ImageTransparentColor = Color.Magenta;
            btnForw.Name = "btnForw";
            btnForw.Size = new Size(29, 24);
            btnForw.Text = "toolStripButton1";
            btnForw.Click += btnForw_Click;
            // 
            // btnHome
            // 
            btnHome.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageTransparentColor = Color.Magenta;
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(29, 24);
            btnHome.Text = "toolStripButton2";
            btnHome.Click += btnHome_Click;
            // 
            // txtURL
            // 
            txtURL.Name = "txtURL";
            txtURL.Size = new Size(300, 27);
            txtURL.KeyDown += txtURL_KeyDown;
            // 
            // btnGO
            // 
            btnGO.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnGO.Image = (Image)resources.GetObject("btnGO.Image");
            btnGO.ImageTransparentColor = Color.Magenta;
            btnGO.Name = "btnGO";
            btnGO.Size = new Size(32, 24);
            btnGO.Text = "Go";
            btnGO.Click += btnGO_Click;
            // 
            // wvBrowser
            // 
            wvBrowser.AllowExternalDrop = true;
            wvBrowser.CreationProperties = null;
            wvBrowser.DefaultBackgroundColor = Color.White;
            wvBrowser.Dock = DockStyle.Fill;
            wvBrowser.Location = new Point(0, 55);
            wvBrowser.Name = "wvBrowser";
            wvBrowser.Size = new Size(891, 395);
            wvBrowser.TabIndex = 1;
            wvBrowser.ZoomFactor = 1D;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cuvinteInterziseToolStripMenuItem, jurnalBlocariToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(891, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // cuvinteInterziseToolStripMenuItem
            // 
            cuvinteInterziseToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { vizualiareToolStripMenuItem, adaugareToolStripMenuItem });
            cuvinteInterziseToolStripMenuItem.Name = "cuvinteInterziseToolStripMenuItem";
            cuvinteInterziseToolStripMenuItem.Size = new Size(134, 24);
            cuvinteInterziseToolStripMenuItem.Text = "Cuvinte interzise:";
            // 
            // vizualiareToolStripMenuItem
            // 
            vizualiareToolStripMenuItem.Name = "vizualiareToolStripMenuItem";
            vizualiareToolStripMenuItem.Size = new Size(160, 26);
            vizualiareToolStripMenuItem.Text = "Stergere:";
            vizualiareToolStripMenuItem.Click += vizualiareToolStripMenuItem_Click;
            // 
            // adaugareToolStripMenuItem
            // 
            adaugareToolStripMenuItem.Name = "adaugareToolStripMenuItem";
            adaugareToolStripMenuItem.Size = new Size(160, 26);
            adaugareToolStripMenuItem.Text = "Adaugare:";
            adaugareToolStripMenuItem.Click += adaugareToolStripMenuItem_Click;
            // 
            // jurnalBlocariToolStripMenuItem
            // 
            jurnalBlocariToolStripMenuItem.Name = "jurnalBlocariToolStripMenuItem";
            jurnalBlocariToolStripMenuItem.Size = new Size(114, 24);
            jurnalBlocariToolStripMenuItem.Text = "Jurnal blocari:";
            jurnalBlocariToolStripMenuItem.Click += jurnalBlocariToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 450);
            Controls.Add(wvBrowser);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Browser";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)wvBrowser).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripTextBox txtURL;
        private Microsoft.Web.WebView2.WinForms.WebView2 wvBrowser;
        private ToolStripButton btnGO;
        private ToolStripButton btnBack;
        private ToolStripButton btnForw;
        private ToolStripButton btnHome;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cuvinteInterziseToolStripMenuItem;
        private ToolStripMenuItem vizualiareToolStripMenuItem;
        private ToolStripMenuItem adaugareToolStripMenuItem;
        private ToolStripMenuItem jurnalBlocariToolStripMenuItem;
    }
}
