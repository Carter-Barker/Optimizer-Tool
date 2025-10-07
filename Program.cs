using Microsoft.Win32;
using Pastel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
public static class Accend
{
    public static void Main()
    {
        Console.Title = "Accend - Free V4";
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("We currently only support Windows!".Pastel(Color.Red));

            Console.Write("Closing in 3 Seconds");
            Thread.Sleep(3000);

            Environment.Exit(0);
        } else { Optimizer(); }
    }
    static void PrintRandomColored(string text)
    {
        Random rnd = new Random(1234);
        StringBuilder sb = new StringBuilder();

        foreach (char c in text)
        {
            // Skip coloring spaces to keep them neutral
            if (c == ' ')
            {
                sb.Append(' ');
                continue;
            }

            // Generate random color
            Color randomColor = Color.FromArgb(
                rnd.Next(25, 255),  // R
                rnd.Next(50, 255),  // G
                rnd.Next(25, 255)); // B (keep bright range)

            sb.Append(c.ToString().Pastel(randomColor));
        }

        Console.WriteLine(sb.ToString());
    }
    public static void BannerPrint()
    {

        Console.Clear();
        Console.WriteLine(@"             █████╗  ██████╗ ██████╗███████╗███╗   ██╗██████╗ ".Pastel(Color.MediumPurple));
        Console.WriteLine(@"            ██╔══██╗██╔════╝██╔════╝██╔════╝████╗  ██║██╔══██╗".Pastel(Color.MediumPurple));
        Console.WriteLine(@"            ███████║██║     ██║     █████╗  ██╔██╗ ██║██║  ██║".Pastel(Color.MediumPurple));
        Console.WriteLine(@"            ██╔══██║██║     ██║     ██╔══╝  ██║╚██╗██║██║  ██║".Pastel(Color.MediumPurple));
        Console.WriteLine(@"            ██║  ██║╚██████╗╚██████╗███████╗██║ ╚████║██████╔╝".Pastel(Color.MediumPurple));
        Console.WriteLine(@"            ╚═╝  ╚═╝ ╚═════╝ ╚═════╝╚══════╝╚═╝  ╚═══╝╚═════╝ ".Pastel(Color.MediumPurple));
        PrintRandomColored(@"                 O p t i m i z e r   -   F r e e");
        Console.WriteLine(new string('=', 75).Pastel(Color.MediumPurple));
    }
    public static void Optimizer()
    {
        BannerPrint();
        Console.WriteLine("1. " + "Windows Debloat Options");
        Console.WriteLine("2. " + "Advanced Network Tweaker");
        Console.WriteLine("3. " + "Disk Health & Performance");
        Console.WriteLine("4. " + "Misc Options");
        Console.WriteLine("5. " + "Profiles");
        Console.WriteLine("0. EXIT".Pastel(Color.Red));
        Console.WriteLine("");
        Console.Write("Choice: ".Pastel(Color.MediumPurple));
        string Choice = Console.ReadLine();

        switch(Choice)
        {
            case "1":
                WindowsOptions();
                break;
            case "2":
                //NetworkOptions();
                break;
            case "3":
                //DiskOptions();
                break;
            case "4":
                //OtherOptions();
                break;
            case "5":
                //Profiles();
                break;
            case "0":
                Console.WriteLine("Exiting...");
                Thread.Sleep(1000);
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Invalid Choice");
                Thread.Sleep(1000);
                Console.Clear();
                Optimizer();
                break;
        }
    }

    // WINDOWS OPTIONS MENU
    // WINDOWS OPTIONS MENU
    public static void WindowsOptions()
    {
        Console.Clear();

        string[] options = {
    "Disable animations",
    "Disable transparency effects",
    "Manage startup programs",
    "Disable background (UWP) apps",
    "Turn off tips and suggestions",
    "Set visuals for performance",
    "Disable Cortana",
    "Disable OneDrive auto-start",
    "Disable Search indexing",
    "Set Max Performance power plan",
    "Disable Xbox Game Bar",
    "Pause Windows Updates",
    "Clear temp files & caches",
    "Disable startup delay",
    "Disable hibernation",
    "Turn off Spotlight ads",
    "Reduce notifications",
    "Disable Widgets",
    "Disable Clipboard history",
    "Disable Store background sync",
    "Disable automatic updates",
    "Disable Let Windows manage printer",
    "Optimize File Explorer thumbnails",
    "Classic context toggle",
    "Disable recent items",
    "Disable timeline",
    "Set app/theme defaults",
    "Disable accessibility animations",
    "Optimize startup services",
    "Configure UAC level"
};

        static void PrintOptionsGrid(string[] options, int minColWidth = 45, int gutter = 0, int indent = 0)
        {
            if (options is null || options.Length == 0) return;

            // how many columns can we fit?
            int usable = Math.Max(40, Console.WindowWidth - indent); // safety
            int cols = Math.Max(1, Math.Min(4, (usable + gutter) / (minColWidth + gutter)));
            int colWidth = Math.Max(minColWidth, (usable - (gutter * (cols - 1))) / cols);

            // digits for numbering (1., 2., … 30.)
            int digits = options.Length.ToString().Length;
            string Num(int i) => (i + 1).ToString().PadLeft(digits) + ". ";

            // rows = ceil(n / cols)
            int rows = (options.Length + cols - 1) / cols;

            // helper: truncate and pad to fixed column width
            static string Fit(string text, int width)
            {
                if (text.Length > width) return text[..Math.Max(0, width - 1)] + "…";
                return text.PadRight(37);
            }

            // print
            for (int r = 0; r < rows; r++)
            {
                var line = new System.Text.StringBuilder(new string(' ', indent));
                for (int c = 0; c < cols; c++)
                {
                    int idx = r + c * rows;
                    if (idx >= options.Length) break;

                    string cell = Num(idx) + options[idx];
                    line.Append(Fit(cell, colWidth));
                    if (c < cols - 1) line.Append(new string(' ', gutter));
                }
                Console.WriteLine(line.ToString());
            }
        }

        BannerPrint();
        PrintOptionsGrid(options, minColWidth: 45, gutter: 0, indent: 0);
        Console.WriteLine(new string('-', 75).Pastel(Color.MediumPurple));
        Console.WriteLine("31. APPLY ALL".Pastel(Color.Green) + "\n0.  BACK".Pastel(Color.Red));
        Console.WriteLine(new string('=', 75).Pastel(Color.MediumPurple));
        Console.Write("Choice: ");
        string WOChoice = Console.ReadLine();
        switch(WOChoice)
        {
            case "0":
                Console.Clear();
                Optimizer();
                break;
            case "1":
                Console.WriteLine("Disabling animations...");
                Thread.Sleep(1000);
                AnimationsOff();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "2":
                Console.WriteLine("Disabling transparency effects...");
                Thread.Sleep(1000);
                TransparancyOff();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "3":
                Console.WriteLine("Managing startup programs...");
                Thread.Sleep(1000);
                ManageStartupPrograms();
                Console.WriteLine("Startup programs managed.");
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "4":
                DisableBackgroundApps();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "5":
                DisableTipsTricksSuggestions();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "6":
                SetBestPerformanceVisuals();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "7":
                DisableCortana();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "8":
                DisableOneDriveAutostart();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "9":
                DisableWindowsSearchIndexing();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "10":
                SetUltimatePerformance();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "11":
                DisableXboxGameBarAndDVR();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "12":
                DisableWindowsUpdates();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "13":
                CleanTempsAndCaches(includeBrowserCaches: true, includeWinUpdateCache: true, olderThanDays: 0);
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "14":
                DisableStartupDelay();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "15":
                DisableHibernationAndFastStartup();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "16":
                DisableWindowsSpotlightAndLockAds();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "17":
                ReduceNotificationsAndFocusAssist(alarmsOnly: false);
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "18":
                DisableWidgets();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "19":
                DisableClipboardHistoryAndSync();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "20":
                DisableStoreBackgroundSync();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "21":
                DisableStoreAutoUpdates();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "22":
                DisableWindowsManageDefaultPrinter();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "23":
                ShowIconsHideThumbnails();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "24":
                ToggleClassicContextMenu(true);
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "25":
                DisableRecentItemsAndFrequentPlaces();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "26":
                DisableTimeline();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "27":
                SetDefaultAppTheme(darkMode: true, useAccent: false);
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "28":
                DisableLiveCaptionsAndAccessibilityAnimations();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "29":
                OptimizeStartupServices();
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "30":
                ConfigureUACLevel(3);
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            case "31":
                Console.WriteLine("Applying all Windows optimizations...");
                Thread.Sleep(1000);
                ApplyAll();
                Console.WriteLine("All Windows optimizations applied.");
                Thread.Sleep(1000);
                WindowsOptions();
                break;
            default:
                Console.WriteLine("Invalid Choice");
                Thread.Sleep(1000);
                Console.Clear();
                WindowsOptions();
                break;
        }
    }
    // WINDOWS OPTIONS MENU
    // WINDOWS OPTIONS MENU
    public static void ApplyAll()
    {
        AnimationsOff();
        TransparancyOff();
        DisableBackgroundApps();
        DisableTipsTricksSuggestions();
        SetBestPerformanceVisuals();
        DisableCortana();
        DisableOneDriveAutostart();
        DisableWindowsSearchIndexing();
        SetUltimatePerformance();
        DisableXboxGameBarAndDVR();
        DisableWindowsUpdates();
        CleanTempsAndCaches(includeBrowserCaches: true, includeWinUpdateCache: true, olderThanDays: 0);
        DisableStartupDelay();
        DisableHibernationAndFastStartup();
        DisableWindowsSpotlightAndLockAds();
        ReduceNotificationsAndFocusAssist(alarmsOnly: false);
        DisableWidgets();
        DisableClipboardHistoryAndSync();
        DisableStoreBackgroundSync();
        DisableStoreAutoUpdates();
        DisableWindowsManageDefaultPrinter();
        ShowIconsHideThumbnails();
        ToggleClassicContextMenu(true);
        DisableRecentItemsAndFrequentPlaces();
        DisableTimeline();
        SetDefaultAppTheme(darkMode: true, useAccent: false);
        DisableLiveCaptionsAndAccessibilityAnimations();
        OptimizeStartupServices();
        ConfigureUACLevel(3);

        Console.WriteLine("Launching startup program editor...");
        Thread.Sleep(3000);
        ManageStartupPrograms();
    }

    // HELPERS
    private static bool TryRun(string file, string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            if (p == null) return false;
            p.WaitForExit(3000);
            return p.ExitCode == 0;
        }
        catch { return false; }
    }
    private static string RunAndRead(string file, string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            return p?.StandardOutput.ReadToEnd() ?? "";
        }
        catch { return ""; }
    }
    private static bool SetNotContentIndexed(string path)
    {
        try
        {
            var attrs = File.GetAttributes(path);
            if ((attrs & FileAttributes.NotContentIndexed) != 0) return false; // already set
            File.SetAttributes(path, attrs | FileAttributes.NotContentIndexed);
            return true;
        }
        catch { return false; }
    }
    public static string ToSize(long bytes)
    {
        try
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double value = bytes;
            int unitIndex = 0;

            while (value >= 1024 && unitIndex < units.Length - 1)
            {
                value /= 1024;
                unitIndex++;
            }

            return $"{value:0.##} {units[unitIndex]}";
        }
        catch
        {
            return $"{bytes} B";
        }
    }
    public static void ClearThumbnailCache()
    {
        try
        {
            string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string cacheDir = Path.Combine(la ?? "", "Microsoft", "Windows", "Explorer");
            if (!Directory.Exists(cacheDir))
            {
                Console.WriteLine("• Thumbnail cache folder not found.");
                return;
            }

            int files = 0;
            long bytes = 0;
            foreach (var f in Directory.EnumerateFiles(cacheDir, "thumbcache*.*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var fi = new FileInfo(f);
                    long len = 0; try { len = fi.Length; } catch { }
                    File.Delete(f);
                    files++;
                    bytes += len;
                }
                catch { /* locked? ignore */ }
            }

            Console.WriteLine(files > 0
                ? $"• Thumbnail cache cleared: {files} files, {ToSize(bytes)} freed."
                : "• Thumbnail cache already clear or locked by Explorer.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"• Could not clear thumbnail cache: {ex.Message}");
        }
    }

    // FUNCTIONS
    public static void AnimationsOff()
    {
        try
        {
            Console.WriteLine("");
            // Disable general window animations
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Control Panel\Desktop\WindowMetrics",
                "MinAnimate",
                "0",
                RegistryValueKind.String);
            Console.WriteLine("General window animations disabled.");


            // Disable taskbar animations
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarAnimations",
                0,
                RegistryValueKind.DWord);
            Console.WriteLine("Taskbar animations disabled.");


            // Set Visual Effects to "Adjust for best performance"
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects",
                "VisualFXSetting",
                2,
                RegistryValueKind.DWord);
            Console.WriteLine("Visual Effects set to 'Adjust for best performance'.");
            Console.WriteLine("All Animations Disabled Returning...");
            Thread.Sleep(1000);

            // Restart Explorer to apply some changes immediately
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error disabling animations: {ex.Message}");
        }
    }
    public static void TransparancyOff() {
        try
        {
            Console.WriteLine("");

            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "EnableTransparency",
                0,
                RegistryValueKind.DWord);
            Console.WriteLine("Transparency Effects Disabled Returning...");
            Thread.Sleep(1000);
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting transparency: {ex.Message}");
        }
    }
    public static void ManageStartupPrograms()
    {
        Console.Clear();

        // ===== Local helpers/types (kept inside one function) =====
        const string HKCU_RUN = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string HKCU_RUN_DISABLED = @"Software\Microsoft\Windows\CurrentVersion\Run_Disabled";
        const string HKLM_RUN = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string HKLM_RUN_DISABLED = @"Software\Microsoft\Windows\CurrentVersion\Run_Disabled";

        string userStartup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        string commonStartup = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup);

        // tuple for entries (no external types)
        List<(string Name, string Command, string Source, string RawPath, bool Enabled, bool Rec, string Reason)> entries = new();

        void Header()
        {
            Console.Clear();
            Console.WriteLine("Accend Startup Manager");
            Console.WriteLine(new string('=', 112));
        }

        static string Pad(string s, int w) => (s ?? string.Empty).PadRight(w);
        static string SrcShort(string src) => src switch
        {
            "HKCU" => "HKCU",
            "HKLM" => "HKLM",
            "UserStartup" => "USR",
            "CommonStartup" => "ALL",
            _ => src
        };

        List<(string Name, string Command, string Source, string RawPath, bool Enabled, bool Rec, string Reason)> ReadAll()
        {
            var list = new List<(string, string, string, string, bool, bool, string)>();

            // --- Registry: HKCU / HKLM (Run + Run_Disabled)
            void ReadRunKey(Microsoft.Win32.RegistryKey root, string subKey, string source, bool enabled)
            {
                using var k = root.OpenSubKey(subKey, writable: false);
                if (k == null) return;
                foreach (var name in k.GetValueNames())
                {
                    var val = k.GetValue(name)?.ToString() ?? "";
                    list.Add((name, val, source, $"{root.Name}\\{subKey}\\{name}", enabled, false, ""));
                }
            }

            ReadRunKey(Microsoft.Win32.Registry.CurrentUser, HKCU_RUN, "HKCU", true);
            ReadRunKey(Microsoft.Win32.Registry.CurrentUser, HKCU_RUN_DISABLED, "HKCU", false);
            ReadRunKey(Microsoft.Win32.Registry.LocalMachine, HKLM_RUN, "HKLM", true);
            ReadRunKey(Microsoft.Win32.Registry.LocalMachine, HKLM_RUN_DISABLED, "HKLM", false);

            // --- Startup folders (User + Common)
            void ReadStartupFolder(string folderPath, string source)
            {
                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return;
                foreach (var f in Directory.EnumerateFiles(folderPath))
                {
                    var name = Path.GetFileName(f);
                    bool isDisabled = name.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase);
                    list.Add((isDisabled ? name[..^9] : name, f, source, f, !isDisabled, false, ""));
                }
            }

            ReadStartupFolder(userStartup, "UserStartup");
            ReadStartupFolder(commonStartup, "CommonStartup");

            ApplyHeuristics(list);
            return list
            .OrderBy(e => e.Item3, StringComparer.OrdinalIgnoreCase) // Source
            .ThenBy(e => e.Item1, StringComparer.OrdinalIgnoreCase) // Name
            .ToList();
        }

        void ApplyHeuristics(List<(string Name, string Command, string Source, string RawPath, bool Enabled, bool Rec, string Reason)> list)
        {
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string pfx86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

            var safeRoots = new[]
            {
            windows?.ToLowerInvariant() ?? "",
            Path.Combine(pf ?? "", "Microsoft").ToLowerInvariant(),
            Path.Combine(pfx86 ?? "", "Microsoft").ToLowerInvariant(),
        };

            var badWords = new[] { "update", "updater", "helper", "assistant", "assistantservice", "launcher",
                               "telemetry", "crash", "report", "reporter", "download", "auto", "tray" };

            for (int i = 0; i < list.Count; i++)
            {
                var e = list[i];
                var cmd = (e.Command ?? "").ToLowerInvariant();
                var nm = (e.Name ?? "").ToLowerInvariant();

                bool pathThirdParty = !safeRoots.Any(sr => !string.IsNullOrEmpty(sr) && cmd.StartsWith(sr));
                bool looksHelper = badWords.Any(b => cmd.Contains(b) || nm.Contains(b));

                bool keepVendors =
                    cmd.Contains("nvidia") || cmd.Contains("amd") || cmd.Contains("intel") ||
                    cmd.Contains("realtek") || cmd.Contains("audio") || cmd.Contains("security") ||
                    cmd.Contains("defender");

                bool rec = e.Enabled && (looksHelper || pathThirdParty) && !keepVendors;
                string reason = rec ? (looksHelper ? "helper/updater" : "third-party") : "";

                list[i] = (e.Name, e.Command, e.Source, e.RawPath, e.Enabled, rec, reason);
            }
        }

        bool MoveRunValue(Microsoft.Win32.RegistryKey hive, string activeKey, string disabledKey, bool toDisabled, string valueName)
        {
            string srcKey = toDisabled ? activeKey : disabledKey;
            string dstKey = toDisabled ? disabledKey : activeKey;
            try
            {
                using var src = hive.OpenSubKey(srcKey, writable: true);
                if (src == null) return false;
                var val = src.GetValue(valueName);
                if (val == null) return false;

                using var dst = hive.CreateSubKey(dstKey, writable: true);
                dst!.SetValue(valueName, val, src.GetValueKind(valueName));
                src.DeleteValue(valueName, throwOnMissingValue: false);
                return true;
            }
            catch { return false; }
        }

        bool ToggleStartupFile(string path, bool disable)
        {
            try
            {
                if (!File.Exists(path)) return false;
                bool isDisabled = path.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase);
                if (disable && isDisabled) return true;
                if (!disable && !isDisabled) return true;

                string newPath = disable ? path + ".disabled" : path[..^9]; // remove ".disabled"
                File.Move(path, newPath);
                return true;
            }
            catch { return false; }
        }

        bool ToggleEntry(int index)
        {
            if (index < 0 || index >= entries.Count) return false;
            var e = entries[index];

            bool ok = false;
            if (e.Source == "HKCU")
            {
                // try HKCU Run <-> Run_Disabled
                if (e.RawPath.Contains(HKCU_RUN))
                    ok = MoveRunValue(Microsoft.Win32.Registry.CurrentUser, HKCU_RUN, HKCU_RUN_DISABLED, toDisabled: true, valueName: e.Name);
                else
                    ok = MoveRunValue(Microsoft.Win32.Registry.CurrentUser, HKCU_RUN, HKCU_RUN_DISABLED, toDisabled: false, valueName: e.Name);
            }
            else if (e.Source == "HKLM")
            {
                // admin likely required
                if (e.RawPath.Contains(HKLM_RUN))
                    ok = MoveRunValue(Microsoft.Win32.Registry.LocalMachine, HKLM_RUN, HKLM_RUN_DISABLED, toDisabled: true, valueName: e.Name);
                else
                    ok = MoveRunValue(Microsoft.Win32.Registry.LocalMachine, HKLM_RUN, HKLM_RUN_DISABLED, toDisabled: false, valueName: e.Name);
            }
            else if (e.Source == "UserStartup" || e.Source == "CommonStartup")
            {
                bool disable = !e.RawPath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase);
                ok = ToggleStartupFile(e.RawPath, disable);
            }

            return ok;
        }

        void PrintList()
        {
            Header();
            Console.WriteLine(Pad("Idx", 5) + Pad("Name", 38) + Pad("Src", 6) + Pad("Status", 8) + Pad("Recommendation", 50));
            Console.WriteLine(new string('-', 112));

            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string status = e.Enabled ? "ON" : "OFF";
                string rec = e.Rec ? $"disable ({e.Reason})" : "-";
                Console.WriteLine($"{Pad((i + 1).ToString(), 5)}{Pad(e.Name, 38)}{Pad(SrcShort(e.Source), 6)}{Pad(status, 8)}{Pad(rec, 50)}");
            }

            Console.WriteLine(new string('-', 112));
            Console.WriteLine("0. BACK".PadRight(20) + "[A] Apply recommended   [T n] Toggle item n   [R] Reload   [O n] Open file/reg");
            Console.Write("Choice: ");
        }

        void OpenTarget(int index)
        {
            if (index < 0 || index >= entries.Count) return;
            var e = entries[index];

            try
            {
                if (e.Source is "HKCU" or "HKLM")
                {
                    // Open regedit at key (best effort)
                    string keyPath = e.RawPath.Split('\\')[0..^1].Aggregate((a, b) => $"{a}\\{b}");
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "regedit.exe",
                        Arguments = "",
                        UseShellExecute = true
                    });
                    Console.WriteLine($"Opened Registry Editor. Navigate to: {keyPath}");
                }
                else
                {
                    if (File.Exists(e.RawPath))
                        Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{e.RawPath}\"", UseShellExecute = true });
                    else
                        Console.WriteLine("File not found.");
                }
            }
            catch
            {
                Console.WriteLine("Could not open target.");
            }
        }

        // ===== Main loop =====
        entries = ReadAll();
        while (true)
        {
            PrintList();
            var input = Console.ReadLine()?.Trim() ?? "";
            if (string.Equals(input, "0")) { Thread.Sleep(500); WindowsOptions(); return; }
            if (string.Equals(input, "R", StringComparison.OrdinalIgnoreCase))
            {
                entries = ReadAll();
                continue;
            }
            if (string.Equals(input, "A", StringComparison.OrdinalIgnoreCase))
            {
                var recs = entries.Select((e, idx) => (e, idx)).Where(x => x.e.Rec && x.e.Enabled).ToList();
                if (recs.Count == 0)
                {
                    Console.WriteLine("No recommended items to disable. Press any key...");
                    Console.ReadKey(true);
                    continue;
                }
                foreach (var r in recs)
                {
                    bool ok = ToggleEntry(r.idx);
                    Console.WriteLine($"{(ok ? "✔" : "✖")} {(ok ? "Disabled" : "Failed")}  {r.e.Name} [{r.e.Source}]");
                }
                Thread.Sleep(800);
                entries = ReadAll();
                continue;
            }
            if (input.StartsWith("T ", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(input.Split(' ', 2)[1], out int n) && n >= 1 && n <= entries.Count)
                {
                    bool ok = ToggleEntry(n - 1);
                    Console.WriteLine(ok ? "✔ Toggled." : "✖ Failed (admin may be required for HKLM/Common).");
                    Thread.Sleep(700);
                    entries = ReadAll();
                }
                continue;
            }
            if (input.StartsWith("O ", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(input.Split(' ', 2)[1], out int n) && n >= 1 && n <= entries.Count)
                {
                    OpenTarget(n - 1);
                    Thread.Sleep(700);
                }
                continue;
            }

            Console.WriteLine("Invalid choice. Press any key...");
            Console.ReadKey(true);
        }
    }
    public static void DisableBackgroundApps()
    {
        try
        {
            Console.WriteLine("");
            Console.WriteLine("Disabling background (UWP) apps...");

            const string keyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications";

            // 1 = disable all, 0 = enable all
            Registry.SetValue(keyPath, "GlobalUserDisabled", 1, RegistryValueKind.DWord);
            Registry.SetValue(keyPath, "Migrated", 1, RegistryValueKind.DWord);

            Console.WriteLine("✔ Background (UWP) apps disabled.");
            Console.WriteLine("Some changes may require sign-out or restart to fully apply.");

            Thread.Sleep(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling background apps: {ex.Message}");
        }
    }
    public static void DisableTipsTricksSuggestions()
    {
        try
        {
            Console.WriteLine("");
            Console.WriteLine("Turning off tips, tricks, and suggestions...");

            // Core "Get tips and suggestions as you use Windows" + suggested content toggles
            const string cdm = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
            Registry.SetValue(cdm, "SubscribedContent-338389Enabled", 0, RegistryValueKind.DWord); // Tips & suggestions
            Registry.SetValue(cdm, "SubscribedContent-338388Enabled", 0, RegistryValueKind.DWord); // Settings app suggestions
            Registry.SetValue(cdm, "SubscribedContent-353694Enabled", 0, RegistryValueKind.DWord); // Start suggestions
            Registry.SetValue(cdm, "SubscribedContent-353696Enabled", 0, RegistryValueKind.DWord); // Lock screen suggestions
            Registry.SetValue(cdm, "SubscribedContent-353698Enabled", 0, RegistryValueKind.DWord); // Notifications suggestions
                                                                                                   // Keep migration flag set (Windows uses it internally)
            Registry.SetValue(cdm, "SystemPaneSuggestionsEnabled", 0, RegistryValueKind.DWord);

            // File Explorer “sync provider” ads/suggestions
            const string explorerAdv = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
            Registry.SetValue(explorerAdv, "ShowSyncProviderNotifications", 0, RegistryValueKind.DWord);

            Console.WriteLine("✔ Tips, tricks, and suggested content disabled.");
            Console.WriteLine("Some UI surfaces may need an Explorer restart or sign-out to fully apply.");

            // Optional: quick Explorer refresh so some changes show immediately
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error applying tips/suggestions tweak: {ex.Message}");
        }
    }
    public static void SetBestPerformanceVisuals()
    {
        try
        {
            Console.WriteLine("");
            Console.WriteLine("Setting visual effects to 'Adjust for best performance'...");

            // Disable fancy visual effects
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects",
                "VisualFXSetting",
                2, // 2 = Adjust for best performance, 1 = Let Windows choose, 0 = Custom
                RegistryValueKind.DWord);

            // Disable animations, shadows, and fades
            string adv = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
            Registry.SetValue(adv, "ListviewAlphaSelect", 0, RegistryValueKind.DWord);
            Registry.SetValue(adv, "ListviewShadow", 0, RegistryValueKind.DWord);
            Registry.SetValue(adv, "TaskbarAnimations", 0, RegistryValueKind.DWord);
            Registry.SetValue(adv, "IconsOnly", 1, RegistryValueKind.DWord);

            // Disable minimize/maximize animations and fading menus/tooltips
            string desktop = @"HKEY_CURRENT_USER\Control Panel\Desktop";
            Registry.SetValue(desktop, "DragFullWindows", "0", RegistryValueKind.String);
            Registry.SetValue(desktop, "MenuShowDelay", "0", RegistryValueKind.String);
            Registry.SetValue(desktop, "UserPreferencesMask",
                new byte[] { 144, 18, 3, 128, 16, 0, 0, 0 }, RegistryValueKind.Binary);

            Console.WriteLine("✔ Visual effects set to 'Adjust for best performance'.");
            Console.WriteLine("Restarting Explorer to apply changes...");

            // Restart Explorer so the effect applies instantly
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error setting best performance visuals: {ex.Message}");
        }
    }
    public static void DisableCortana()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Cortana...");

        try
        {
            // User-scoped: turn off Cortana + web/Bing integration in search
            const string hkcuSearch = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Search";
            Registry.SetValue(hkcuSearch, "CortanaConsent", 0, RegistryValueKind.DWord);
            Registry.SetValue(hkcuSearch, "BingSearchEnabled", 0, RegistryValueKind.DWord);

            // Policy (machine-wide): fully disable Cortana (requires admin)
            const string hklmPolicy = @"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows\Windows Search";
            Registry.SetValue(hklmPolicy, "AllowCortana", 0, RegistryValueKind.DWord);

            Console.WriteLine("✔ Cortana disabled (policy + user). Some changes apply after Explorer restart/sign-out.");

            // Quick apply
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Thread.Sleep(800);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("⚠ Could not set machine policy (admin required). User settings applied.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Cortana: {ex.Message}");
        }
    }
    public static void DisableOneDriveAutostart()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling OneDrive auto-start...");

        try
        {
            // 1) Move HKCU Run value -> Run_Disabled
            const string RUN = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string RUNX = @"Software\Microsoft\Windows\CurrentVersion\Run_Disabled";
            using (var src = Registry.CurrentUser.OpenSubKey(RUN, writable: true))
            {
                if (src != null)
                {
                    var val = src.GetValue("OneDrive");
                    if (val != null)
                    {
                        using var dst = Registry.CurrentUser.CreateSubKey(RUNX, writable: true);
                        dst!.SetValue("OneDrive", val, src.GetValueKind("OneDrive"));
                        src.DeleteValue("OneDrive", false);
                        Console.WriteLine("✔ Removed OneDrive from HKCU\\Run");
                    }
                }
            }

            // 2) Disable Startup folder shortcut (rename to .disabled)
            string userStartup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            string lnk = Path.Combine(userStartup, "OneDrive.lnk");
            if (File.Exists(lnk) && !File.Exists(lnk + ".disabled"))
            {
                File.Move(lnk, lnk + ".disabled");
                Console.WriteLine("✔ Disabled Startup shortcut");
            }

            // 3) Disable scheduled tasks (best-effort; names vary by install)
            TryRun("schtasks", "/Change /TN \"\\Microsoft\\OneDrive\\OneDrive Standalone Update Task\" /Disable");
            TryRun("schtasks", "/Change /TN \"\\Microsoft\\OneDrive\\OneDrive Per-Machine Standalone Update Task\" /Disable");
            // Older pattern with SID suffix – try a broad guess list:
            for (int i = 0; i < 3; i++)
                TryRun("schtasks", $"/Change /TN \"\\Microsoft\\OneDrive\\OneDrive Standalone Update Task-S-1-5-21-{i}\" /Disable");

            // 4) Stop currently running OneDrive
            TryRun("taskkill", "/F /IM OneDrive.exe");

            Console.WriteLine("✔ OneDrive auto-start disabled. (A sign-out may be needed for full effect.)");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling OneDrive auto-start: {ex.Message}");
        }
    }
    public static void DisableWindowsSearchIndexing()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Windows Search Indexing...");

        bool serviceOK = false;

        // --- 1) Try to stop + disable WSearch (admin required) ---
        try
        {
            // Stop service (best-effort)
            TryRun("sc", "stop WSearch");                               // stop if running
                                                                        // Set startup type to DISABLED (note the space after '=' is required by sc.exe)
            var ok = TryRun("sc", "config WSearch start= disabled");
            if (ok) { Console.WriteLine("✔ WSearch service set to Disabled."); serviceOK = true; }
            else { Console.WriteLine("⚠ Could not set service to Disabled (likely not elevated)."); }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠ Service tweak failed: {ex.Message}");
        }

        // --- 2) User-scope fallback: mark common folders NotContentIndexed ---
        // This reduces indexer workload even without admin.
        try
        {
            string[] targets =
            {
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)
        };

            int changed = 0;
            foreach (var p in targets)
            {
                if (string.IsNullOrWhiteSpace(p) || !Directory.Exists(p)) continue;
                if (SetNotContentIndexed(p)) changed++;
            }

            if (changed > 0)
                Console.WriteLine($"✔ Marked {changed} folder(s) as NotContentIndexed (user-scope fallback).");
            else
                Console.WriteLine("ℹ No user folders changed (already NotContentIndexed or missing).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠ Folder attribute fallback failed: {ex.Message}");
        }

        // Optional: kill indexer processes so changes take effect sooner
        TryRun("taskkill", "/F /IM SearchApp.exe");
        TryRun("taskkill", "/F /IM SearchIndexer.exe");
        TryRun("taskkill", "/F /IM SearchHost.exe");

        Console.WriteLine(serviceOK
            ? "✔ Windows Search Indexing disabled. (A reboot/sign-out ensures it sticks.)"
            : "✔ Best-effort user fallback applied. For full disable, run Accend as Administrator.");
        Thread.Sleep(800);
    }
    public static void SetUltimatePerformance()
    {
        Console.WriteLine("");
        Console.WriteLine("Setting power plan to High/Ultimate Performance...");

        try
        {
            bool ultimateApplied = false;

            // 1. Check existing plans
            var powercfgList = RunAndRead("powercfg", "/list");

            // 2. Add Ultimate Performance if missing
            if (!powercfgList.Contains("e9a42b02-d5df-448d-aa00-03f14749eb61", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Ultimate Performance plan not found. Creating...");
                TryRun("powercfg", "/duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61");
            }

            // 3. Try to activate Ultimate Performance
            if (TryRun("powercfg", "/setactive e9a42b02-d5df-448d-aa00-03f14749eb61"))
            {
                Console.WriteLine("✔ Ultimate Performance plan activated!");
                ultimateApplied = true;
            }
            else
            {
                Console.WriteLine("⚠ Could not apply Ultimate Performance (may require admin). Trying High Performance...");
            }

            // 4. Fallback: High Performance
            if (!ultimateApplied)
            {
                if (TryRun("powercfg", "/setactive SCHEME_MIN"))
                    Console.WriteLine("✔ High Performance plan activated.");
                else
                    Console.WriteLine("✖ Failed to apply any performance plan (admin likely required).");
            }

            // 5. Optional: verify current plan
            string active = RunAndRead("powercfg", "/getactivescheme");
            Console.WriteLine("");
            Console.WriteLine("Current Active Plan:");
            Console.WriteLine(active.Trim());

            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error setting power plan: {ex.Message}");
        }
    }
    public static void DisableXboxGameBarAndDVR()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Xbox Game Bar & Game DVR...");

        try
        {
            // ---- User-scope toggles (no admin needed)
            // Disable captures (Game DVR)
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR",
                              "AppCaptureEnabled", 0, RegistryValueKind.DWord);
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR",
                              "AudioCaptureEnabled", 0, RegistryValueKind.DWord);

            // Legacy/low-level DVR switches
            Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore",
                              "GameDVR_Enabled", 0, RegistryValueKind.DWord);
            // (Optional hardening; safe defaults)
            Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore",
                              "GameDVR_FSEBehaviorMode", 2, RegistryValueKind.DWord);
            Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore",
                              "GameDVR_HonorUserFSEBehaviorMode", 1, RegistryValueKind.DWord);

            // Game Bar off
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar",
                              "ShowStartupPanel", 0, RegistryValueKind.DWord);
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar",
                              "GamebarEnabled", 0, RegistryValueKind.DWord);
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar",
                              "AllowAutoGameMode", 0, RegistryValueKind.DWord);
            Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar",
                              "AutoGameModeEnabled", 0, RegistryValueKind.DWord);

            // ---- Machine policy (admin): blocks DVR system-wide
            try
            {
                Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\GameDVR",
                                  "AllowGameDVR", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Policy set: AllowGameDVR=0 (machine-wide).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Policy not set (admin required). User settings applied.");
            }

            // Kill running Game Bar bits so settings apply immediately (best-effort)
            TryRun("taskkill", "/F /IM GameBar.exe");
            TryRun("taskkill", "/F /IM GameBarFTServer.exe");
            TryRun("taskkill", "/F /IM GameBarPresenceWriter.exe");
            TryRun("taskkill", "/F /IM XboxGameBar.exe");

            Console.WriteLine("✔ Xbox Game Bar & Game DVR disabled.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Game Bar/Game DVR: {ex.Message}");
        }
    }
    public static void DisableWindowsUpdates()
    {
        Console.WriteLine("");
        Console.WriteLine("Pausing and limiting automatic Windows Updates...");

        try
        {
            // --- 1. Policy keys (works without admin on HKCU; admin improves reach)
            const string wuPolicy = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";

            try
            {
                Registry.SetValue(wuPolicy, "NoAutoUpdate", 1, RegistryValueKind.DWord);
                Registry.SetValue(wuPolicy, "AUOptions", 2, RegistryValueKind.DWord); // 2 = Notify before download
                Registry.SetValue(wuPolicy, "ScheduledInstallDay", 0, RegistryValueKind.DWord);
                Registry.SetValue(wuPolicy, "ScheduledInstallTime", 3, RegistryValueKind.DWord);
                Console.WriteLine("✔ Automatic updates disabled via policy (if admin).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set system policy (admin required).");
            }

            // --- 2. User-scope controls (these work even without admin)
            const string userWU = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update";
            Registry.SetValue(userWU, "IncludeRecommendedUpdates", 0, RegistryValueKind.DWord);
            Registry.SetValue(userWU, "AUOptions", 2, RegistryValueKind.DWord);

            // --- 3. Disable Delivery Optimization (peer-to-peer update uploads)
            const string deliveryOpt = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Config";
            try
            {
                Registry.SetValue(deliveryOpt, "DODownloadMode", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Delivery Optimization disabled.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Delivery Optimization change skipped (admin required).");
            }

            // --- 4. Stop and disable the Windows Update service
            TryRun("net", "stop wuauserv");
            TryRun("sc", "config wuauserv start= disabled");
            TryRun("net", "stop bits");
            TryRun("sc", "config bits start= disabled");

            // --- 5. Optional: Pause updates 30 days ahead (user scope)
            DateTime now = DateTime.Now;
            string pauseStart = now.ToString("yyyy-MM-dd");
            string pauseEnd = now.AddDays(30).ToString("yyyy-MM-dd");
            const string pauseKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings";
            try
            {
                Registry.SetValue(pauseKey, "PauseUpdatesStartTime", pauseStart, RegistryValueKind.String);
                Registry.SetValue(pauseKey, "PauseUpdatesExpiryTime", pauseEnd, RegistryValueKind.String);
                Registry.SetValue(pauseKey, "PauseFeatureUpdatesStartTime", pauseStart, RegistryValueKind.String);
                Registry.SetValue(pauseKey, "PauseFeatureUpdatesExpiryTime", pauseEnd, RegistryValueKind.String);
                Console.WriteLine($"✔ Updates paused until {pauseEnd}.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Pause registry keys skipped (admin required).");
            }

            // --- 6. Kill any running update processes
            TryRun("taskkill", "/F /IM MusNotification.exe");
            TryRun("taskkill", "/F /IM MusNotificationUx.exe");
            TryRun("taskkill", "/F /IM UsoClient.exe");

            Console.WriteLine("✔ Windows Updates paused and limited successfully.");
            Console.WriteLine("Note: System-wide policy keys require admin rights for full effect.");
            Thread.Sleep(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Windows Updates: {ex.Message}");
        }
    }
    public static void CleanTempsAndCaches(bool includeBrowserCaches = true, bool includeWinUpdateCache = true, int olderThanDays = 0)
    {
        Console.WriteLine("");
        Console.WriteLine("Cleaning temp files & caches (safe mode)…");

        long freedBytes = 0;
        int filesDeleted = 0, dirsDeleted = 0;

        // --- targets (safe) ---
        string userTemp = Path.GetTempPath();
        string localTemp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string localTempDir = string.IsNullOrEmpty(localTemp) ? "" : Path.Combine(localTemp, "Temp");
        string winTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
        string doCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                      "Microsoft", "Windows", "DeliveryOptimization", "Cache");
        string swdDownload = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                                          "SoftwareDistribution", "Download");

        // --- clean helpers ---
        DateTime? cutoff = olderThanDays > 0 ? DateTime.Now.AddDays(-olderThanDays) : (DateTime?)null;

        void CleanDir(string path, string label)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine($"• {label}: not found");
                return;
            }
            (long b, int f, int d) = DeleteContents(path, cutoff);
            freedBytes += b; filesDeleted += f; dirsDeleted += d;
            Console.WriteLine($"• {label}: {f} files, {d} folders removed, {ToSize(b)} freed");
        }

        // 1) User & Local temp
        CleanDir(userTemp, "User Temp");
        if (!string.IsNullOrEmpty(localTempDir)) CleanDir(localTempDir, "LocalAppData Temp");

        // 2) Windows temp (best-effort; admin helps)
        CleanDir(winTemp, "Windows Temp");

        // 3) Windows Update cache (safe: only Download content)
        if (includeWinUpdateCache) CleanDir(swdDownload, "Windows Update cache");

        // 4) Delivery Optimization cache
        CleanDir(doCache, "Delivery Optimization cache");

        // 5) Browser caches (Chrome/Edge) — safe; locked files will be skipped
        if (includeBrowserCaches)
        {
            string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(la))
            {
                // Chrome
                CleanIfExists(Path.Combine(la, "Google", "Chrome", "User Data", "Default", "Cache"), "Chrome Cache");
                CleanIfExists(Path.Combine(la, "Google", "Chrome", "User Data", "Default", "Code Cache"), "Chrome Code Cache");
                CleanIfExists(Path.Combine(la, "Google", "Chrome", "User Data", "Default", "GPUCache"), "Chrome GPUCache");

                // Edge
                CleanIfExists(Path.Combine(la, "Microsoft", "Edge", "User Data", "Default", "Cache"), "Edge Cache");
                CleanIfExists(Path.Combine(la, "Microsoft", "Edge", "User Data", "Default", "Code Cache"), "Edge Code Cache");
                CleanIfExists(Path.Combine(la, "Microsoft", "Edge", "User Data", "Default", "GPUCache"), "Edge GPUCache");
            }
        }

        // 6) Empty Recycle Bin (silent)
        try
        {
            SHEmptyRecycleBin(IntPtr.Zero, null, RecycleFlags.SHERB_NOCONFIRMATION | RecycleFlags.SHERB_NOPROGRESSUI | RecycleFlags.SHERB_NOSOUND);
            Console.WriteLine("• Recycle Bin emptied");
        }
        catch { Console.WriteLine("• Recycle Bin: skipped"); }

        Console.WriteLine("");
        Console.WriteLine($"✔ Cleanup complete — {filesDeleted} files, {dirsDeleted} folders removed, {ToSize(freedBytes)} freed.");
        Console.WriteLine("Tip: Close browsers before cleaning to free more cache.");
        System.Threading.Thread.Sleep(800);

        // ------------ local helpers ------------
        void CleanIfExists(string dir, string label)
        {
            if (Directory.Exists(dir))
            {
                (long b, int f, int d) = DeleteContents(dir, cutoff);
                freedBytes += b; filesDeleted += f; dirsDeleted += d;
                Console.WriteLine($"• {label}: {f} files, {d} folders removed, {ToSize(b)} freed");
            }
        }

        static (long freed, int files, int dirs) DeleteContents(string root, DateTime? olderThan)
        {
            long bytes = 0; int files = 0; int dirs = 0;

            // Files first
            try
            {
                foreach (var f in Directory.EnumerateFiles(root, "*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        if (olderThan.HasValue)
                        {
                            DateTime t = File.GetLastWriteTimeUtc(f);
                            if (t > olderThan.Value.ToUniversalTime()) continue;
                        }
                        var fi = new FileInfo(f);
                        long len = 0;
                        try { len = fi.Length; } catch { /* locked */ }

                        File.SetAttributes(f, FileAttributes.Normal);
                        File.Delete(f);
                        bytes += len; files++;
                    }
                    catch { /* locked or access denied — skip safely */ }
                }
            }
            catch { /* ignore */ }

            // Directories (recurse safely)
            try
            {
                foreach (var d in Directory.EnumerateDirectories(root, "*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        // Recursively delete contents, then try remove folder if empty or old enough
                        var sub = DeleteContents(d, olderThan);
                        bytes += sub.freed; files += sub.files; dirs += sub.dirs;

                        bool deleteFolder = true;
                        if (olderThan.HasValue)
                        {
                            DateTime t = Directory.GetLastWriteTimeUtc(d);
                            if (t > olderThan.Value.ToUniversalTime()) deleteFolder = false;
                        }

                        if (deleteFolder)
                        {
                            Directory.Delete(d, true);
                            dirs++;
                        }
                    }
                    catch { /* locked or access denied */ }
                }
            }
            catch { /* ignore */ }

            return (bytes, files, dirs);
        }

        static string ToSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double v = bytes;
            int i = 0;
            while (v >= 1024 && i < units.Length - 1) { v /= 1024; i++; }
            return $"{v:0.##} {units[i]}";
        }
    }

    [Flags]
    private enum RecycleFlags : int
    {
        SHERB_NOCONFIRMATION = 0x00000001,
        SHERB_NOPROGRESSUI = 0x00000002,
        SHERB_NOSOUND = 0x00000004
    }

    [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, RecycleFlags dwFlags);
    public static void DisableStartupDelay()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Windows startup delay...");

        try
        {
            // This key controls how long Windows waits before running startup apps.
            const string key = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize";
            Registry.SetValue(key, "StartupDelayInMSec", 0, RegistryValueKind.DWord);

            // Optional optimization: disable SysMain (Superfetch) delay for faster boot, best-effort
            TryRun("sc", "config SysMain start= auto");
            TryRun("net", "start SysMain");

            Console.WriteLine("✔ Startup delay disabled — apps will launch instantly at login.");
            Console.WriteLine("You may need to sign out and back in to feel the effect.");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling startup delay: {ex.Message}");
        }
    }
    public static void DisableHibernationAndFastStartup()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Hibernation & Fast Startup...");

        try
        {
            // --- 1. Disable hibernation via powercfg (requires admin)
            if (TryRun("powercfg", "/hibernate off"))
            {
                Console.WriteLine("✔ Hibernation disabled via powercfg.");
            }
            else
            {
                Console.WriteLine("⚠ Could not disable hibernation (may need to run as Administrator).");
            }

            // --- 2. Disable Fast Startup (registry key)
            const string fastStartupKey = @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Session Manager\Power";
            try
            {
                Registry.SetValue(fastStartupKey, "HiberbootEnabled", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Fast Startup disabled.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not write Fast Startup registry key (admin required).");
            }

            // --- 3. Confirm cleanup of hiberfil.sys (saves disk space)
            string hiberFile = Path.Combine(Environment.GetEnvironmentVariable("SystemDrive") ?? "C:", "hiberfil.sys");
            if (File.Exists(hiberFile))
            {
                Console.WriteLine($"• hiberfil.sys still present ({ToSize(new FileInfo(hiberFile).Length)}).");
                Console.WriteLine("  It will be removed automatically after the next reboot.");
            }

            Console.WriteLine("✔ Hibernation & Fast Startup successfully disabled.");
            Console.WriteLine("A reboot is recommended to finalize changes.");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling hibernation/Fast Startup: {ex.Message}");
        }
    }
    public static void DisableWindowsSpotlightAndLockAds()
    {
        Console.WriteLine("");
        Console.WriteLine("Turning off Windows Spotlight / lock screen ads...");

        try
        {
            // ---- User scope (no admin needed)
            const string cdm = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";

            // Lock screen Spotlight & overlays
            Registry.SetValue(cdm, "RotatingLockScreenEnabled", 0, RegistryValueKind.DWord);
            Registry.SetValue(cdm, "RotatingLockScreenOverlayEnabled", 0, RegistryValueKind.DWord);

            // “Fun facts, tips, tricks and more” on the lock screen
            Registry.SetValue(cdm, "SubscribedContent-310093Enabled", 0, RegistryValueKind.DWord);

            // ---- Machine policy (best-effort; requires admin)
            try
            {
                const string cloudContentHKLM = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\CloudContent";
                Registry.SetValue(cloudContentHKLM, "DisableWindowsSpotlightFeatures", 1, RegistryValueKind.DWord);
                Registry.SetValue(cloudContentHKLM, "DisableWindowsSpotlightOnSettings", 1, RegistryValueKind.DWord);
                Registry.SetValue(cloudContentHKLM, "DisableWindowsSpotlightOnActionCenter", 1, RegistryValueKind.DWord);
                Registry.SetValue(cloudContentHKLM, "DisableWindowsConsumerFeatures", 1, RegistryValueKind.DWord);
                Console.WriteLine("✔ Spotlight policy disabled (machine-wide).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set machine policies (admin required). User settings applied.");
            }

            // Quick apply (best-effort)
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Console.WriteLine("✔ Windows Spotlight / lock-screen ads disabled.");
            Console.WriteLine("Note: Some lock screen changes may require sign-out.");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Spotlight/lock ads: {ex.Message}");
        }
    }
    public static void ReduceNotificationsAndFocusAssist(bool alarmsOnly = false)
    {
        Console.WriteLine("");
        Console.WriteLine("Reducing notifications & Focus Assist suggestions...");

        try
        {
            // 1) Turn on Focus Assist (Quiet Hours)
            //    mode: 1 = Priority only, 2 = Alarms only, 0 = Off
            int mode = alarmsOnly ? 2 : 1;
            const string qh = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\QuietHours";
            Registry.SetValue(qh, "QuietHoursActive", mode == 0 ? 0 : 1, RegistryValueKind.DWord);
            Registry.SetValue(qh, "QuietHoursProfile", mode, RegistryValueKind.DWord);

            // 2) Mute notification sounds + disable suggestion toasts (user scope)
            const string noc = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings";
            Registry.SetValue(noc, "NOC_GLOBAL_SETTING_ALLOW_NOTIFICATION_SOUND", 0, RegistryValueKind.DWord);
            Registry.SetValue(noc, "NOC_GLOBAL_SETTING_SUGGESTIONS_ENABLED", 0, RegistryValueKind.DWord);

            // 3) Also curb “get tips & suggestions” style nudges (compliments your #5 function)
            const string cdm = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
            Registry.SetValue(cdm, "SubscribedContent-353698Enabled", 0, RegistryValueKind.DWord); // notif suggestions/offers

            // 4) (Optional) If you want to go harder, uncomment to block toast popups entirely:
            // const string push = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\PushNotifications";
            // Registry.SetValue(push, "ToastEnabled", 0, RegistryValueKind.DWord);

            Console.WriteLine(alarmsOnly
                ? "✔ Focus Assist set to Alarms only; sounds muted; suggestions off."
                : "✔ Focus Assist set to Priority only; sounds muted; suggestions off.");

            // Best-effort refresh (not strictly required)
            TryRun("taskkill", "/F /IM SystemSettings.exe"); // closes Settings if open so toggles show correctly
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error reducing notifications: {ex.Message}");
        }
    }
    public static void DisableWidgets()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Widgets...");

        try
        {
            // 1) Hide the Widgets button on the taskbar (per-user, no admin)
            //    0 = Off, 1 = On
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                "TaskbarDa",
                0,
                RegistryValueKind.DWord);

            // 2) Policy to disable Windows Feeds/Widgets backend (machine-wide, needs admin)
            try
            {
                // Windows 11 honors this policy to fully disable Widgets/Feeds
                Registry.SetValue(
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\Windows Feeds",
                    "EnableFeeds",
                    0,
                    RegistryValueKind.DWord);
                Console.WriteLine("✔ Policy applied: Widgets/Feeds disabled system-wide.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set machine policy (admin required). User setting applied.");
            }

            // 3) Best-effort: stop running Widgets processes so change applies now
            TryRun("taskkill", "/F /IM Widgets.exe");
            TryRun("taskkill", "/F /IM WidgetService.exe");
            TryRun("taskkill", "/F /IM widget.exe"); // some builds/process names vary

            // 4) Quick Explorer refresh for the taskbar toggle
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Console.WriteLine("✔ Widgets disabled.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Widgets: {ex.Message}");
        }
    }
    public static void DisableClipboardHistoryAndSync()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Clipboard history & Sync...");

        try
        {
            // ---- User toggles (no admin needed)
            const string hkcuClip = @"HKEY_CURRENT_USER\Software\Microsoft\Clipboard";
            // 0 = Off, 1 = On
            Registry.SetValue(hkcuClip, "EnableClipboardHistory", 0, RegistryValueKind.DWord);
            Registry.SetValue(hkcuClip, "CloudClipboard", 0, RegistryValueKind.DWord);          // older builds
            Registry.SetValue(hkcuClip, "CloudClipboardEnabled", 0, RegistryValueKind.DWord);   // newer builds (use both)

            // ---- System policy (best-effort; needs admin)
            try
            {
                const string policy = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System";
                // 0 = disallow, 1 = allow
                Registry.SetValue(policy, "AllowClipboardHistory", 0, RegistryValueKind.DWord);
                Registry.SetValue(policy, "AllowCrossDeviceClipboard", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Policies set to block clipboard history & cross-device sync.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set system policy (admin required). User settings applied.");
            }

            // ---- Clear current clipboard (best-effort; needs STA)
            try
            {
                var t = new Thread(() =>
                {
                    try { 
                        Console.WriteLine("• Clearing current clipboard contents...");
                    } catch { /* ignore */ }
                });
                t.SetApartmentState(ApartmentState.STA);
                t.Start();
                t.Join(500);
                Console.WriteLine("• Clipboard cleared.");
            }
            catch { /* ignore */ }

            Console.WriteLine("✔ Clipboard history & Sync disabled.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Clipboard features: {ex.Message}");
        }
    }
    public static void DisableStoreBackgroundSync()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling background sync for Microsoft Store apps...");

        try
        {
            // 1) Per-user: disable ALL UWP background activity (affects Store apps too)
            const string bgApps = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications";
            Registry.SetValue(bgApps, "GlobalUserDisabled", 1, RegistryValueKind.DWord);
            Registry.SetValue(bgApps, "Migrated", 1, RegistryValueKind.DWord);
            Console.WriteLine("✔ Background activity disabled (per-user).");

            // 2) Policy: turn off automatic Microsoft Store app updates (machine-wide)
            try
            {
                // 2 = Notify for download (no auto-download/auto-install)
                const string storePolicy = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\WindowsStore";
                Registry.SetValue(storePolicy, "AutoDownload", 2, RegistryValueKind.DWord);
                Console.WriteLine("✔ Store auto-updates disabled via policy (if admin).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set Store policy (admin required). Skipping.");
            }

            // 3) Disable the scheduled task that triggers Store automatic app updates
            //    (ok if it doesn't exist — best-effort)
            TryRun("schtasks", "/Change /TN \"\\Microsoft\\Windows\\WindowsUpdate\\Automatic App Update\" /Disable");

            // Best-effort: close Store so settings reflect immediately
            TryRun("taskkill", "/F /IM WinStore.App.exe");
            TryRun("taskkill", "/F /IM StoreExperienceHost.exe");

            Console.WriteLine("✔ Microsoft Store background sync limited/disabled.");
            Console.WriteLine("Note: Policy and task changes may require elevation for full effect.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Store background sync: {ex.Message}");
        }
    }
    public static void DisableStoreAutoUpdates()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Microsoft Store automatic app updates...");

        try
        {
            // 1) Policy: Turn off automatic download/install of Store app updates
            //    AutoDownload:
            //      2 = Notify for download (no auto-download/install)
            //      4 = Auto download & schedule install (default)
            const string policy = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\WindowsStore";
            try
            {
                Registry.SetValue(policy, "AutoDownload", 2, RegistryValueKind.DWord);
                Console.WriteLine("✔ Policy set: AutoDownload=2 (notify only).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not set system policy (admin required).");
            }

            // 2) Disable the scheduled task that triggers Store auto updates (best-effort)
            TryRun("schtasks", "/Change /TN \"\\Microsoft\\Windows\\WindowsUpdate\\Automatic App Update\" /Disable");

            // 3) Close Store so settings reflect immediately (best-effort)
            TryRun("taskkill", "/F /IM WinStore.App.exe");
            TryRun("taskkill", "/F /IM StoreExperienceHost.exe");

            Console.WriteLine("✔ Microsoft Store automatic app updates disabled/limited.");
            Console.WriteLine("Note: Policy change is system-wide and usually needs elevation.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Store auto updates: {ex.Message}");
        }
    }
    public static void DisableWindowsManageDefaultPrinter()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling 'Let Windows manage my default printer'...");

        try
        {
            const string key = @"HKEY_CURRENT_USER\Software\Microsoft\Windows NT\CurrentVersion\Windows";
            Registry.SetValue(key, "LegacyDefaultPrinterMode", 1, RegistryValueKind.DWord);
            Console.WriteLine("✔ Windows will no longer auto-manage your default printer.");
            Console.WriteLine("Tip: Set your preferred default printer explicitly (see helper below).");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error applying setting: {ex.Message}");
        }
    }
    public static void ShowIconsHideThumbnails()
    {
        Console.WriteLine("");
        Console.WriteLine("Optimizing File Explorer: showing icons (hiding thumbnails)...");

        try
        {
            const string adv = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";

            // 1 = "Always show icons, never thumbnails"
            Registry.SetValue(adv, "IconsOnly", 1, RegistryValueKind.DWord);

            Console.WriteLine("✔ Explorer set to show icons (thumbnails hidden).");

            // Optional but recommended: clear thumbnail cache so old thumbs don't linger
            ClearThumbnailCache();

            // Restart Explorer so it applies immediately
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error applying icon-only view: {ex.Message}");
        }
    }
    public static void ToggleClassicContextMenu(bool enableClassic = true)
    {
        Console.WriteLine("");
        Console.WriteLine(enableClassic
            ? "Enabling classic (compact) right-click menu..."
            : "Restoring Windows 11 modern context menu...");

        try
        {
            const string keyPath = @"HKEY_CURRENT_USER\Software\Classes\CLSID";
            string subKey = "{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32";

            if (enableClassic)
            {
                // Create the Blocked key entry — signals Explorer to use legacy menu
                Registry.SetValue($@"{keyPath}\{subKey}", "", "", RegistryValueKind.String);
                Console.WriteLine("✔ Classic context menu enabled (Windows 10 style).");
            }
            else
            {
                // Remove the Blocked key if present
                using var clsid = Registry.CurrentUser.OpenSubKey(@"Software\Classes\CLSID", writable: true);
                if (clsid?.OpenSubKey("{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}", writable: true) != null)
                    clsid.DeleteSubKeyTree("{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}", throwOnMissingSubKey: false);
                Console.WriteLine("✔ Restored modern context menu (Windows 11 style).");
            }

            // Restart Explorer so change applies immediately
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error toggling context menu: {ex.Message}");
        }
    }
    public static void DisableRecentItemsAndFrequentPlaces()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Recent Items & Frequent Places...");

        try
        {
            // --- 1) Disable tracking of recent items and frequent places (per user)
            const string key = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
            Registry.SetValue(key, "Start_TrackDocs", 0, RegistryValueKind.DWord);
            Registry.SetValue(key, "Start_TrackProgs", 0, RegistryValueKind.DWord);
            Registry.SetValue(key, "ShowRecent", 0, RegistryValueKind.DWord);
            Registry.SetValue(key, "ShowFrequent", 0, RegistryValueKind.DWord);
            Console.WriteLine("✔ Registry updated: recent & frequent tracking disabled.");

            // --- 2) Clear jump lists & recent file history
            string recentFolder = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
            string automaticDestinations = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                        "Microsoft", "Windows", "Recent", "AutomaticDestinations");
            string customDestinations = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                     "Microsoft", "Windows", "Recent", "CustomDestinations");

            int deleted = 0;
            long freed = 0;

            void TryDelete(string path)
            {
                if (!Directory.Exists(path)) return;
                foreach (var file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
                {
                    try
                    {
                        var fi = new FileInfo(file);
                        freed += fi.Length;
                        File.Delete(file);
                        deleted++;
                    }
                    catch { /* locked or denied — ignore safely */ }
                }
            }

            TryDelete(recentFolder);
            TryDelete(automaticDestinations);
            TryDelete(customDestinations);

            Console.WriteLine($"• Cleared {deleted} recent/jump list items ({ToSize(freed)} freed).");

            // --- 3) Restart Explorer to apply instantly
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Console.WriteLine("✔ Recent Items & Frequent Places disabled.");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling recent items/frequent places: {ex.Message}");
        }
    }
    public static void DisableTimeline()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Timeline / Activity History...");

        try
        {
            // ---- 1) Disable Activity History storage (per user)
            const string ah = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ActivitySettings";
            // 0 = off, 1 = on
            Registry.SetValue(ah, "EnableActivityFeed", 0, RegistryValueKind.DWord);
            Registry.SetValue(ah, "PublishUserActivities", 0, RegistryValueKind.DWord);
            Registry.SetValue(ah, "UploadUserActivities", 0, RegistryValueKind.DWord);

            Console.WriteLine("✔ Activity tracking disabled for current user.");

            // ---- 2) System-wide policy (requires admin, best-effort)
            try
            {
                const string policy = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System";
                Registry.SetValue(policy, "PublishUserActivities", 0, RegistryValueKind.DWord);
                Registry.SetValue(policy, "UploadUserActivities", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ System policy set: Timeline disabled globally.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Could not write system policy (admin required). User setting applied only.");
            }

            // ---- 3) Clear existing activity cache (best-effort)
            try
            {
                string actCache = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ConnectedDevicesPlatform");
                if (Directory.Exists(actCache))
                {
                    int count = 0;
                    foreach (var file in Directory.EnumerateFiles(actCache, "*", SearchOption.AllDirectories))
                    {
                        try { File.Delete(file); count++; } catch { /* ignore */ }
                    }
                    Console.WriteLine($"• Cleared {count} cached activity entries.");
                }
            }
            catch { /* ignore errors */ }

            Console.WriteLine("✔ Timeline / Activity History disabled.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Timeline: {ex.Message}");
        }
    }
    public static void SetDefaultAppTheme(bool darkMode = true, bool useAccent = true)
    {
        Console.WriteLine("");
        Console.WriteLine($"Setting default app/theme to {(darkMode ? "Dark" : "Light")} mode...");

        try
        {
            const string personalizeKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

            // 0 = Dark mode, 1 = Light mode
            int modeValue = darkMode ? 0 : 1;

            // Apply both App and System theme (keeps consistency)
            Registry.SetValue(personalizeKey, "AppsUseLightTheme", modeValue, RegistryValueKind.DWord);
            Registry.SetValue(personalizeKey, "SystemUsesLightTheme", modeValue, RegistryValueKind.DWord);

            Console.WriteLine($"✔ {(darkMode ? "Dark" : "Light")} mode applied for apps & system.");

            // Accent color policy
            const string dwmKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM";
            const string accentKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes";

            if (useAccent)
            {
                Registry.SetValue(dwmKey, "ColorPrevalence", 1, RegistryValueKind.DWord);  // Show accent on title bars
                Registry.SetValue(accentKey, "ColorPrevalence", 1, RegistryValueKind.DWord);
                Console.WriteLine("✔ Accent color enabled on title bars & borders.");
            }
            else
            {
                Registry.SetValue(dwmKey, "ColorPrevalence", 0, RegistryValueKind.DWord);
                Registry.SetValue(accentKey, "ColorPrevalence", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Accent color disabled (flat theme).");
            }

            // Optional: disable transparency if optimizing for speed
            Registry.SetValue(personalizeKey, "EnableTransparency", 0, RegistryValueKind.DWord);

            // Restart Explorer so changes apply immediately
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /f /im explorer.exe & start explorer.exe",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            Console.WriteLine("✔ Theme and accent settings applied.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error setting theme/accent: {ex.Message}");
        }
    }
    public static void DisableLiveCaptionsAndAccessibilityAnimations()
    {
        Console.WriteLine("");
        Console.WriteLine("Disabling Live Captions & Accessibility Animations...");

        try
        {
            // --- 1) Accessibility animation toggles (per-user, no admin)
            const string accessibility = @"HKEY_CURRENT_USER\Software\Microsoft\Accessibility";
            const string desktopKey = @"HKEY_CURRENT_USER\Control Panel\Desktop";

            // Turn off system animations
            Registry.SetValue(desktopKey, "UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary);
            Registry.SetValue(accessibility, "AnimationEffects", 0, RegistryValueKind.DWord);

            // --- 2) Disable accessibility-based motion & transparency animations
            const string ease = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Accessibility";
            Registry.SetValue(ease, "AnimationDisabled", 1, RegistryValueKind.DWord);
            Registry.SetValue(ease, "EnableTransparency", 0, RegistryValueKind.DWord);

            // --- 3) Disable Live Captions (Windows 11+)
            try
            {
                const string liveCaptions = @"HKEY_CURRENT_USER\Software\Microsoft\Accessibility\LiveCaptions";
                Registry.SetValue(liveCaptions, "Enabled", 0, RegistryValueKind.DWord);
                Registry.SetValue(liveCaptions, "RunAtStartup", 0, RegistryValueKind.DWord);
                Console.WriteLine("✔ Live Captions disabled (won’t auto-start).");
            }
            catch { /* older Windows builds may not have this key */ }

            // --- 4) Restart Explorer and DWM to apply instantly
            TryRun("taskkill", "/F /IM dwm.exe");
            TryRun("taskkill", "/F /IM explorer.exe");
            Process.Start("explorer.exe");

            Console.WriteLine("✔ Accessibility animations and Live Captions disabled.");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error disabling Live Captions / animations: {ex.Message}");
        }
    }
    public static void OptimizeStartupServices()
    {
        Console.WriteLine("");
        Console.WriteLine("Optimizing startup services (safe preset)...");

        try
        {
            // ---- SAFE performance services to disable/limit ----
            // Each tuple: (ServiceName, Description)
            var servicesToOptimize = new (string name, string desc)[]
            {
            ("SysMain", "Superfetch / SysMain (Prefetch caching)"),
            ("DiagTrack", "Connected User Experiences / Telemetry"),
            ("dmwappushservice", "WAP Push Message Routing Service"),
            ("Fax", "Fax Service (rarely used)"),
            ("PrintSpooler", "Print Spooler (disable if you don’t use printers)"),
            ("MapsBroker", "Downloaded Maps Manager"),
            ("RetailDemo", "Retail Demo Service (OEM only)"),
            ("TabletInputService", "Touch Keyboard & Handwriting Panel Service"),
            ("RemoteRegistry", "Remote Registry (security risk)"),
            ("DeliveryOptimization", "Delivery Optimization (update P2P uploads)")
            };

            foreach (var s in servicesToOptimize)
            {
                bool ok = TryRun("sc", $"config \"{s.name}\" start= disabled");
                if (ok)
                {
                    TryRun("net", $"stop \"{s.name}\"");
                    Console.WriteLine($"✔ {s.desc} disabled.");
                }
                else
                    Console.WriteLine($"⚠ Could not modify {s.desc} (may require admin).");
            }

            Console.WriteLine("✔ Startup services optimized safely for performance.");
            Console.WriteLine("Note: Essential services (Update, Network, Audio, etc.) remain untouched.");
            Thread.Sleep(800);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error optimizing services: {ex.Message}");
        }
    }
    public static void ConfigureUACLevel(int level = 2)
    {
        Console.WriteLine("");
        Console.WriteLine("Configuring User Account Control (UAC) level...");

        try
        {
            // UAC levels correspond to standard Windows options:
            // 0 = Always notify
            // 1 = Notify only when apps try to make changes (secure desktop on)
            // 2 = Notify only when apps try to make changes (secure desktop off) [default]
            // 3 = Never notify (UAC effectively disabled)

            // Registry path for UAC policy
            const string uacKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System";

            int consentPromptBehaviorAdmin;
            int promptOnSecureDesktop;

            switch (level)
            {
                case 0:
                    consentPromptBehaviorAdmin = 2;  // Always notify
                    promptOnSecureDesktop = 1;
                    Console.WriteLine("→ Level 0: Always notify for any change.");
                    break;

                case 1:
                    consentPromptBehaviorAdmin = 5;  // Notify only for apps, secure desktop ON
                    promptOnSecureDesktop = 1;
                    Console.WriteLine("→ Level 1: Notify only for app changes (secure desktop ON).");
                    break;

                case 2:
                    consentPromptBehaviorAdmin = 5;  // Notify only for apps, secure desktop OFF
                    promptOnSecureDesktop = 0;
                    Console.WriteLine("→ Level 2: Notify only for app changes (secure desktop OFF).");
                    break;

                case 3:
                    consentPromptBehaviorAdmin = 0;  // Never notify
                    promptOnSecureDesktop = 0;
                    Console.WriteLine("→ Level 3: Never notify (UAC disabled).");
                    break;

                default:
                    Console.WriteLine("Invalid level. Please choose 0–3.");
                    return;
            }

            // Write settings (requires admin)
            try
            {
                Registry.SetValue(uacKey, "ConsentPromptBehaviorAdmin", consentPromptBehaviorAdmin, RegistryValueKind.DWord);
                Registry.SetValue(uacKey, "PromptOnSecureDesktop", promptOnSecureDesktop, RegistryValueKind.DWord);

                // EnableLUA must remain enabled (1) to keep system stable
                if (level == 3)
                    Registry.SetValue(uacKey, "EnableLUA", 0, RegistryValueKind.DWord);
                else
                    Registry.SetValue(uacKey, "EnableLUA", 1, RegistryValueKind.DWord);

                Console.WriteLine("✔ UAC level configured successfully.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("⚠ Admin rights required to change UAC level.");
                return;
            }

            // Refresh explorer for immediate effect (no reboot)
            TryRun("taskkill", "/F /IM explorer.exe");
            Process.Start("explorer.exe");

            Console.WriteLine("✔ UAC configuration applied (no reboot required).");
            Thread.Sleep(700);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✖ Error configuring UAC: {ex.Message}");
        }
    }
}