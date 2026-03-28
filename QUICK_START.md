# Quick Start Guide

Get up and running in 2 minutes!

## Which Application Should I Use?

### 🌟 Use **AlwaysOn.PowerAPI** if you want to:
- Keep computer awake during downloads or tasks
- Prevent sleep during presentations
- Maintain remote desktop connections
- Run long compilations or renders
- **General purpose keep-awake functionality**

### 🎯 Use **AlwaysOn.MouseSimulator** if you want to:
- Stay "Available" in Microsoft Teams/Slack
- Prevent "Away" status in communication apps
- Simulate active user presence
- Bypass activity-monitoring systems

---

## Installation & Running

### Option 1: Build and Run (Recommended)

1. Open PowerShell in the `AllwaysOn` directory

2. **For Power API version:**
   ```powershell
   dotnet run --project AlwaysOn.PowerAPI/AlwaysOn.PowerAPI.csproj
   ```

3. **For Mouse Simulator version:**
   ```powershell
   dotnet run --project AlwaysOn.MouseSimulator/AlwaysOn.MouseSimulator.csproj
   ```

### Option 2: Build Once, Run Executable

1. **Build in Release mode:**
   ```powershell
   # Power API
   dotnet build AlwaysOn.PowerAPI/AlwaysOn.PowerAPI.csproj -c Release
   
   # Mouse Simulator
   dotnet build AlwaysOn.MouseSimulator/AlwaysOn.MouseSimulator.csproj -c Release
   ```

2. **Run the executable:**
   - Power API: `AlwaysOn.PowerAPI\bin\Release\net9.0-windows\AlwaysOn.PowerAPI.exe`
   - Mouse Simulator: `AlwaysOn.MouseSimulator\bin\Release\net9.0-windows\AlwaysOn.MouseSimulator.exe`

3. **Create desktop shortcut:**
   - Right-click the .exe file
   - Send to → Desktop (create shortcut)

---

## Basic Usage

### AlwaysOn.PowerAPI

```
1. Launch application
2. Click "Enable Keep Awake" ← That's it!
3. Your computer will stay awake
4. Click "Disable Keep Awake" when done
```

**Tip:** Enable "Minimize to system tray" and minimize to background.

### AlwaysOn.MouseSimulator

```
1. Launch application
2. Set interval (default 1 minute is good)
3. Click "Start Simulation" ← That's it!
4. Mouse moves automatically every X minutes
5. Click "Stop Simulation" when done
```

**Tip:** Use "Test Movement" button first to see how it works.

---

## Common Scenarios

### Scenario 1: Working from Home - Teams Status

**Problem:** Teams shows me as "Away" after 5 minutes  
**Solution:** Use **MouseSimulator**  
**Settings:** Interval = 4 minutes

```powershell
dotnet run --project AlwaysOn.MouseSimulator/AlwaysOn.MouseSimulator.csproj
```

### Scenario 2: Downloading Large Files

**Problem:** Computer goes to sleep during downloads  
**Solution:** Use **PowerAPI**  
**Settings:** Just enable it

```powershell
dotnet run --project AlwaysOn.PowerAPI/AlwaysOn.PowerAPI.csproj
```

### Scenario 3: Presentation or Demo

**Problem:** Screen goes black during presentation  
**Solution:** Use **PowerAPI**  
**Settings:** Enable before presentation starts

### Scenario 4: Long Running Build/Compilation

**Problem:** Computer sleeps during overnight build  
**Solution:** Use **PowerAPI**  
**Settings:** Enable and minimize to tray

---

## Troubleshooting

### "dotnet command not found"
**Fix:** Install .NET 9.0 SDK from https://dotnet.microsoft.com/download

### "Build failed"
**Fix:** 
```powershell
dotnet clean
dotnet restore
dotnet build
```

### "Application doesn't prevent sleep"
**Fix:** 
- Verify status shows "ACTIVE" (green)
- Check no Group Policy restrictions
- Try running as Administrator

### "Mouse simulation interferes with work"
**Fix:**
- Increase interval to 10-15 minutes
- OR switch to PowerAPI version

---

## Quick Reference

### PowerShell Commands

```powershell
# Navigate to project
cd AllwaysOn

# Build both
dotnet build

# Build release
dotnet build -c Release

# Run Power API
dotnet run --project AlwaysOn.PowerAPI/AlwaysOn.PowerAPI.csproj

# Run Mouse Simulator
dotnet run --project AlwaysOn.MouseSimulator/AlwaysOn.MouseSimulator.csproj

# Clean builds
dotnet clean
```

### Keyboard Shortcuts (in application)

Both applications support:
- **Minimize:** Standard Windows minimize
- **Close:** Closes to tray (if enabled) or exits
- **Restore from tray:** Double-click tray icon

---

## Tips & Best Practices

### ✅ DO:
- ✅ Stop/disable when not needed (save energy)
- ✅ Use PowerAPI for general purposes
- ✅ Use MouseSimulator specifically for status presence
- ✅ Minimize to tray for background operation
- ✅ Check activity logs to verify operation

### ❌ DON'T:
- ❌ Leave running 24/7 unnecessarily
- ❌ Use to circumvent workplace policies
- ❌ Run both applications simultaneously (choose one)
- ❌ Forget to disable after use

---

## System Requirements

- **OS:** Windows 10 or Windows 11
- **Framework:** .NET 9.0 SDK/Runtime
- **RAM:** < 50 MB per application
- **Disk:** < 10 MB per application
- **CPU:** Negligible usage

---

## Need More Help?

1. Read the detailed [README.md](README.md)
2. Check individual project READMEs:
   - [AlwaysOn.PowerAPI/README.md](AlwaysOn.PowerAPI/README.md)
   - [AlwaysOn.MouseSimulator/README.md](AlwaysOn.MouseSimulator/README.md)

---

## Quick Decision Matrix

| Your Need | Use This | Why |
|-----------|----------|-----|
| Prevent sleep | PowerAPI | Official API, reliable |
| Prevent "Away" status | MouseSimulator | Simulates presence |
| Long downloads | PowerAPI | No interference |
| Teams/Slack status | MouseSimulator | Simulates activity |
| Presentation | PowerAPI | Professional solution |
| Gaming breaks | MouseSimulator | Prevents idle kick |
| Development work | PowerAPI | Recommended |
| Remote work presence | MouseSimulator | Status monitoring |

---

**Ready to start?** Pick your application and run one of the commands above! 🚀

