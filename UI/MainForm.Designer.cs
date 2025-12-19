namespace CrashDumpAnalyzer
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
            this.components = new System.ComponentModel.Container();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblUploadCrashDumps = new System.Windows.Forms.Label();
            this.lblUploadText = new System.Windows.Forms.Label();
            this.loadPanel = new System.Windows.Forms.Panel();
            this.btnChooseOutputFolder = new System.Windows.Forms.Button();
            this.txtOutputPath = new System.Windows.Forms.RichTextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.progressBarAnalysis = new System.Windows.Forms.ProgressBar();
            this.txtRawCrash = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.loadPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(38, 627);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(131, 16);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Status: Awaiting Input";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(570, 737);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(102, 46);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblUploadCrashDumps
            // 
            this.lblUploadCrashDumps.AutoSize = true;
            this.lblUploadCrashDumps.Location = new System.Drawing.Point(38, 46);
            this.lblUploadCrashDumps.Name = "lblUploadCrashDumps";
            this.lblUploadCrashDumps.Size = new System.Drawing.Size(136, 16);
            this.lblUploadCrashDumps.TabIndex = 6;
            this.lblUploadCrashDumps.Text = "Upload Crash Dumps";
            // 
            // lblUploadText
            // 
            this.lblUploadText.AutoSize = true;
            this.lblUploadText.Location = new System.Drawing.Point(173, 128);
            this.lblUploadText.Name = "lblUploadText";
            this.lblUploadText.Size = new System.Drawing.Size(256, 16);
            this.lblUploadText.TabIndex = 0;
            this.lblUploadText.Text = "Drag and drop a file here, or click to select";
            // 
            // loadPanel
            // 
            this.loadPanel.AllowDrop = true;
            this.loadPanel.Controls.Add(this.lblUploadText);
            this.loadPanel.Location = new System.Drawing.Point(41, 74);
            this.loadPanel.Name = "loadPanel";
            this.loadPanel.Size = new System.Drawing.Size(602, 266);
            this.loadPanel.TabIndex = 3;
            // 
            // btnChooseOutputFolder
            // 
            this.btnChooseOutputFolder.AutoSize = true;
            this.btnChooseOutputFolder.Location = new System.Drawing.Point(85, 384);
            this.btnChooseOutputFolder.Name = "btnChooseOutputFolder";
            this.btnChooseOutputFolder.Size = new System.Drawing.Size(153, 31);
            this.btnChooseOutputFolder.TabIndex = 7;
            this.btnChooseOutputFolder.Text = "Choose Output Folder";
            this.btnChooseOutputFolder.UseVisualStyleBackColor = true;
            this.btnChooseOutputFolder.Click += new System.EventHandler(this.btnChooseOutputFolder_Click);
            // 
            // txtOutputPath
            // 
            this.txtOutputPath.Location = new System.Drawing.Point(259, 384);
            this.txtOutputPath.Name = "txtOutputPath";
            this.txtOutputPath.Size = new System.Drawing.Size(340, 31);
            this.txtOutputPath.TabIndex = 8;
            this.txtOutputPath.Text = "";
            // 
            // progressBarAnalysis
            // 
            this.progressBarAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBarAnalysis.Location = new System.Drawing.Point(52, 701);
            this.progressBarAnalysis.MarqueeAnimationSpeed = 60;
            this.progressBarAnalysis.Name = "progressBarAnalysis";
            this.progressBarAnalysis.Size = new System.Drawing.Size(380, 23);
            this.progressBarAnalysis.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarAnalysis.TabIndex = 9;
            this.progressBarAnalysis.Visible = false;
            // 
            // txtRawCrash
            // 
            this.txtRawCrash.Location = new System.Drawing.Point(41, 466);
            this.txtRawCrash.Name = "txtRawCrash";
            this.txtRawCrash.Size = new System.Drawing.Size(602, 142);
            this.txtRawCrash.TabIndex = 10;
            this.txtRawCrash.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 436);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Summary";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 795);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRawCrash);
            this.Controls.Add(this.progressBarAnalysis);
            this.Controls.Add(this.txtOutputPath);
            this.Controls.Add(this.btnChooseOutputFolder);
            this.Controls.Add(this.lblUploadCrashDumps);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.loadPanel);
            this.Controls.Add(this.lblStatus);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crash Dump Analyzer";
            this.loadPanel.ResumeLayout(false);
            this.loadPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblUploadCrashDumps;
        private System.Windows.Forms.Label lblUploadText;
        private System.Windows.Forms.Panel loadPanel;
        private System.Windows.Forms.Button btnChooseOutputFolder;
        private System.Windows.Forms.RichTextBox txtOutputPath;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ProgressBar progressBarAnalysis;
        private System.Windows.Forms.RichTextBox txtRawCrash;
        private System.Windows.Forms.Label label1;
    }
}

