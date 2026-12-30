using Godot;
using Spaceo.Sim;

namespace Spaceo.Client;

public partial class HudController : CanvasLayer
{
    private Main _main = null!;
    private Label _oreLabel = null!;
    private Label _tickLabel = null!;
    private Label _statusLabel = null!;
    private Button _pauseButton = null!;
    private Button _normalButton = null!;
    private Button _fastButton = null!;

    public void Bind(Main main)
    {
        _main = main;
    }

    public override void _Ready()
    {
        var root = new MarginContainer
        {
            AnchorRight = 1,
            OffsetLeft = 8,
            OffsetTop = 8,
            OffsetRight = -8
        };
        AddChild(root);

        var column = new VBoxContainer();
        root.AddChild(column);

        var bar = new HBoxContainer();
        column.AddChild(bar);

        _oreLabel = MakeLabel("Ore: 0");
        _tickLabel = MakeLabel("Tick: 0  0:00");
        bar.AddChild(_oreLabel);
        bar.AddChild(_tickLabel);

        _pauseButton = MakeButton("Pause", () => _main.ApplySpeed(SimSpeed.Paused));
        _normalButton = MakeButton("1x", () => _main.ApplySpeed(SimSpeed.Normal));
        _fastButton = MakeButton("2x", () => _main.ApplySpeed(SimSpeed.Fast));
        bar.AddChild(_pauseButton);
        bar.AddChild(_normalButton);
        bar.AddChild(_fastButton);
        bar.AddChild(MakeButton("+", () => _main.ZoomBy(1.1f)));
        bar.AddChild(MakeButton("-", () => _main.ZoomBy(1f / 1.1f)));

        _statusLabel = MakeLabel(string.Empty);
        column.AddChild(_statusLabel);
    }

    public void Render(SimulationSnapshot snapshot, string statusMessage)
    {
        _oreLabel.Text = $"Ore: {snapshot.PlayerOre}";
        var totalSeconds = snapshot.Tick / GameSimulation.TickRateHz;
        var minutes = totalSeconds / 60;
        var seconds = totalSeconds % 60;
        _tickLabel.Text = $"Tick: {snapshot.Tick}  {minutes}:{seconds:00}";
        _statusLabel.Text = statusMessage;
        Highlight(_pauseButton, snapshot.Speed == SimSpeed.Paused);
        Highlight(_normalButton, snapshot.Speed == SimSpeed.Normal);
        Highlight(_fastButton, snapshot.Speed == SimSpeed.Fast);
    }

    private static Label MakeLabel(string text)
    {
        return new Label
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private static Button MakeButton(string text, Action pressed)
    {
        var button = new Button
        {
            Text = text,
            ToggleMode = false,
            FocusMode = Control.FocusModeEnum.None
        };
        button.Pressed += pressed;
        return button;
    }

    private static void Highlight(Button button, bool active)
    {
        button.Modulate = active ? new Color(1f, 0.92f, 0.45f) : Colors.White;
    }
}
