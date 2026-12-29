namespace FixCore.HardwarePorts;

public interface IPortMonitor
{
    event EventHandler<PortEvent> PortEventRaised;
    IReadOnlyList<PortDevice> GetCurrentlyConnected();
    Task StartAsync(CancellationToken ct = default);
    Task StopAsync(CancellationToken ct = default);
}
