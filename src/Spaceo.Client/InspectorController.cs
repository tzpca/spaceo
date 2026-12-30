using Godot;
using Spaceo.Sim;

namespace Spaceo.Client;

public partial class InspectorController : CanvasLayer
{
    private Main _main = null!;
    private PanelContainer _panel = null!;
    private Label _nameLabel = null!;
    private Label _ownerLabel = null!;
    private Label _oreRateLabel = null!;
    private VBoxContainer _fleetList = null!;
    private Button _buildButton = null!;

    public void Bind(Main main)
    {
        _main = main;
    }

    public override void _Ready()
    {
        _panel = new PanelContainer
        {
            Visible = false,
            AnchorLeft = 1,
            AnchorRight = 1,
            AnchorTop = 0,
            AnchorBottom = 1,
            OffsetLeft = -280,
            OffsetTop = 72,
            OffsetRight = -8,
            OffsetBottom = -8
        };
        AddChild(_panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        _panel.AddChild(margin);

        var column = new VBoxContainer();
        margin.AddChild(column);

        _nameLabel = new Label();
        _ownerLabel = new Label();
        _oreRateLabel = new Label();
        column.AddChild(_nameLabel);
        column.AddChild(_ownerLabel);
        column.AddChild(_oreRateLabel);
        column.AddChild(new Label { Text = "Stationed fleets" });

        _fleetList = new VBoxContainer();
        column.AddChild(_fleetList);

        _buildButton = new Button
        {
            Text = "Build Scout (50 Ore)",
            FocusMode = Control.FocusModeEnum.None
        };
        _buildButton.Pressed += () => _main.BuildScoutAtInspectedSystem();
        column.AddChild(_buildButton);
    }

    public void Render(SimulationSnapshot snapshot, string? inspectedSystemId, string? selectedFleetId)
    {
        if (inspectedSystemId is null)
        {
            _panel.Visible = false;
            return;
        }

        StarSystem? system = null;
        foreach (var candidate in snapshot.Systems)
        {
            if (candidate.Id == inspectedSystemId)
            {
                system = candidate;
                break;
            }
        }

        if (system is null)
        {
            _panel.Visible = false;
            return;
        }

        _panel.Visible = true;
        _nameLabel.Text = $"Name: {system.Name}";
        _ownerLabel.Text = $"Owner: {(system.Owner == Faction.Player ? "Player" : "Neutral")}";
        _oreRateLabel.Text = $"Ore Rate: {system.OrePerSecond}/sec";

        foreach (var child in _fleetList.GetChildren())
        {
            child.QueueFree();
        }

        var stationed = snapshot.Fleets
            .Where(f => !f.IsInTransit && f.CurrentSystemId == system.Id)
            .ToArray();
        if (stationed.Length == 0)
        {
            _fleetList.AddChild(new Label { Text = "None" });
        }
        else
        {
            foreach (var fleet in stationed)
            {
                if (fleet.Owner == Faction.Player)
                {
                    var button = new Button
                    {
                        Text = $"{fleet.Id}: {fleet.ShipCount} ships",
                        ToggleMode = true,
                        ButtonPressed = fleet.Id == selectedFleetId,
                        FocusMode = Control.FocusModeEnum.None
                    };
                    var fleetId = fleet.Id;
                    button.Pressed += () => _main.SelectFleet(fleetId);
                    _fleetList.AddChild(button);
                }
                else
                {
                    _fleetList.AddChild(new Label { Text = $"{fleet.Id}: {fleet.ShipCount} ships" });
                }
            }
        }

        _buildButton.Disabled = system.Owner != Faction.Player || snapshot.PlayerOre < GameSimulation.ShipCostOre;
    }
}
