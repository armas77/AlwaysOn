# Always On - Mouse Simulator Version

A Windows desktop application that simulates subtle mouse movements to prevent your computer from appearing idle or away.

## 🌟 Features

- **Simulates mouse activity** - Prevents idle/away status
- **Configurable interval** - Set movement frequency (1-60 minutes)
- **Minimal displacement** - Moves 1 pixel right, then back left
- **Movement counter** - Track total movements performed
- **Test function** - Test a single movement manually
- **System tray integration** - Runs in the background
- **Activity logging** - Track all simulation events

## 🚀 How to Use

1. **Launch the application:**
   ```powershell
   dotnet run --project AlwaysOn.MouseSimulator.csproj
   ```
   Or run the compiled executable: `bin\Release\net9.0-windows\AlwaysOn.MouseSimulator.exe`

2. **Configure Interval:**
   - Set "Movement interval" to desired minutes (default: 1)
   - Minimum: 1 minute
   - Maximum: 60 minutes

3. **Start Simulation:**
   - Click the **"Start Simulation"** button
   - Status indicator turns green
   - Mouse will move at the specified interval

4. **Test Movement:**
   - Click **"Test Movement"** to execute a single movement
   - Useful for verifying behavior before starting

5. **Stop Simulation:**
   - Click the **"Stop Simulation"** button
   - Status indicator turns gray
   - Mouse simulation stops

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

This application uses the Windows User32 API:

```csharp
[DllImport("user32.dll")]
private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);
```

**Movement pattern:**
```csharp
// Move 1 pixel right
mouse_event(MOUSEEVENTF_MOVE, 1, 0, 0, 0);
Thread.Sleep(50ms);
// Move 1 pixel left (returns to original position)
mouse_event(MOUSEEVENTF_MOVE, -1, 0, 0, 0);
```

## ✅ Advantages

- ✅ **Simulates user presence** - Prevents "Away" status
- ✅ **Configurable** - Adjust interval as needed
- ✅ **Minimal impact** - Only 1 pixel displacement
- ✅ **Returns to origin** - Mouse ends where it started
- ✅ **Activity tracking** - Shows movement count
- ✅ **Test mode** - Try before enabling

## 📋 Use Cases

Perfect for:
- Maintaining "Available" status in Microsoft Teams
- Keeping Slack status as "Active"
- Preventing Skype from showing "Away"
- Time-tracking tools that monitor activity
- Remote work scenarios where presence matters
- Preventing screen lock during meetings (camera off)
- Maintaining VPN connections that rely on activity

## ⚙️ Configuration

### Movement Interval
- **Range:** 1-60 minutes
- **Default:** 1 minute
- **Recommendation:** 
  - Use 1-2 minutes for instant messaging apps
  - Use 5-10 minutes for general keep-awake
  - Use longer for minimal interference

### System Tray Options
- **Minimize to tray** - Checkbox in the Options group
- Right-click tray icon for quick access
- Double-click to restore window

### Activity Log
- Timestamps all movements
- Shows movement number
- Clear log button available
- Auto-scrolls to latest entry

## ⚠️ Important Considerations

### When Active
- May interfere with mouse usage during simulation
- Consider pausing during active work
- Movement occurs even if mouse is being used
- Some security software may detect this as automation

### Detection
- Advanced monitoring tools can detect the pattern
- Some IT policies may restrict automation tools
- Movement pattern is intentionally simple (detectable)

### Best Practices
- **Don't use to circumvent workplace policies**
- Stop simulation before gaming or precise work
- Use longer intervals to minimize interference
- Test movement first to verify behavior

## 🎨 User Interface

**Main Window Components:**
- **Title Bar** - Purple header with application name
- **Status Panel** - Shows current state and movement count
- **Toggle Button** - Large, prominent start/stop button
- **Settings Group** - Interval configuration and test button
- **Options Group** - System tray settings
- **Activity Log** - Scrollable log with timestamps
- **Info Bar** - Shows the method being used

**Colors:**
- 🟢 Green - Simulation is ACTIVE
- ⚪ Gray - Simulation is INACTIVE

## 🛡️ Safety Features

- Automatically stops simulation on application exit
- Visual status indicator always shows current state
- Movement counter tracks total movements
- Activity log provides audit trail
- Test function allows verification before enabling

## 🔍 Comparison with Power API Version

| Feature | Mouse Simulator | Power API |
|---------|----------------|-----------|
| Method | Mouse movement | Windows API |
| User interference | Possible | None |
| "Away" status prevention | ✅ Yes | ❌ No |
| Professional use | ⚠️ Limited | ✅ Recommended |
| Detection risk | Higher | Lower |
| Simplicity | More complex | Simpler |

**Recommendation:** Use Power API version unless you specifically need to prevent "Away" status in communication apps.

## 📝 Notes

- Application must be running for simulation to continue
- Closing the application stops all mouse simulation
- Works on Windows 10 and Windows 11
- Requires .NET 9.0 or later runtime
- Mouse cursor position is preserved (returns to origin)

## 🔍 Troubleshooting

### Mouse doesn't move
- Check if status shows "ACTIVE"
- Verify interval is reasonable (try 1 minute)
- Use "Test Movement" to verify functionality
- Check if mouse is physically connected

### Too much interference
- Increase the interval (5-10 minutes)
- Use Power API version instead
- Pause during active work

### Cannot build/run
- Ensure .NET 9.0 SDK is installed: `dotnet --version`
- Try cleaning: `dotnet clean`
- Rebuild: `dotnet build`

### Simulation stops unexpectedly
- Check Activity Log for errors
- Ensure application hasn't been minimized/closed
- Verify no Group Policy restrictions on automation

## 🎯 Alternative: Power API Version

If you don't need to prevent "Away" status, consider using the **AlwaysOn.PowerAPI** version instead:
- No mouse interference
- Official Windows API
- More professional
- Better for general use

See the main README for more details.

## 📄 License

© 2025 - Free to use and modify

---

**Part of the Always On project** - See main README for comparison with Power API version

