namespace FixCore.HardwarePorts;

public enum PortDeviceClass
{
    Unknown,
    MassStorage,
    HumanInterface,
    Network,
    Smartphone,
    Printer,
    Camera,
    AudioVideo,
    CardReader,
    Bluetooth,
    Thunderbolt
}

public enum PortTrust
{
    Known,
    New,
    Blocked
}

public enum PortEventKind
{
    Connected,
    Disconnected,
    WriteBlocked,
    ReadStarted,
    PolicyApplied
}

public enum PolicyMode
{
    FullAccess,
    ReadOnly,
    ChargeOnly,
    BlockAll,
    Whitelist
}

public sealed record PortDevice(
    string Id,
    string Vendor,
    string Product,
    string? SerialNumber,
    PortDeviceClass DeviceClass,
    DateTime FirstSeenUtc,
    DateTime LastSeenUtc,
    string? KnownAs,
    PortTrust Trust)
{
    /// <summary>Alltagstext, der in der UI steht.</summary>
    public string PlainLanguage => DeviceClass switch
    {
        PortDeviceClass.MassStorage => $"USB-Speicher {Vendor} {Product}",
        PortDeviceClass.HumanInterface => $"Tastatur/Maus {Vendor} {Product}",
        PortDeviceClass.Smartphone => $"Handy {Vendor} {Product}",
        PortDeviceClass.Printer => $"Drucker {Vendor} {Product}",
        PortDeviceClass.Camera => $"Kamera {Vendor} {Product}",
        PortDeviceClass.CardReader => $"Kartenleser {Vendor} {Product}",
        PortDeviceClass.Bluetooth => $"Bluetooth-Geraet {Product}",
        PortDeviceClass.Thunderbolt => $"Thunderbolt-Geraet {Product}",
        _ => $"Geraet {Vendor} {Product}"
    };
}

public sealed record PortEvent(
    string Id,
    string DeviceId,
    string HostName,
    PortEventKind Kind,
    DateTime TimestampUtc,
    string? Notes);

public sealed record PortPolicy(
    string Id,
    string Scope,
    PolicyMode Mode,
    IReadOnlyList<string> WhitelistSerials,
    int AdminGraceMinutes = 0);
