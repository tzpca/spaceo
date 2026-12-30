using Godot;
using Spaceo.Sim;

namespace Spaceo.Client;

public partial class Main : Node
{
    private GameSimulation _simulation = null!;
    private SectorMapController _map = null!;
    private HudController _hud = null!;
    private InspectorController _inspector = null!;
    private SimSpeed _resumeSpeed = SimSpeed.Normal;
    private string? _selectedFleetId;
    private string? _inspectedSystemId;
    private string _statusMessage = string.Empty;

    public GameSimulation Simulation => _simulation;
    public string? SelectedFleetId => _selectedFleetId;
    public string? InspectedSystemId => _inspectedSystemId;
    public string StatusMessage => _statusMessage;

    public override void _Ready()
    {
        _simulation = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        _map = GetNode<SectorMapController>("SectorMap");
        _hud = GetNode<HudController>("Hud");
        _inspector = GetNode<InspectorController>("Inspector");
        _map.Bind(this);
        _hud.Bind(this);
        _inspector.Bind(this);
        RefreshViews();
    }

    public override void _Process(double delta)
    {
        _simulation.Step(delta);
        DrainAndApplyEvents();
        RefreshViews();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Space)
        {
            TogglePause();
            GetViewport().SetInputAsHandled();
        }
    }

    public void TogglePause()
    {
        var snapshot = _simulation.GetSnapshot();
        if (snapshot.Speed == SimSpeed.Paused)
        {
            ApplySpeed(_resumeSpeed == SimSpeed.Paused ? SimSpeed.Normal : _resumeSpeed);
        }
        else
        {
            _resumeSpeed = snapshot.Speed;
            ApplySpeed(SimSpeed.Paused);
        }
    }

    public void ApplySpeed(SimSpeed speed)
    {
        var result = _simulation.SetSpeed(speed);
        if (!result.Success)
        {
            _statusMessage = result.Message;
            return;
        }

        if (speed != SimSpeed.Paused)
        {
            _resumeSpeed = speed;
        }
    }

    public void SelectFleet(string fleetId)
    {
        _selectedFleetId = fleetId;
        var fleet = FindFleet(fleetId);
        if (fleet is not null && !fleet.IsInTransit)
        {
            _inspectedSystemId = fleet.CurrentSystemId;
        }
    }

    public void InspectSystem(string systemId)
    {
        _inspectedSystemId = systemId;
        if (_selectedFleetId is not null)
        {
            TryMoveSelectedFleet(systemId);
        }
    }

    public void TryMoveSelectedFleet(string targetSystemId)
    {
        if (_selectedFleetId is null)
        {
            return;
        }

        var result = _simulation.OrderFleetMove(_selectedFleetId, targetSystemId);
        if (!result.Success)
        {
            _statusMessage = result.Message;
        }
        else
        {
            _statusMessage = string.Empty;
        }
    }

    public void BuildScoutAtInspectedSystem()
    {
        if (_inspectedSystemId is null)
        {
            return;
        }

        var result = _simulation.BuildShip(_inspectedSystemId);
        _statusMessage = result.Success ? string.Empty : result.Message;
        DrainAndApplyEvents();
    }

    public void ZoomBy(float factor) => _map.ZoomBy(factor);

    private void DrainAndApplyEvents()
    {
        foreach (var simEvent in _simulation.DrainEvents())
        {
            if (simEvent.Type is SimEventType.FleetArrived or SimEventType.SystemClaimed)
            {
                if (_statusMessage == CommandMessages.FleetInTransit)
                {
                    _statusMessage = string.Empty;
                }
            }

            if (simEvent.Type == SimEventType.SystemClaimed && simEvent.SystemId is not null)
            {
                _inspectedSystemId ??= simEvent.SystemId;
            }
        }
    }

    private void RefreshViews()
    {
        var snapshot = _simulation.GetSnapshot();
        _map.Render(snapshot, _selectedFleetId);
        _hud.Render(snapshot, _statusMessage);
        _inspector.Render(snapshot, _inspectedSystemId, _selectedFleetId);
    }

    private Fleet? FindFleet(string fleetId)
    {
        foreach (var fleet in _simulation.GetSnapshot().Fleets)
        {
            if (fleet.Id == fleetId)
            {
                return fleet;
            }
        }

        return null;
    }
}
