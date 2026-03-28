using System.Runtime.InteropServices;

namespace AlwaysOn.PowerAPI;

public partial class MainForm : Form
{
    // Import the Windows API function
    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags);

    [FlagsAttribute]
    private enum EXECUTION_STATE : uint
    {
        ES_AWAYMODE_REQUIRED = 0x00000040,
        ES_CONTINUOUS = 0x80000000,
        ES_DISPLAY_REQUIRED = 0x00000002,
        ES_SYSTEM_REQUIRED = 0x00000001
    }

    private bool isKeepAwakeEnabled = false;

    public MainForm()
    {
        InitializeComponent();
        InitializeApp();
    }

    private void InitializeApp()
    {
        // Set up the system tray icon
        notifyIcon.Icon = SystemIcons.Application;
        notifyIcon.Text = "Always On - Power API";
        notifyIcon.Visible = false;

        // Configure the context menu for the system tray
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Show", null, (s, e) => ShowMainWindow());
        contextMenu.Items.Add("Toggle Keep Awake", null, (s, e) => btnToggle_Click(s, e));
        contextMenu.Items.Add("-");
        contextMenu.Items.Add("Exit", null, (s, e) => ExitApplication());
        notifyIcon.ContextMenuStrip = contextMenu;

        // Update initial UI state
        UpdateUI();
    }

    private void btnToggle_Click(object sender, EventArgs e)
    {
        if (isKeepAwakeEnabled)
        {
            DisableKeepAwake();
        }
        else
        {
            EnableKeepAwake();
        }
        UpdateUI();
    }

    private void EnableKeepAwake()
    {
        // Keep display on and system awake
        SetThreadExecutionState(
            EXECUTION_STATE.ES_CONTINUOUS |
            EXECUTION_STATE.ES_DISPLAY_REQUIRED |
            EXECUTION_STATE.ES_SYSTEM_REQUIRED
        );

        isKeepAwakeEnabled = true;
        AddLog("Keep awake ENABLED - System and display will stay on");
        
        if (notifyIcon.Visible)
        {
            notifyIcon.ShowBalloonTip(2000, "Always On", "Computer will stay awake", ToolTipIcon.Info);
        }
    }

    private void DisableKeepAwake()
    {
        // Return to normal power management
        SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS);

        isKeepAwakeEnabled = false;
        AddLog("Keep awake DISABLED - Normal power management restored");
        
        if (notifyIcon.Visible)
        {
            notifyIcon.ShowBalloonTip(2000, "Always On", "Normal power management", ToolTipIcon.Info);
        }
    }

    private void UpdateUI()
    {
        if (isKeepAwakeEnabled)
        {
            btnToggle.Text = "Disable Keep Awake";
            lblStatus.Text = "Status: ACTIVE - Computer staying awake";
            lblStatus.ForeColor = Color.Green;
            panelStatus.BackColor = Color.LightGreen;
        }
        else
        {
            btnToggle.Text = "Enable Keep Awake";
            lblStatus.Text = "Status: INACTIVE - Normal power management";
            lblStatus.ForeColor = Color.Gray;
            panelStatus.BackColor = Color.LightGray;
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
            notifyIcon.ShowBalloonTip(2000, "Always On - Power API", 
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
        // Restore normal power management when closing
        if (isKeepAwakeEnabled)
        {
            DisableKeepAwake();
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

    private void linkAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show(
            "Always On - Power API Version\n\n" +
            "This application uses the Windows SetThreadExecutionState API to prevent " +
            "the system from entering sleep mode and keeps the display on.\n\n" +
            "Method: Windows Power Management API\n" +
            "Benefits:\n" +
            "- Official Windows API\n" +
            "- No interference with user input\n" +
            "- Clean and reliable\n\n" +
            "© 2025",
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

