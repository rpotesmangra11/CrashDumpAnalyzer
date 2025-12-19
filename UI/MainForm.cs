using CrashDumpAnalyzer.Models;
using CrashDumpAnalyzer.Services;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CrashDumpAnalyzer
{
    public partial class MainForm : Form
    {
        private readonly CrashParser _parser = new CrashParser();
        private readonly CrashAnalyzer _analyzer = new CrashAnalyzer();
        private WinDbgRunner _winDbg;

        // Default output folder (Desktop)
        private string _outputFolder =
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        public MainForm()
        {
            InitializeComponent();

            // ----------------------------------------
            // Initialize WinDbg runner (auto-detect cdb.exe)
            // ----------------------------------------
            try
            {
                _winDbg = new WinDbgRunner();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "WinDbg Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // ----------------------------------------
            // Configure crash file drop panel UI
            // ----------------------------------------
            loadPanel.BackColor = Color.Gainsboro;
            loadPanel.BorderStyle = BorderStyle.FixedSingle;
            loadPanel.AllowDrop = true;
            loadPanel.Cursor = Cursors.Hand;

            // Drag & drop + click support
            loadPanel.DragEnter += Panel_DragEnter;
            loadPanel.DragDrop += Panel_DragDrop;
            loadPanel.MouseUp += LoadPanel_MouseUp;

            // Label is visual only — do not intercept clicks
            lblUploadText.Enabled = false;

            // ----------------------------------------
            // Output path textbox polish
            // ----------------------------------------
            txtOutputPath.Text = _outputFolder;
            txtOutputPath.WordWrap = false;
            txtOutputPath.ScrollBars = RichTextBoxScrollBars.Horizontal;
            txtOutputPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtOutputPath.ReadOnly = true;
            txtOutputPath.Enabled = false;

            // Tooltip
            toolTip1.SetToolTip(
                txtOutputPath,
                "Folder where analysis output will be saved");
        }

        // ----------------------------------------
        // Panel click opens file dialog
        // ----------------------------------------
        private void LoadPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                OpenCrashFileDialog();
        }

        private void btnLoadCrashDump_Click(object sender, EventArgs e)
        {
            OpenCrashFileDialog();
        }

        private bool _isDialogOpen = false;

        private void OpenCrashFileDialog()
        {
            if (_isDialogOpen)
                return;

            try
            {
                _isDialogOpen = true;

                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = "Select Crash File";
                    dlg.Filter =
                        "Crash files (*.dmp;*.txt;*.log)|*.dmp;*.txt;*.log|All files (*.*)|*.*";

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        LoadCrashFile(dlg.FileName);
                    }
                }
            }
            finally
            {
                _isDialogOpen = false;
            }
        }

        // ----------------------------------------
        // Drag & Drop handling
        // ----------------------------------------
        private void Panel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                loadPanel.BackColor = Color.Silver;
            }
        }

        private void Panel_DragDrop(object sender, DragEventArgs e)
        {
            loadPanel.BackColor = Color.Gainsboro;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                LoadCrashFile(files[0]);
        }

        // ----------------------------------------
        // Core processing logic
        // ----------------------------------------
        private void LoadCrashFile(string filePath)
        {
            if (_winDbg == null)
            {
                MessageBox.Show(
                    "WinDbg is not available. Please install Windows Debugging Tools.",
                    "WinDbg Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ----------------------------------------
                // Show processing indicator
                // ----------------------------------------
                ShowProcessing("Running WinDbg analysis...");

                // ----------------------------------------
                // 1) Run WinDbg or load text
                // ----------------------------------------
                string rawOutput;

                if (Path.GetExtension(filePath)
                    .Equals(".dmp", StringComparison.OrdinalIgnoreCase))
                {
                    rawOutput = _winDbg.AnalyzeDump(filePath);
                }
                else
                {
                    rawOutput = File.ReadAllText(filePath);
                }

                // ----------------------------------------
                // 2) Sanitize raw WinDbg output
                // ----------------------------------------
                string sanitized = CrashSanitizer.Sanitize(rawOutput);

                // ----------------------------------------
                // 3) Extract support-focused summary
                // ----------------------------------------
                WinDbgSupportSummary summary =
                    WinDbgExtractor.Extract(sanitized);

                // ----------------------------------------
                // 4) Ownership heuristic
                // ----------------------------------------
                string origin = WinDbgExtractor.DetermineOrigin(
                    summary,
                    "YourAppModuleNameHere"
                );

                // ----------------------------------------
                // 5) Save sanitized WinDbg output
                // ----------------------------------------
                string sanitizedOutputPath = Path.Combine(
                    _outputFolder,
                    $"windbg_output_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                File.WriteAllText(sanitizedOutputPath, sanitized);

                // ----------------------------------------
                // 6) Build AI-safe payload
                // ----------------------------------------
                string aiPayload = AiPayloadBuilder.Build(summary, origin);

                string aiPayloadPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"ai_payload_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                File.WriteAllText(aiPayloadPath, aiPayload);

                // ----------------------------------------
                // 7) Generate support-facing findings
                // ----------------------------------------
                string aiFindings =
                    AiFindingsSimulator.Generate(summary, origin);

                string supportReport =
                    SupportReportBuilder.Build(summary);

                // ----------------------------------------
                // 8) Event Viewer correlation (DEMO TIME)
                // ----------------------------------------
                DateTime crashTime = DateTime.Today
                    .AddHours(11)
                    .AddMinutes(45);

                DateTime windowStart = crashTime.AddSeconds(-60);
                DateTime windowEnd = crashTime.AddSeconds(10);

                string eventOutputPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "event_viewer_output.txt");

                EventLogReader.ExportEvents(
                    windowStart,
                    windowEnd,
                    eventOutputPath);

                // ----------------------------------------
                // 9) Display SUPPORT report in UI
                // ----------------------------------------
                txtRawCrash.Text = supportReport;

                // ----------------------------------------
                // Done
                // ----------------------------------------
                HideProcessing(
                    "Analysis complete.\n" +
                    $"Sanitized output:\n{sanitizedOutputPath}\n",
                    Color.DarkGreen);
            }
            catch (Exception ex)
            {
                progressBarAnalysis.Visible = false;

                lblStatus.Text = "Error analyzing crash file.";
                lblStatus.ForeColor = Color.DarkRed;

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowProcessing(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.Black;

            progressBarAnalysis.Visible = true;
            progressBarAnalysis.Style = ProgressBarStyle.Marquee;

            // Force UI refresh before long-running work
            Application.DoEvents();
        }

        private void HideProcessing(string message, Color color)
        {
            progressBarAnalysis.Visible = false;

            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }



        // ----------------------------------------
        // Choose output folder
        // ----------------------------------------
        private void btnChooseOutputFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select output folder for crash analysis results";
                dlg.SelectedPath = _outputFolder;
                dlg.ShowNewFolderButton = true;

                if (dlg.ShowDialog() == DialogResult.OK &&
                    Directory.Exists(dlg.SelectedPath))
                {
                    _outputFolder = dlg.SelectedPath;
                    txtOutputPath.Text = _outputFolder;
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
