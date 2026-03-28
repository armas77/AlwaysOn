namespace AlwaysOn.MouseSimulator;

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
        this.lblMovementCount = new System.Windows.Forms.Label();
        this.btnToggle = new System.Windows.Forms.Button();
        this.groupSettings = new System.Windows.Forms.GroupBox();
        this.btnTestMove = new System.Windows.Forms.Button();
        this.numInterval = new System.Windows.Forms.NumericUpDown();
        this.lblInterval = new System.Windows.Forms.Label();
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
        this.groupSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
        this.groupOptions.SuspendLayout();
        this.groupLog.SuspendLayout();
        this.panelBottom.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelTop
        // 
        this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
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
        this.lblTitle.Size = new System.Drawing.Size(407, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Always On - Mouse Simulator";
        // 
        // panelStatus
        // 
        this.panelStatus.BackColor = System.Drawing.Color.LightGray;
        this.panelStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panelStatus.Controls.Add(this.lblStatus);
        this.panelStatus.Controls.Add(this.lblMovementCount);
        this.panelStatus.Location = new System.Drawing.Point(20, 80);
        this.panelStatus.Name = "panelStatus";
        this.panelStatus.Size = new System.Drawing.Size(560, 60);
        this.panelStatus.TabIndex = 1;
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblStatus.Location = new System.Drawing.Point(10, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(540, 25);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Status: INACTIVE - No simulation";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblMovementCount
        // 
        this.lblMovementCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblMovementCount.ForeColor = System.Drawing.Color.DimGray;
        this.lblMovementCount.Location = new System.Drawing.Point(10, 35);
        this.lblMovementCount.Name = "lblMovementCount";
        this.lblMovementCount.Size = new System.Drawing.Size(540, 20);
        this.lblMovementCount.TabIndex = 1;
        this.lblMovementCount.Text = "Movements: 0";
        this.lblMovementCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnToggle
        // 
        this.btnToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
        this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnToggle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnToggle.ForeColor = System.Drawing.Color.White;
        this.btnToggle.Location = new System.Drawing.Point(150, 160);
        this.btnToggle.Name = "btnToggle";
        this.btnToggle.Size = new System.Drawing.Size(300, 50);
        this.btnToggle.TabIndex = 2;
        this.btnToggle.Text = "Start Simulation";
        this.btnToggle.UseVisualStyleBackColor = false;
        this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
        // 
        // groupSettings
        // 
        this.groupSettings.Controls.Add(this.btnTestMove);
        this.groupSettings.Controls.Add(this.numInterval);
        this.groupSettings.Controls.Add(this.lblInterval);
        this.groupSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.groupSettings.Location = new System.Drawing.Point(20, 230);
        this.groupSettings.Name = "groupSettings";
        this.groupSettings.Size = new System.Drawing.Size(560, 70);
        this.groupSettings.TabIndex = 3;
        this.groupSettings.TabStop = false;
        this.groupSettings.Text = "Settings";
        // 
        // btnTestMove
        // 
        this.btnTestMove.Location = new System.Drawing.Point(420, 28);
        this.btnTestMove.Name = "btnTestMove";
        this.btnTestMove.Size = new System.Drawing.Size(125, 30);
        this.btnTestMove.TabIndex = 2;
        this.btnTestMove.Text = "Test Movement";
        this.btnTestMove.UseVisualStyleBackColor = true;
        this.btnTestMove.Click += new System.EventHandler(this.btnTestMove_Click);
        // 
        // numInterval
        // 
        this.numInterval.Location = new System.Drawing.Point(200, 30);
        this.numInterval.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
        this.numInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
        this.numInterval.Name = "numInterval";
        this.numInterval.Size = new System.Drawing.Size(80, 25);
        this.numInterval.TabIndex = 1;
        this.numInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
        // 
        // lblInterval
        // 
        this.lblInterval.AutoSize = true;
        this.lblInterval.Location = new System.Drawing.Point(15, 32);
        this.lblInterval.Name = "lblInterval";
        this.lblInterval.Size = new System.Drawing.Size(179, 19);
        this.lblInterval.TabIndex = 0;
        this.lblInterval.Text = "Movement interval (minutes):";
        // 
        // groupOptions
        // 
        this.groupOptions.Controls.Add(this.chkMinimizeToTray);
        this.groupOptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.groupOptions.Location = new System.Drawing.Point(20, 310);
        this.groupOptions.Name = "groupOptions";
        this.groupOptions.Size = new System.Drawing.Size(560, 60);
        this.groupOptions.TabIndex = 4;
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
        this.groupLog.Location = new System.Drawing.Point(20, 380);
        this.groupLog.Name = "groupLog";
        this.groupLog.Size = new System.Drawing.Size(560, 200);
        this.groupLog.TabIndex = 5;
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
        this.panelBottom.Location = new System.Drawing.Point(0, 590);
        this.panelBottom.Name = "panelBottom";
        this.panelBottom.Size = new System.Drawing.Size(600, 40);
        this.panelBottom.TabIndex = 6;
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
        this.lblMethod.Size = new System.Drawing.Size(172, 15);
        this.lblMethod.TabIndex = 0;
        this.lblMethod.Text = "Method: Windows mouse_event";
        // 
        // notifyIcon
        // 
        this.notifyIcon.Text = "Always On - Mouse Simulator";
        this.notifyIcon.Visible = false;
        this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(600, 630);
        this.Controls.Add(this.panelBottom);
        this.Controls.Add(this.groupLog);
        this.Controls.Add(this.groupOptions);
        this.Controls.Add(this.groupSettings);
        this.Controls.Add(this.btnToggle);
        this.Controls.Add(this.panelStatus);
        this.Controls.Add(this.panelTop);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Always On - Mouse Simulator";
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.panelStatus.ResumeLayout(false);
        this.groupSettings.ResumeLayout(false);
        this.groupSettings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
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
    private System.Windows.Forms.Label lblMovementCount;
    private System.Windows.Forms.Button btnToggle;
    private System.Windows.Forms.GroupBox groupSettings;
    private System.Windows.Forms.NumericUpDown numInterval;
    private System.Windows.Forms.Label lblInterval;
    private System.Windows.Forms.Button btnTestMove;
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

