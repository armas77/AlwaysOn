namespace AlwaysOn.PowerAPI;

partial class MainForm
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
        this.components = new System.ComponentModel.Container();
        this.panelTop = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.panelStatus = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.btnToggle = new System.Windows.Forms.Button();
        this.groupOptions = new System.Windows.Forms.GroupBox();
        this.chkMinimizeToTray = new System.Windows.Forms.CheckBox();
        this.groupLog = new System.Windows.Forms.GroupBox();
        this.txtLog = new System.Windows.Forms.TextBox();
        this.btnClearLog = new System.Windows.Forms.Button();
        this.panelBottom = new System.Windows.Forms.Panel();
        this.linkAbout = new System.Windows.Forms.LinkLabel();
        this.lblMethod = new System.Windows.Forms.Label();
        this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
        this.panelTop.SuspendLayout();
        this.panelStatus.SuspendLayout();
        this.groupOptions.SuspendLayout();
        this.groupLog.SuspendLayout();
        this.panelBottom.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelTop
        // 
        this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
        this.panelTop.Controls.Add(this.lblTitle);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 0);
        this.panelTop.Name = "panelTop";
        this.panelTop.Size = new System.Drawing.Size(600, 60);
        this.panelTop.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(15, 15);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(346, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Always On - Power API";
        // 
        // panelStatus
        // 
        this.panelStatus.BackColor = System.Drawing.Color.LightGray;
        this.panelStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panelStatus.Controls.Add(this.lblStatus);
        this.panelStatus.Location = new System.Drawing.Point(20, 80);
        this.panelStatus.Name = "panelStatus";
        this.panelStatus.Size = new System.Drawing.Size(560, 50);
        this.panelStatus.TabIndex = 1;
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblStatus.Location = new System.Drawing.Point(10, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(540, 30);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Status: INACTIVE - Normal power management";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnToggle
        // 
        this.btnToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnToggle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnToggle.ForeColor = System.Drawing.Color.White;
        this.btnToggle.Location = new System.Drawing.Point(150, 150);
        this.btnToggle.Name = "btnToggle";
        this.btnToggle.Size = new System.Drawing.Size(300, 50);
        this.btnToggle.TabIndex = 2;
        this.btnToggle.Text = "Enable Keep Awake";
        this.btnToggle.UseVisualStyleBackColor = false;
        this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
        // 
        // groupOptions
        // 
        this.groupOptions.Controls.Add(this.chkMinimizeToTray);
        this.groupOptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.groupOptions.Location = new System.Drawing.Point(20, 220);
        this.groupOptions.Name = "groupOptions";
        this.groupOptions.Size = new System.Drawing.Size(560, 60);
        this.groupOptions.TabIndex = 3;
        this.groupOptions.TabStop = false;
        this.groupOptions.Text = "Options";
        // 
        // chkMinimizeToTray
        // 
        this.chkMinimizeToTray.AutoSize = true;
        this.chkMinimizeToTray.Checked = true;
        this.chkMinimizeToTray.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkMinimizeToTray.Location = new System.Drawing.Point(15, 25);
        this.chkMinimizeToTray.Name = "chkMinimizeToTray";
        this.chkMinimizeToTray.Size = new System.Drawing.Size(255, 23);
        this.chkMinimizeToTray.TabIndex = 0;
        this.chkMinimizeToTray.Text = "Minimize to system tray when closed";
        this.chkMinimizeToTray.UseVisualStyleBackColor = true;
        this.chkMinimizeToTray.CheckedChanged += new System.EventHandler(this.chkMinimizeToTray_CheckedChanged);
        // 
        // groupLog
        // 
        this.groupLog.Controls.Add(this.txtLog);
        this.groupLog.Controls.Add(this.btnClearLog);
        this.groupLog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.groupLog.Location = new System.Drawing.Point(20, 290);
        this.groupLog.Name = "groupLog";
        this.groupLog.Size = new System.Drawing.Size(560, 200);
        this.groupLog.TabIndex = 4;
        this.groupLog.TabStop = false;
        this.groupLog.Text = "Activity Log";
        // 
        // txtLog
        // 
        this.txtLog.BackColor = System.Drawing.Color.White;
        this.txtLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtLog.Location = new System.Drawing.Point(15, 25);
        this.txtLog.Multiline = true;
        this.txtLog.Name = "txtLog";
        this.txtLog.ReadOnly = true;
        this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtLog.Size = new System.Drawing.Size(530, 130);
        this.txtLog.TabIndex = 0;
        // 
        // btnClearLog
        // 
        this.btnClearLog.Location = new System.Drawing.Point(445, 165);
        this.btnClearLog.Name = "btnClearLog";
        this.btnClearLog.Size = new System.Drawing.Size(100, 25);
        this.btnClearLog.TabIndex = 1;
        this.btnClearLog.Text = "Clear Log";
        this.btnClearLog.UseVisualStyleBackColor = true;
        this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
        // 
        // panelBottom
        // 
        this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.panelBottom.Controls.Add(this.linkAbout);
        this.panelBottom.Controls.Add(this.lblMethod);
        this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelBottom.Location = new System.Drawing.Point(0, 500);
        this.panelBottom.Name = "panelBottom";
        this.panelBottom.Size = new System.Drawing.Size(600, 40);
        this.panelBottom.TabIndex = 5;
        // 
        // linkAbout
        // 
        this.linkAbout.AutoSize = true;
        this.linkAbout.Location = new System.Drawing.Point(540, 12);
        this.linkAbout.Name = "linkAbout";
        this.linkAbout.Size = new System.Drawing.Size(40, 15);
        this.linkAbout.TabIndex = 1;
        this.linkAbout.TabStop = true;
        this.linkAbout.Text = "About";
        this.linkAbout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkAbout_LinkClicked);
        // 
        // lblMethod
        // 
        this.lblMethod.AutoSize = true;
        this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        this.lblMethod.ForeColor = System.Drawing.Color.Gray;
        this.lblMethod.Location = new System.Drawing.Point(15, 12);
        this.lblMethod.Name = "lblMethod";
        this.lblMethod.Size = new System.Drawing.Size(235, 15);
        this.lblMethod.TabIndex = 0;
        this.lblMethod.Text = "Method: Windows SetThreadExecutionState";
        // 
        // notifyIcon
        // 
        this.notifyIcon.Text = "Always On - Power API";
        this.notifyIcon.Visible = false;
        this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(600, 540);
        this.Controls.Add(this.panelBottom);
        this.Controls.Add(this.groupLog);
        this.Controls.Add(this.groupOptions);
        this.Controls.Add(this.btnToggle);
        this.Controls.Add(this.panelStatus);
        this.Controls.Add(this.panelTop);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Always On - Power API";
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.panelStatus.ResumeLayout(false);
        this.groupOptions.ResumeLayout(false);
        this.groupOptions.PerformLayout();
        this.groupLog.ResumeLayout(false);
        this.groupLog.PerformLayout();
        this.panelBottom.ResumeLayout(false);
        this.panelBottom.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelStatus;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnToggle;
    private System.Windows.Forms.GroupBox groupOptions;
    private System.Windows.Forms.CheckBox chkMinimizeToTray;
    private System.Windows.Forms.GroupBox groupLog;
    private System.Windows.Forms.TextBox txtLog;
    private System.Windows.Forms.Button btnClearLog;
    private System.Windows.Forms.Panel panelBottom;
    private System.Windows.Forms.Label lblMethod;
    private System.Windows.Forms.LinkLabel linkAbout;
    private System.Windows.Forms.NotifyIcon notifyIcon;
}

