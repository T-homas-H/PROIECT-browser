namespace PROIECT_browser
{
    partial class KeywordsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listKeywords = new ListBox();
            btnDelete = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // listKeywords
            // 
            listKeywords.FormattingEnabled = true;
            listKeywords.Location = new Point(12, 12);
            listKeywords.Name = "listKeywords";
            listKeywords.Size = new Size(159, 244);
            listKeywords.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(193, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Sterge";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(193, 82);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Inchide";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // KeywordsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnDelete);
            Controls.Add(listKeywords);
            Name = "KeywordsForm";
            Text = "KeywordsForm";
            Load += KeywordsForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox listKeywords;
        private Button btnDelete;
        private Button btnCancel;
    }
}