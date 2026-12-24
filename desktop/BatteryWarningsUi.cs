namespace TallyPager;

internal sealed partial class MainWindow
{
    private const int CriticalBattery = 15;
    private const int DefaultEventBattery = 50;
    private readonly HashSet<string> firstBatteryReadings = new(StringComparer.Ordinal);
    private readonly Queue<string> startupBatteryWarnings = new();
    private readonly Label batteryWarningText = Notice();
    private TableLayoutPanel batteryWarningBanner = null!;
    private int eventBattery = DefaultEventBattery;

    private Control CreateBatteryWarningBanner()
    {
        batteryWarningBanner = new TableLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 2,
            Padding = new Padding(6), BackColor = Color.FromArgb(255, 242, 207), Visible = false
        };
        batteryWarningBanner.ColumnStyles.Add(new(SizeType.Percent, 100));
        batteryWarningBanner.ColumnStyles.Add(new(SizeType.AutoSize));
        batteryWarningText.AccessibleName = "Akkuwarnung beim Verbinden";
        batteryWarningText.ForeColor = Color.FromArgb(92, 48, 0);
        batteryWarningText.Anchor = AnchorStyles.Left;
        batteryWarningBanner.Controls.Add(batteryWarningText, 0, 0);
        batteryWarningBanner.SizeChanged += (_, _) =>
            batteryWarningText.MaximumSize = new Size(Math.Max(180, batteryWarningBanner.ClientSize.Width - 155), 0);
        batteryWarningBanner.Controls.Add(Action("Schließen", (_, _) =>
        {
            if (startupBatteryWarnings.Count > 0) startupBatteryWarnings.Dequeue();
            ShowStartupBatteryWarning();
        }), 1, 0);
        return batteryWarningBanner;
    }

    private void AddBatteryWarningSettings(TableLayoutPanel grid)
    {
        string path = Path.Combine(core.StorageDirectory, "event-battery.json");
        try
        {
            if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out int saved) && saved is >= CriticalBattery and <= 100)
                eventBattery = saved;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }

        var threshold = new NumericUpDown { Minimum = CriticalBattery, Maximum = 100, Value = eventBattery };
        threshold.ValueChanged += (_, _) =>
        {
            eventBattery = (int)threshold.Value;
            try { ProfileStore.Write(path, eventBattery); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                chatStatus.Text = "Der Akku-Richtwert konnte nicht gespeichert werden.";
            }
        };
        Row(grid, "Startakku-Richtwert (%)", threshold);
    }

    private void ShowStartupBatteryWarning()
    {
        batteryWarningText.Text = startupBatteryWarnings.TryPeek(out string? warning)
            ? warning + (startupBatteryWarnings.Count > 1 ? $" · {startupBatteryWarnings.Count - 1} weitere" : "")
            : "";
        batteryWarningBanner.Visible = warning is not null;
    }

    private string UpdateBattery(PagerStatus status, DataGridViewCell cell, bool flash)
    {
        int? battery = status.Online ? status.Battery : null;
        bool critical = battery is >= 0 and <= CriticalBattery;
        if (battery is int reported && firstBatteryReadings.Add(status.Id) && reported < eventBattery)
        {
            string warning = $"Akku vor Veranstaltung · {status.Name} meldet {reported} %. Richtwert {eventBattery} %. Bitte vor dem Einsatz laden oder wechseln.";
            startupBatteryWarnings.Enqueue(warning);
            ShowStartupBatteryWarning();
            core.Diagnostics.Add(status.Name, "Niedriger Akku beim Verbinden", $"{reported} % · Richtwert {eventBattery} %");
        }

        var background = critical ? (flash ? Color.Firebrick : Color.MistyRose) : Color.Empty;
        var foreground = critical ? (flash ? Color.White : Color.Maroon) : Color.Empty;
        cell.Style.BackColor = cell.Style.SelectionBackColor = background;
        cell.Style.ForeColor = cell.Style.SelectionForeColor = foreground;
        cell.ToolTipText = critical ? "Kritischer Akkustand" : "";
        return battery is int value ? (critical ? $"! {value} %" : $"{value} %") : "—";
    }
}
