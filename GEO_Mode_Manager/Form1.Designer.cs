namespace GEO_Mode_Manager
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pathLabel = new System.Windows.Forms.Label();
            this.actionLbl = new System.Windows.Forms.Label();
            this.downloadLabel = new System.Windows.Forms.Label();
            this.setPathButton = new System.Windows.Forms.Button();
            this.savePathHolder = new System.Windows.Forms.TextBox();
            this.modOptionsBox = new System.Windows.Forms.ComboBox();
            this.setDownloadButton = new System.Windows.Forms.Button();
            this.downloadPathHolder = new System.Windows.Forms.TextBox();
            this.startButton = new System.Windows.Forms.Button();
            this.versionOptionsBox = new System.Windows.Forms.ComboBox();
            this.versionLbl = new System.Windows.Forms.Label();
            this.howToUseBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pathLabel
            // 
            this.pathLabel.AutoSize = true;
            this.pathLabel.Location = new System.Drawing.Point(93, 90);
            this.pathLabel.Name = "pathLabel";
            this.pathLabel.Size = new System.Drawing.Size(180, 22);
            this.pathLabel.TabIndex = 0;
            this.pathLabel.Text = "Game File Directory:";
            // 
            // actionLbl
            // 
            this.actionLbl.AutoSize = true;
            this.actionLbl.Location = new System.Drawing.Point(158, 386);
            this.actionLbl.Name = "actionLbl";
            this.actionLbl.Size = new System.Drawing.Size(136, 22);
            this.actionLbl.TabIndex = 1;
            this.actionLbl.Text = "Desired Action:";
            // 
            // downloadLabel
            // 
            this.downloadLabel.AutoSize = true;
            this.downloadLabel.Location = new System.Drawing.Point(51, 210);
            this.downloadLabel.Name = "downloadLabel";
            this.downloadLabel.Size = new System.Drawing.Size(222, 22);
            this.downloadLabel.TabIndex = 2;
            this.downloadLabel.Text = "Mod Download Directory:";
            // 
            // setPathButton
            // 
            this.setPathButton.Location = new System.Drawing.Point(282, 46);
            this.setPathButton.Name = "setPathButton";
            this.setPathButton.Size = new System.Drawing.Size(479, 100);
            this.setPathButton.TabIndex = 3;
            this.setPathButton.Text = "Select Folder";
            this.setPathButton.UseVisualStyleBackColor = true;
            this.setPathButton.Click += new System.EventHandler(this.setPathButton_Click);
            // 
            // savePathHolder
            // 
            this.savePathHolder.Location = new System.Drawing.Point(282, 82);
            this.savePathHolder.Name = "savePathHolder";
            this.savePathHolder.Size = new System.Drawing.Size(479, 30);
            this.savePathHolder.TabIndex = 4;
            // 
            // modOptionsBox
            // 
            this.modOptionsBox.FormattingEnabled = true;
            this.modOptionsBox.Items.AddRange(new object[] {
            "Select an Action",
            "Install GEO Mode",
            "Uninstall GEO Mode"});
            this.modOptionsBox.Location = new System.Drawing.Point(315, 378);
            this.modOptionsBox.Name = "modOptionsBox";
            this.modOptionsBox.Size = new System.Drawing.Size(220, 30);
            this.modOptionsBox.TabIndex = 5;
            // 
            // setDownloadButton
            // 
            this.setDownloadButton.Location = new System.Drawing.Point(279, 179);
            this.setDownloadButton.Name = "setDownloadButton";
            this.setDownloadButton.Size = new System.Drawing.Size(482, 100);
            this.setDownloadButton.TabIndex = 6;
            this.setDownloadButton.Text = "Select Folder";
            this.setDownloadButton.UseVisualStyleBackColor = true;
            this.setDownloadButton.Click += new System.EventHandler(this.setDownloadButton_Click);
            // 
            // downloadPathHolder
            // 
            this.downloadPathHolder.Location = new System.Drawing.Point(282, 202);
            this.downloadPathHolder.Name = "downloadPathHolder";
            this.downloadPathHolder.Size = new System.Drawing.Size(479, 30);
            this.downloadPathHolder.TabIndex = 7;
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(282, 453);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(229, 92);
            this.startButton.TabIndex = 8;
            this.startButton.Text = "Go!";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // versionOptionsBox
            // 
            this.versionOptionsBox.FormattingEnabled = true;
            this.versionOptionsBox.Items.AddRange(new object[] {
            "V1.0",
            "V1.1.5",
            "V1.2",
            "V1.3"});
            this.versionOptionsBox.Location = new System.Drawing.Point(315, 312);
            this.versionOptionsBox.Name = "versionOptionsBox";
            this.versionOptionsBox.Size = new System.Drawing.Size(220, 30);
            this.versionOptionsBox.TabIndex = 10;
            // 
            // versionLbl
            // 
            this.versionLbl.AutoSize = true;
            this.versionLbl.Location = new System.Drawing.Point(158, 320);
            this.versionLbl.Name = "versionLbl";
            this.versionLbl.Size = new System.Drawing.Size(144, 22);
            this.versionLbl.TabIndex = 9;
            this.versionLbl.Text = "Version Number:";
            // 
            // howToUseBtn
            // 
            this.howToUseBtn.Location = new System.Drawing.Point(623, 472);
            this.howToUseBtn.Name = "howToUseBtn";
            this.howToUseBtn.Size = new System.Drawing.Size(138, 73);
            this.howToUseBtn.TabIndex = 11;
            this.howToUseBtn.Text = "How to Use:";
            this.howToUseBtn.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 567);
            this.Controls.Add(this.howToUseBtn);
            this.Controls.Add(this.versionOptionsBox);
            this.Controls.Add(this.versionLbl);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.setDownloadButton);
            this.Controls.Add(this.downloadPathHolder);
            this.Controls.Add(this.modOptionsBox);
            this.Controls.Add(this.setPathButton);
            this.Controls.Add(this.savePathHolder);
            this.Controls.Add(this.downloadLabel);
            this.Controls.Add(this.actionLbl);
            this.Controls.Add(this.pathLabel);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "GEO Mode Patcher";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pathLabel;
        private System.Windows.Forms.Label actionLbl;
        private System.Windows.Forms.Label downloadLabel;
        private System.Windows.Forms.Button setPathButton;
        private System.Windows.Forms.TextBox savePathHolder;
        private System.Windows.Forms.ComboBox modOptionsBox;
        private System.Windows.Forms.Button setDownloadButton;
        private System.Windows.Forms.TextBox downloadPathHolder;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.ComboBox versionOptionsBox;
        private System.Windows.Forms.Label versionLbl;
        private System.Windows.Forms.Button howToUseBtn;
    }
}

