using System.Runtime.InteropServices;

namespace AlwaysOn.MouseSimulator;

public partial class MainForm : Form
{
    // Import Windows API for mouse events
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

    private const uint MOUSEEVENTF_MOVE = 0x0001;

    private System.Windows.Forms.Timer? movementTimer;
    private bool isSimulationActive = false;
    private int movementIntervalMinutes = 1;
    private int movementCount = 0;

    public MainForm()
    {
        InitializeComponent();
        InitializeApp();
    }

    private void InitializeApp()
    {
        // Set up the system tray icon
        notifyIcon.Icon = SystemIcons.Application;
        notifyIcon.Text = "Always On - Mouse Simulator";
        notifyIcon.Visible = false;

        // Configure the context menu for the system tray
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Show", null, (s, e) => ShowMainWindow());
        contextMenu.Items.Add("Toggle Simulation", null, (s, e) => btnToggle_Click(s, e));
        contextMenu.Items.Add("-");
        contextMenu.Items.Add("Exit", null, (s, e) => ExitApplication());
        notifyIcon.ContextMenuStrip = contextMenu;

        // Initialize the timer
        movementTimer = new System.Windows.Forms.Timer();
        movementTimer.Tick += MovementTimer_Tick;

        // Set default interval
        numInterval.Value = movementIntervalMinutes;

        // Update initial UI state
        UpdateUI();
    }

    private void btnToggle_Click(object sender, EventArgs e)
    {
        if (isSimulationActive)
        {
            StopSimulation();
        }
        else
        {
            StartSimulation();
        }
        UpdateUI();
    }

    private void StartSimulation()
    {
        if (movementTimer == null) return;

        movementIntervalMinutes = (int)numInterval.Value;
        movementTimer.Interval = movementIntervalMinutes * 60 * 1000; // Convert to milliseconds
        movementTimer.Start();

        isSimulationActive = true;
        movementCount = 0;
        AddLog($"Mouse simulation STARTED - Movement every {movementIntervalMinutes} minute(s)");

        if (notifyIcon.Visible)
        {
            notifyIcon.ShowBalloonTip(2000, "Always On", "Mouse simulation active", ToolTipIcon.Info);
        }
    }

    private void StopSimulation()
    {
        if (movementTimer == null) return;

        movementTimer.Stop();
        isSimulationActive = false;
        AddLog($"Mouse simulation STOPPED - Total movements: {movementCount}");

        if (notifyIcon.Visible)
        {
            notifyIcon.ShowBalloonTip(2000, "Always On", "Mouse simulation stopped", ToolTipIcon.Info);
        }
    }

    private void MovementTimer_Tick(object? sender, EventArgs e)
    {
        SimulateMouseMovement();
        movementCount++;
        lblMovementCount.Text = $"Movements: {movementCount}";
    }

    private void SimulateMouseMovement()
    {
        try
        {
            // Move mouse 1 pixel right, then 1 pixel left (returns to original position)
            mouse_event(MOUSEEVENTF_MOVE, 1, 0, 0, 0);
            Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_MOVE, -1, 0, 0, 0);

            AddLog($"Mouse movement simulated (#{movementCount + 1})");
        }
        catch (Exception ex)
        {
            AddLog($"ERROR: {ex.Message}");
        }
    }

    private void UpdateUI()
    {
        if (isSimulationActive)
        {
            btnToggle.Text = "Stop Simulation";
            lblStatus.Text = "Status: ACTIVE - Simulating mouse movement";
            lblStatus.ForeColor = Color.Green;
            panelStatus.BackColor = Color.LightGreen;
            numInterval.Enabled = false;
        }
        else
        {
            btnToggle.Text = "Start Simulation";
            lblStatus.Text = "Status: INACTIVE - No simulation";
            lblStatus.ForeColor = Color.Gray;
            panelStatus.BackColor = Color.LightGray;
            numInterval.Enabled = true;
        }
    }

    private void AddLog(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string logEntry = $"[{timestamp}] {message}";

        if (txtLog.InvokeRequired)
        {
            txtLog.Invoke(new Action(() => AddLog(message)));
        }
        else
        {
            txtLog.AppendText(logEntry + Environment.NewLine);
            // Auto-scroll to bottom
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }
    }

    private void chkMinimizeToTray_CheckedChanged(object sender, EventArgs e)
    {
        // This is handled in OnResize
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (WindowState == FormWindowState.Minimized && chkMinimizeToTray.Checked)
        {
            Hide();
            notifyIcon.Visible = true;
            notifyIcon.ShowBalloonTip(2000, "Always On - Mouse Simulator",
                "Application is running in the background. Double-click icon to restore.",
                ToolTipIcon.Info);
        }
    }

    private void notifyIcon_DoubleClick(object sender, EventArgs e)
    {
        ShowMainWindow();
    }

    private void ShowMainWindow()
    {
        Show();
        WindowState = FormWindowState.Normal;
        notifyIcon.Visible = false;
        BringToFront();
        Activate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Stop simulation when closing
        if (isSimulationActive)
        {
            StopSimulation();
        }

        if (movementTimer != null)
        {
            movementTimer.Dispose();
        }

        notifyIcon.Visible = false;
        notifyIcon.Dispose();

        base.OnFormClosing(e);
    }

    private void ExitApplication()
    {
        Application.Exit();
    }

    private void btnClearLog_Click(object sender, EventArgs e)
    {
        txtLog.Clear();
        AddLog("Log cleared");
    }

    private void btnTestMove_Click(object sender, EventArgs e)
    {
        SimulateMouseMovement();
        AddLog("Test movement executed (manual)");
    }

    private void linkAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show(
            "Always On - Mouse Simulator Version\n\n" +
            "This application simulates subtle mouse movements to prevent " +
            "the system from entering sleep mode and appearing away/idle.\n\n" +
            "Method: Windows mouse_event API\n" +
            "Movement: 1 pixel right, then left (returns to original position)\n\n" +
            "Benefits:\n" +
            "- Simulates user presence\n" +
            "- Prevents 'Away' status in apps\n" +
            "- Minimal mouse displacement\n\n" +
            "Note: This method may interfere with user activity when active.\n\n" +
            "© 2025",
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

