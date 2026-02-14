namespace WallTurbo;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Button btnVideoSelector = null!;
    private Label lblSelectedVideo = null!;
    private Panel pnlSettings = null!;
    private Label lblQuality = null!;
    private ComboBox cboQuality = null!;
    private Label lblFps = null!;
    private TrackBar trkFps = null!;
    private Label lblFpsValue = null!;
    private Button btnAdvancedToggle = null!;
    private Panel pnlAdvanced = null!;
    private Label lblStretchMode = null!;
    private ComboBox cboStretchMode = null!;
    private CheckBox chkMute = null!;
    private CheckBox chkHardwareAcceleration = null!;
    private CheckBox chkRunAtStartup = null!;
    private Button btnApplyNow = null!;
    private OpenFileDialog openVideoDialog = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private ToolStripMenuItem trayOpenMenuItem = null!;
    private ToolStripMenuItem trayExitMenuItem = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        btnVideoSelector = new Button();
        lblSelectedVideo = new Label();
        pnlSettings = new Panel();
        lblQuality = new Label();
        cboQuality = new ComboBox();
        lblFps = new Label();
        trkFps = new TrackBar();
        lblFpsValue = new Label();
        btnAdvancedToggle = new Button();
        pnlAdvanced = new Panel();
        lblStretchMode = new Label();
        cboStretchMode = new ComboBox();
        chkMute = new CheckBox();
        chkHardwareAcceleration = new CheckBox();
        chkRunAtStartup = new CheckBox();
        btnApplyNow = new Button();
        openVideoDialog = new OpenFileDialog();
        trayIcon = new NotifyIcon(components);
        trayMenu = new ContextMenuStrip(components);
        trayOpenMenuItem = new ToolStripMenuItem();
        trayExitMenuItem = new ToolStripMenuItem();
        pnlSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkFps).BeginInit();
        pnlAdvanced.SuspendLayout();
        trayMenu.SuspendLayout();
        SuspendLayout();
        // 
        // btnVideoSelector
        // 
        btnVideoSelector.Location = new Point(16, 16);
        btnVideoSelector.Name = "btnVideoSelector";
        btnVideoSelector.Size = new Size(140, 34);
        btnVideoSelector.TabIndex = 0;
        btnVideoSelector.Text = "Video Selector";
        btnVideoSelector.UseVisualStyleBackColor = true;
        btnVideoSelector.Click += btnVideoSelector_Click;
        // 
        // lblSelectedVideo
        // 
        lblSelectedVideo.AutoEllipsis = true;
        lblSelectedVideo.Location = new Point(172, 22);
        lblSelectedVideo.Name = "lblSelectedVideo";
        lblSelectedVideo.Size = new Size(580, 20);
        lblSelectedVideo.TabIndex = 1;
        lblSelectedVideo.Text = "No .mp4 selected";
        // 
        // pnlSettings
        // 
        pnlSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlSettings.BorderStyle = BorderStyle.FixedSingle;
        pnlSettings.Controls.Add(lblQuality);
        pnlSettings.Controls.Add(cboQuality);
        pnlSettings.Controls.Add(lblFps);
        pnlSettings.Controls.Add(trkFps);
        pnlSettings.Controls.Add(lblFpsValue);
        pnlSettings.Controls.Add(btnAdvancedToggle);
        pnlSettings.Controls.Add(pnlAdvanced);
        pnlSettings.Controls.Add(chkRunAtStartup);
        pnlSettings.Controls.Add(btnApplyNow);
        pnlSettings.Location = new Point(16, 66);
        pnlSettings.Name = "pnlSettings";
        pnlSettings.Size = new Size(736, 356);
        pnlSettings.TabIndex = 2;
        // 
        // lblQuality
        // 
        lblQuality.AutoSize = true;
        lblQuality.Location = new Point(14, 16);
        lblQuality.Name = "lblQuality";
        lblQuality.Size = new Size(105, 20);
        lblQuality.TabIndex = 0;
        lblQuality.Text = "Quality preset:";
        // 
        // cboQuality
        // 
        cboQuality.DropDownStyle = ComboBoxStyle.DropDownList;
        cboQuality.FormattingEnabled = true;
        cboQuality.Location = new Point(14, 41);
        cboQuality.Name = "cboQuality";
        cboQuality.Size = new Size(220, 28);
        cboQuality.TabIndex = 1;
        // 
        // lblFps
        // 
        lblFps.AutoSize = true;
        lblFps.Location = new Point(14, 86);
        lblFps.Name = "lblFps";
        lblFps.Size = new Size(86, 20);
        lblFps.TabIndex = 2;
        lblFps.Text = "FPS (24-60):";
        // 
        // trkFps
        // 
        trkFps.LargeChange = 6;
        trkFps.Location = new Point(14, 112);
        trkFps.Maximum = 60;
        trkFps.Minimum = 24;
        trkFps.Name = "trkFps";
        trkFps.Size = new Size(640, 56);
        trkFps.TabIndex = 3;
        trkFps.TickFrequency = 6;
        trkFps.Value = 30;
        trkFps.Scroll += trkFps_Scroll;
        // 
        // lblFpsValue
        // 
        lblFpsValue.Location = new Point(660, 112);
        lblFpsValue.Name = "lblFpsValue";
        lblFpsValue.Size = new Size(60, 30);
        lblFpsValue.TabIndex = 4;
        lblFpsValue.Text = "30";
        lblFpsValue.TextAlign = ContentAlignment.MiddleRight;
        // 
        // btnAdvancedToggle
        // 
        btnAdvancedToggle.Location = new Point(14, 170);
        btnAdvancedToggle.Name = "btnAdvancedToggle";
        btnAdvancedToggle.Size = new Size(180, 32);
        btnAdvancedToggle.TabIndex = 5;
        btnAdvancedToggle.Text = "Advanced settings";
        btnAdvancedToggle.UseVisualStyleBackColor = true;
        btnAdvancedToggle.Click += btnAdvancedToggle_Click;
        // 
        // pnlAdvanced
        // 
        pnlAdvanced.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlAdvanced.BorderStyle = BorderStyle.FixedSingle;
        pnlAdvanced.Controls.Add(lblStretchMode);
        pnlAdvanced.Controls.Add(cboStretchMode);
        pnlAdvanced.Controls.Add(chkMute);
        pnlAdvanced.Controls.Add(chkHardwareAcceleration);
        pnlAdvanced.Location = new Point(14, 208);
        pnlAdvanced.Name = "pnlAdvanced";
        pnlAdvanced.Size = new Size(706, 89);
        pnlAdvanced.TabIndex = 6;
        // 
        // lblStretchMode
        // 
        lblStretchMode.AutoSize = true;
        lblStretchMode.Location = new Point(12, 12);
        lblStretchMode.Name = "lblStretchMode";
        lblStretchMode.Size = new Size(94, 20);
        lblStretchMode.TabIndex = 0;
        lblStretchMode.Text = "Stretch mode";
        // 
        // cboStretchMode
        // 
        cboStretchMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStretchMode.FormattingEnabled = true;
        cboStretchMode.Location = new Point(12, 36);
        cboStretchMode.Name = "cboStretchMode";
        cboStretchMode.Size = new Size(220, 28);
        cboStretchMode.TabIndex = 1;
        // 
        // chkMute
        // 
        chkMute.AutoSize = true;
        chkMute.Checked = true;
        chkMute.CheckState = CheckState.Checked;
        chkMute.Location = new Point(268, 38);
        chkMute.Name = "chkMute";
        chkMute.Size = new Size(104, 24);
        chkMute.TabIndex = 2;
        chkMute.Text = "Mute audio";
        chkMute.UseVisualStyleBackColor = true;
        // 
        // chkHardwareAcceleration
        // 
        chkHardwareAcceleration.AutoSize = true;
        chkHardwareAcceleration.Checked = true;
        chkHardwareAcceleration.CheckState = CheckState.Checked;
        chkHardwareAcceleration.Location = new Point(408, 38);
        chkHardwareAcceleration.Name = "chkHardwareAcceleration";
        chkHardwareAcceleration.Size = new Size(180, 24);
        chkHardwareAcceleration.TabIndex = 3;
        chkHardwareAcceleration.Text = "Hardware acceleration";
        chkHardwareAcceleration.UseVisualStyleBackColor = true;
        // 
        // chkRunAtStartup
        // 
        chkRunAtStartup.AutoSize = true;
        chkRunAtStartup.Location = new Point(14, 309);
        chkRunAtStartup.Name = "chkRunAtStartup";
        chkRunAtStartup.Size = new Size(253, 24);
        chkRunAtStartup.TabIndex = 7;
        chkRunAtStartup.Text = "Run WallTurbo at Windows startup";
        chkRunAtStartup.UseVisualStyleBackColor = true;
        // 
        // btnApplyNow
        // 
        btnApplyNow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApplyNow.Location = new Point(582, 304);
        btnApplyNow.Name = "btnApplyNow";
        btnApplyNow.Size = new Size(138, 34);
        btnApplyNow.TabIndex = 8;
        btnApplyNow.Text = "Apply now";
        btnApplyNow.UseVisualStyleBackColor = true;
        btnApplyNow.Click += btnApplyNow_Click;
        // 
        // openVideoDialog
        // 
        openVideoDialog.Filter = "MP4 Files (*.mp4)|*.mp4";
        openVideoDialog.Title = "Select wallpaper video";
        // 
        // trayIcon
        // 
        trayIcon.ContextMenuStrip = trayMenu;
        trayIcon.Text = "WallTurbo";
        trayIcon.Visible = true;
        trayIcon.DoubleClick += trayIcon_DoubleClick;
        // 
        // trayMenu
        // 
        trayMenu.ImageScalingSize = new Size(20, 20);
        trayMenu.Items.AddRange(new ToolStripItem[] { trayOpenMenuItem, trayExitMenuItem });
        trayMenu.Name = "trayMenu";
        trayMenu.Size = new Size(123, 52);
        // 
        // trayOpenMenuItem
        // 
        trayOpenMenuItem.Name = "trayOpenMenuItem";
        trayOpenMenuItem.Size = new Size(122, 24);
        trayOpenMenuItem.Text = "Open";
        trayOpenMenuItem.Click += trayOpenMenuItem_Click;
        // 
        // trayExitMenuItem
        // 
        trayExitMenuItem.Name = "trayExitMenuItem";
        trayExitMenuItem.Size = new Size(122, 24);
        trayExitMenuItem.Text = "Exit";
        trayExitMenuItem.Click += trayExitMenuItem_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(768, 437);
        Controls.Add(pnlSettings);
        Controls.Add(lblSelectedVideo);
        Controls.Add(btnVideoSelector);
        MaximizeBox = false;
        MinimumSize = new Size(786, 484);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "WallTurbo";
        FormClosing += MainForm_FormClosing;
        Resize += MainForm_Resize;
        pnlSettings.ResumeLayout(false);
        pnlSettings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkFps).EndInit();
        pnlAdvanced.ResumeLayout(false);
        pnlAdvanced.PerformLayout();
        trayMenu.ResumeLayout(false);
        ResumeLayout(false);
    }
}
