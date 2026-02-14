namespace WallTurbo;

public sealed class TosAcceptForm : Form
{
    private Label lblMessage = null!;
    private CheckBox chkDontShow = null!;
    private LinkLabel lnkTos = null!;
    private Button btnUnderstand = null!;

    public bool DontShowAgain => chkDontShow.Checked;

    public TosAcceptForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        lblMessage = new Label
        {
            Text = "By clicking \"I understand\", you automatically accept the Full Official TOS of WallTurbo.",
            Location = new Point(20, 20),
            MaximumSize = new Size(440, 0),
            AutoSize = true,
            Font = new Font(this.Font.FontFamily, 10F)
        };

        chkDontShow = new CheckBox
        {
            Text = "Don't show again, I accept TOS",
            Location = new Point(20, 95),
            AutoSize = true,
            Font = new Font(this.Font.FontFamily, 9F)
        };

        lnkTos = new LinkLabel
        {
            Text = "TOS here",
            Location = new Point(20, 125),
            AutoSize = true,
            LinkColor = Color.Blue,
            VisitedLinkColor = Color.Blue,
            Cursor = Cursors.Hand
        };
        lnkTos.LinkClicked += (s, e) =>
        {
            e.Link!.Visited = true;
            OpenTos();
        };

        btnUnderstand = new Button
        {
            Text = "I understand",
            Location = new Point(220, 165),
            Size = new Size(120, 32),
            DialogResult = DialogResult.OK
        };
        btnUnderstand.Click += (s, e) => Close();

        AcceptButton = btnUnderstand;
        CancelButton = null;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(480, 220);
        Text = "WallTurbo - Terms of Service";

        Controls.Add(lblMessage);
        Controls.Add(chkDontShow);
        Controls.Add(lnkTos);
        Controls.Add(btnUnderstand);

        ResumeLayout(false);
    }

    private void OpenTos()
    {
        string tosPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TOS.txt");
        try
        {
            if (File.Exists(tosPath))
            {
                var psi = new System.Diagnostics.ProcessStartInfo(tosPath)
                {
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            else
            {
                MessageBox.Show(this, "TOS.txt not found.", "WallTurbo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not open TOS: {ex.Message}", "WallTurbo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
