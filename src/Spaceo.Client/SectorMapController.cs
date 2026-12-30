using Godot;
using Spaceo.Sim;

namespace Spaceo.Client;

public partial class SectorMapController : Node2D
{
    private const float MinZoom = 0.5f;
    private const float MaxZoom = 2.5f;
    private const float SystemHitRadius = 28f;
    private const float FleetHitRadius = 18f;
    private const float PanSpeed = 420f;

    private Main _main = null!;
    private Camera2D _camera = null!;
    private SimulationSnapshot? _snapshot;
    private string? _selectedFleetId;
    private bool _panning;
    private Vector2 _lastPanMouse;

    public void Bind(Main main)
    {
        _main = main;
        _camera = GetNode<Camera2D>("Camera2D");
        _camera.Enabled = true;
        if (_camera.Zoom == Vector2.Zero)
        {
            _camera.Zoom = new Vector2(0.9f, 0.9f);
        }
    }

    public void Render(SimulationSnapshot snapshot, string? selectedFleetId)
    {
        _snapshot = snapshot;
        _selectedFleetId = selectedFleetId;
        QueueRedraw();
    }

    public void ZoomBy(float factor)
    {
        var next = Mathf.Clamp(_camera.Zoom.X * factor, MinZoom, MaxZoom);
        _camera.Zoom = new Vector2(next, next);
    }

