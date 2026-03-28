# Always On - Power API Version

A Windows desktop application that uses the official Windows `SetThreadExecutionState` API to prevent your computer from going to sleep.

## 🌟 Features

- **Prevents system sleep** - Keeps your computer awake indefinitely
- **Prevents display sleep** - Keeps your monitor on
- **System tray integration** - Runs in the background
- **Activity logging** - Track when keep-awake was enabled/disabled
- **Clean and reliable** - Uses official Windows APIs
- **No interference** - Doesn't affect mouse or keyboard input

## 🚀 How to Use

1. **Launch the application:**
   ```powershell
   dotnet run --project AlwaysOn.PowerAPI.csproj
   ```
   Or run the compiled executable: `bin\Release\net9.0-windows\AlwaysOn.PowerAPI.exe`

2. **Enable Keep Awake:**
   - Click the **"Enable Keep Awake"** button
   - Status indicator turns green
   - System and display will stay on

3. **Disable Keep Awake:**
   - Click the **"Disable Keep Awake"** button
   - Status indicator turns gray
   - Normal power management restored

4. **Minimize to Tray:**
   - Check "Minimize to system tray when closed"
   - Minimize or close the window
   - Double-click tray icon to restore

## 🔧 Building

### Prerequisites
- Windows 10/11
- .NET 9.0 SDK

### Build Commands

```powershell
# Debug build
dotnet build

# Release build
dotnet build -c Release

# Run
dotnet run
```

## 💻 Technical Implementation

This application uses the Windows Kernel32 API:

```csharp
[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
private static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags);
```

**Flags used:**
- `ES_CONTINUOUS` - Informs the system that the state should be continuous
- `ES_DISPLAY_REQUIRED` - Forces the display to be on
- `ES_SYSTEM_REQUIRED` - Forces the system to be in the working state

## ✅ Advantages

- ✅ **Official Windows API** - Supported by Microsoft
- ✅ **No side effects** - Doesn't interfere with user input
- ✅ **Reliable** - Consistent behavior across Windows versions
- ✅ **Efficient** - Minimal resource usage
- ✅ **Safe** - Automatically restores power settings on exit
- ✅ **Professional** - Used in enterprise applications

## 📋 Use Cases

Perfect for:
- Presentations and demos
- Long-running downloads or transfers
- Remote desktop sessions
- Development builds and compilations
- Video rendering or processing
- Keeping development environments active
- Preventing VPN disconnections

## ⚙️ Configuration

### System Tray Options
- **Minimize to tray** - Checkbox in the Options group
- Right-click tray icon for quick access
- Double-click to restore window

### Activity Log
- Timestamps all enable/disable actions
- Clear log button available
- Auto-scrolls to latest entry

## 🛡️ Safety Features

- Automatically disables keep-awake on application exit
- Visual status indicator always shows current state
- Activity log provides audit trail
- No background persistence after closing

## ⚠️ Limitations

This application **cannot** prevent:
- Manual sleep (pressing sleep button)
- Closing laptop lid (depends on power settings)
- Hard shutdown or restart
- Group Policy enforced sleep settings

## 🎨 User Interface

**Main Window Components:**
- **Title Bar** - Blue header with application name
- **Status Panel** - Shows current state (Active/Inactive)
- **Toggle Button** - Large, prominent enable/disable button
- **Options Group** - System tray settings
- **Activity Log** - Scrollable log with timestamps
- **Info Bar** - Shows the method being used

**Colors:**
- 🟢 Green - Keep awake is ACTIVE
- ⚪ Gray - Keep awake is INACTIVE

## 📝 Notes

- Application must be running for keep-awake to remain active
- Closing the application restores normal power management
- Works on Windows 10 and Windows 11
- Requires .NET 9.0 or later runtime

## 🔍 Troubleshooting

### Application doesn't prevent sleep
- Ensure the status shows "ACTIVE"
- Check Windows Event Viewer for power events
- Verify no Group Policy restrictions

### Cannot build/run
- Ensure .NET 9.0 SDK is installed: `dotnet --version`
- Try cleaning: `dotnet clean`
- Rebuild: `dotnet build`

### Tray icon doesn't appear
- Uncheck "Minimize to system tray"
- Restart the application
- Check Windows 11 tray overflow settings

## 📄 License

© 2025 - Free to use and modify

---

**Part of the Always On project** - See main README for comparison with Mouse Simulator version

