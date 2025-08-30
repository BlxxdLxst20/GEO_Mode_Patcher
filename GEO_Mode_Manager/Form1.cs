/*
 * Authors: Twist_SR and GioTGM
 * Source: Form1.cs
 * 
 * Date: 08/25/2025
 * 
 * Purpose: A program to be used to help users install and remove GEO Mode files from their game.
 */


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace GEO_Mode_Manager
{
    public partial class MainForm : Form
    {
        public int caseNumber;
        public string downloadPath, gamePath; 

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            modOptionsBox.SelectedIndex = 0;
            versionOptionsBox.SelectedIndex = 0;

            savePathHolder.Enabled = false;
            downloadPathHolder.Enabled = false;
        }

        private void file_dialog_button_clicked(object sender, EventArgs e, int n)
        {
            FolderBrowserDialog browserDialog = new FolderBrowserDialog();

            DialogResult result = browserDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (n == 1)
                {
                    savePathHolder.Text = browserDialog.SelectedPath;
                    gamePath = savePathHolder.Text;
                    setPathButton.Visible = false;
                }
                else
                {
                    downloadPathHolder.Text = browserDialog.SelectedPath;
                    downloadPath = downloadPathHolder.Text;
                    setDownloadButton.Visible = false;
                }
            }
        }
         
        private void setPathButton_Click(object sender, EventArgs e)
        {
            caseNumber = 1;
            file_dialog_button_clicked(sender, e, caseNumber);
        }

        private void setDownloadButton_Click(object sender, EventArgs e)
        {
            caseNumber = 2;
            file_dialog_button_clicked(sender, e, caseNumber);
        }


        private void startButton_Click(object sender, EventArgs e)
        {
            if (setPathButton.Visible == false || setDownloadButton.Visible == false)
            {
                if (gamePath != null && downloadPath != null)
                {
                    if (!Directory.Exists(gamePath) || !Directory.Exists(downloadPath))
                    {
                        MessageBox.Show("One or more of the file paths specified was invalid.");
                    }

                    switch (modOptionsBox.SelectedIndex)
                    {
                        case 1:

                            Environment.CurrentDirectory = gamePath;

                            string fullGamePath = Path.Combine(gamePath, "Cuphead_Data");
                            string newGamePath = Path.Combine(gamePath, "Cuphead_Info");

                            Console.WriteLine(gamePath);
                            Console.WriteLine(downloadPath);

                            Directory.Move(fullGamePath, newGamePath);

                            string versionNumber = versionOptionsBox.Text;

                            string versionPath = Path.Combine(downloadPath, versionNumber);

                            string folderPath = Path.Combine(versionPath, "Cuphead_Data");

                           string finalPath = gamePath + "\\Cuphead_Data";

                            Directory.Move(folderPath, finalPath);

                            MessageBox.Show("Successfully installed GEO Mode. Good luck ;)");

                            break;

                        case 2:

                            Environment.CurrentDirectory = gamePath;

                            string moddedPath = gamePath + "\\Cuphead_Data";
                            string vanillaPath = gamePath + "\\Cuphead_Info";

                            string versionLocation = downloadPath + "\\" + versionOptionsBox.Text;

                            // Currently restores it to Desktop
                            Directory.Move(moddedPath, versionLocation);

                            // This, however, works as intended
                            Directory.Move(vanillaPath, moddedPath);

                            MessageBox.Show("GEO Mode was disabled successfully. You're safe from its pain :p");

                            break;

                        default:

                            MessageBox.Show("Please select whether you want to install or uninstall GEO Mode.");
                            break;
                    }
                }
            }
        }
    }
}

// Fuck GEO Mode Djimmi frfr