    public override void _Process(double delta)
    {
        var pan = Vector2.Zero;
        if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left))
        {
            pan.X -= 1;
        }

        if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right))
        {
            pan.X += 1;
        }

        if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up))
        {
            pan.Y -= 1;
        }

        if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down))
        {
            pan.Y += 1;
        }

        if (pan != Vector2.Zero)
        {
            _camera.Position += pan.Normalized() * PanSpeed * (float)delta / _camera.Zoom.X;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex is MouseButton.Right or MouseButton.Middle)
            {
                _panning = mouseButton.Pressed;
                _lastPanMouse = mouseButton.Position;
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.WheelUp && mouseButton.Pressed)
            {
                ZoomBy(1.1f);
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.WheelDown && mouseButton.Pressed)
            {
                ZoomBy(1f / 1.1f);
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
            {
                HandleLeftClick(GetGlobalMousePosition());
                GetViewport().SetInputAsHandled();
            }
        }
        else if (@event is InputEventMouseMotion motion && _panning)
        {
            var delta = motion.Position - _lastPanMouse;
            _camera.Position -= delta / _camera.Zoom.X;
            _lastPanMouse = motion.Position;
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(-4000, -4000, 8000, 8000), new Color(0.05f, 0.07f, 0.12f));
        if (_snapshot is null)
        {
            return;
        }

        var systems = _snapshot.Systems.ToDictionary(s => s.Id, StringComparer.Ordinal);
        foreach (var lane in _snapshot.Lanes)
        {
            var from = systems[lane.FromSystemId];
            var to = systems[lane.ToSystemId];
            DrawLine(new Vector2((float)from.X, (float)from.Y), new Vector2((float)to.X, (float)to.Y), new Color(0.55f, 0.62f, 0.75f), 2f);
        }

        foreach (var system in _snapshot.Systems)
        {
            DrawSystem(system, CountStationedPlayerShips(system.Id));
        }

        foreach (var fleet in _snapshot.Fleets)
        {
            DrawFleet(fleet, systems);
        }
    }

    private void HandleLeftClick(Vector2 world)
    {
        if (_snapshot is null)
        {
            return;
        }

        var systems = _snapshot.Systems.ToDictionary(s => s.Id, StringComparer.Ordinal);
        foreach (var fleet in _snapshot.Fleets)
        {
            if (fleet.Owner != Faction.Player)
            {
                continue;
            }

            var position = FleetWorldPosition(fleet, systems);
            if (position.DistanceTo(world) <= FleetHitRadius)
            {
                _main.SelectFleet(fleet.Id);
                return;
            }
        }

        foreach (var system in _snapshot.Systems)
        {
            var position = new Vector2((float)system.X, (float)system.Y);
            if (position.DistanceTo(world) <= SystemHitRadius)
            {
                _main.InspectSystem(system.Id);
                return;
            }
        }
    }

    private void DrawSystem(StarSystem system, int stationedShips)
    {
        var center = new Vector2((float)system.X, (float)system.Y);
        var fill = new Color(0.18f, 0.22f, 0.32f);
        var stroke = new Color(0.92f, 0.94f, 0.98f);

        if (system.Owner == Faction.Player)
        {
            DrawCircle(center, 18f, fill);
            DrawArc(center, 18f, 0, Mathf.Tau, 48, stroke, 2f);
            DrawArc(center, 23f, 0, Mathf.Tau, 48, stroke, 2f);
            DrawLabel(center + new Vector2(0, -40), "[PLAYER]");
        }
        else
        {
            var diamond = new[]
            {
                center + new Vector2(0, -20),
                center + new Vector2(20, 0),
                center + new Vector2(0, 20),
                center + new Vector2(-20, 0)
            };
            DrawColoredPolygon(diamond, new Color(0.08f, 0.1f, 0.16f));
            DrawPolyline(new[] { diamond[0], diamond[1], diamond[2], diamond[3], diamond[0] }, stroke, 2f);
            DrawLabel(center + new Vector2(0, -40), "[NEUTRAL]");
        }

        DrawLabel(center + new Vector2(0, 40), system.Name);
        if (stationedShips > 0)
        {
            DrawLabel(center + new Vector2(-36, 6), stationedShips.ToString());
        }
    }

    private void DrawFleet(Fleet fleet, IReadOnlyDictionary<string, StarSystem> systems)
    {
        var position = FleetWorldPosition(fleet, systems);
        var chevron = new[]
        {
            position + new Vector2(12, 0),
            position + new Vector2(-8, -8),
            position + new Vector2(-4, 0),
            position + new Vector2(-8, 8)
        };
        DrawColoredPolygon(chevron, new Color(0.95f, 0.82f, 0.28f));
        DrawPolyline(new[] { chevron[0], chevron[1], chevron[2], chevron[3], chevron[0] }, new Color(0.1f, 0.1f, 0.12f), 1.5f);
        if (_selectedFleetId == fleet.Id)
        {
            DrawArc(position, 16f, 0, Mathf.Tau, 32, new Color(1f, 1f, 1f), 2f);
        }
    }

    private void DrawLabel(Vector2 position, string text)
    {
        var font = ThemeDB.FallbackFont;
        var size = font.GetStringSize(text, HorizontalAlignment.Left, -1, 14);
        DrawString(font, position - new Vector2(size.X / 2f, 0), text, HorizontalAlignment.Left, -1, 14, Colors.White);
    }

    private int CountStationedPlayerShips(string systemId)
    {
        if (_snapshot is null)
        {
            return 0;
        }

        var total = 0;
        foreach (var fleet in _snapshot.Fleets)
        {
            if (fleet.Owner == Faction.Player && !fleet.IsInTransit && fleet.CurrentSystemId == systemId)
            {
                total += fleet.ShipCount;
            }
        }

        return total;
    }

    private Vector2 FleetWorldPosition(Fleet fleet, IReadOnlyDictionary<string, StarSystem> systems)
    {
        var current = systems[fleet.CurrentSystemId];
        var origin = new Vector2((float)current.X, (float)current.Y);
        if (!fleet.IsInTransit || fleet.TargetSystemId is null)
        {
            var index = StationedFleetIndex(fleet);
            return origin + new Vector2(44f, -8f + index * 22f);
        }

        var target = systems[fleet.TargetSystemId];
        var destination = new Vector2((float)target.X, (float)target.Y);
        return origin.Lerp(destination, (float)fleet.TravelProgress);
    }

    private int StationedFleetIndex(Fleet fleet)
    {
        if (_snapshot is null)
        {
            return 0;
        }

        var index = 0;
        foreach (var candidate in _snapshot.Fleets)
        {
            if (candidate.Owner != Faction.Player ||
                candidate.IsInTransit ||
                candidate.CurrentSystemId != fleet.CurrentSystemId)
            {
                continue;
            }

            if (candidate.Id == fleet.Id)
            {
                return index;
            }

            index += 1;
        }

        return 0;
    }
}
