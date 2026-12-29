using System.Collections.Concurrent;
using System.Management;
using System.Runtime.Versioning;

namespace FixCore.HardwarePorts;

/// <summary>
/// Hoert ueber WMI auf das Einstecken und Entfernen von USB-Geraeten.
/// Nur unter Windows funktionsfaehig; auf anderen Betriebssystemen
/// wirft die Startmethode UnsupportedPlatformException.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsUsbPortMonitor : IPortMonitor, IDisposable
{
    private readonly ConcurrentDictionary<string, PortDevice> _connected = new();
    private readonly string _hostName;
    private ManagementEventWatcher? _connectWatcher;
    private ManagementEventWatcher? _disconnectWatcher;
    private bool _disposed;

    public WindowsUsbPortMonitor(string? hostName = null)
    {
        _hostName = hostName ?? Environment.MachineName;
    }

    public event EventHandler<PortEvent>? PortEventRaised;

    public IReadOnlyList<PortDevice> GetCurrentlyConnected()
        => _connected.Values.ToList();

    public Task StartAsync(CancellationToken ct = default)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("WindowsUsbPortMonitor laeuft nur unter Windows.");

        var connectQuery = new WqlEventQuery(
            "SELECT * FROM __InstanceCreationEvent WITHIN 2 " +
            "WHERE TargetInstance ISA 'Win32_PnPEntity'");
        var disconnectQuery = new WqlEventQuery(
            "SELECT * FROM __InstanceDeletionEvent WITHIN 2 " +
            "WHERE TargetInstance ISA 'Win32_PnPEntity'");

        _connectWatcher = new ManagementEventWatcher(connectQuery);
        _connectWatcher.EventArrived += (_, ev) => HandlePnPEvent(ev, PortEventKind.Connected);

        _disconnectWatcher = new ManagementEventWatcher(disconnectQuery);
        _disconnectWatcher.EventArrived += (_, ev) => HandlePnPEvent(ev, PortEventKind.Disconnected);

        _connectWatcher.Start();
        _disconnectWatcher.Start();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct = default)
    {
        _connectWatcher?.Stop();
        _disconnectWatcher?.Stop();
        return Task.CompletedTask;
    }

    private void HandlePnPEvent(EventArrivedEventArgs e, PortEventKind kind)
    {
        if (!OperatingSystem.IsWindows()) return;

        if (e.NewEvent["TargetInstance"] is not ManagementBaseObject target) return;

        var deviceId = target["DeviceID"]?.ToString() ?? Guid.NewGuid().ToString();
        var name = target["Name"]?.ToString() ?? "Unbekanntes Geraet";
        var manufacturer = target["Manufacturer"]?.ToString() ?? "Unbekannt";
        var pnpClass = target["PNPClass"]?.ToString();

        var device = new PortDevice(
            Id: deviceId,
            Vendor: manufacturer,
            Product: name,
            SerialNumber: ExtractSerial(deviceId),
            DeviceClass: MapClass(pnpClass),
            FirstSeenUtc: DateTime.UtcNow,
            LastSeenUtc: DateTime.UtcNow,
            KnownAs: null,
            Trust: PortTrust.New);

        if (kind == PortEventKind.Connected)
            _connected[deviceId] = device;
        else
            _connected.TryRemove(deviceId, out _);

        PortEventRaised?.Invoke(this, new PortEvent(
            Id: Guid.NewGuid().ToString("N"),
            DeviceId: deviceId,
            HostName: _hostName,
            Kind: kind,
            TimestampUtc: DateTime.UtcNow,
            Notes: device.PlainLanguage));
    }

    private static PortDeviceClass MapClass(string? pnpClass) => pnpClass switch
    {
        "DiskDrive" or "USB" => PortDeviceClass.MassStorage,
        "HIDClass" or "Keyboard" or "Mouse" => PortDeviceClass.HumanInterface,
        "Net" => PortDeviceClass.Network,
        "WPD" => PortDeviceClass.Smartphone,
        "Printer" => PortDeviceClass.Printer,
        "Camera" or "Image" => PortDeviceClass.Camera,
        "MEDIA" => PortDeviceClass.AudioVideo,
        "SCSIAdapter" => PortDeviceClass.CardReader,
        "Bluetooth" => PortDeviceClass.Bluetooth,
        _ => PortDeviceClass.Unknown
    };

    private static string? ExtractSerial(string deviceId)
    {
        var parts = deviceId.Split('\\');
        return parts.Length >= 3 ? parts[^1] : null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _connectWatcher?.Dispose();
        _disconnectWatcher?.Dispose();
        _disposed = true;
    }
}
