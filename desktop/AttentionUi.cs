namespace TallyPager;

internal sealed partial class MainWindow
{
    private void AddAttentionControls(TableLayoutPanel grid)
    {
        var attention = SetupSection(grid, "Aufmerksamkeit");
        var style = Choices();
        style.Items.AddRange(["Gelber Indikator rechts", "Ganzer Bildschirm gelb"]);
        style.SelectedIndex = 0;
        style.SelectedIndexChanged += (_, _) => core.FullScreenAttention = style.SelectedIndex == 1;
        Row(attention, "Anzeige", style);
        var automatic = new CheckBox { Text = "Bei neuem Chat blinken", AutoSize = true };
        automatic.CheckedChanged += (_, _) => core.AttentionOnChat = automatic.Checked;
        var confirm = new CheckBox { Text = "Bestätigung mit großer Taste A anfordern", AutoSize = true };
        confirm.CheckedChanged += (_, _) => core.AttentionRequiresAck = confirm.Checked;
        Full(attention, automatic);
        Full(attention, confirm);
        var status = Notice();
        core.AttentionAcknowledged += name => status.Text = $"{name} hat das Aufmerksamkeitssignal bestätigt.";
        Full(attention, Buttons(Action("Aufmerksamkeit senden", (_, _) =>
        {
            int sent = core.SignalAttention(SelectedIds());
            status.Text = sent == 0 ? "Erreichbaren Pager mit unterstützter Firmware auswählen." :
                $"Aufmerksamkeitssignal an {sent} Pager gesendet.";
        })));
        Full(attention, status);
    }
}
