using FixCore.HardwarePorts;
using Xunit;

namespace FixCore.HardwarePorts.Tests;

public class PortPolicyEngineTests
{
    private static PortDevice UsbStick(string? serial = "KINGSTON-123") => new(
        Id: "USB\\VID_0951&PID_1666\\" + (serial ?? ""),
        Vendor: "Kingston",
        Product: "DataTraveler",
        SerialNumber: serial,
        DeviceClass: PortDeviceClass.MassStorage,
        FirstSeenUtc: DateTime.UtcNow,
        LastSeenUtc: DateTime.UtcNow,
        KnownAs: null,
        Trust: PortTrust.New);

    private static PortDevice Keyboard() => new(
        Id: "HID\\VID_046D&PID_C31C\\KBD",
        Vendor: "Logitech",
        Product: "USB Keyboard",
        SerialNumber: "KBD-1",
        DeviceClass: PortDeviceClass.HumanInterface,
        FirstSeenUtc: DateTime.UtcNow,
        LastSeenUtc: DateTime.UtcNow,
        KnownAs: null,
        Trust: PortTrust.Known);

    private static PortPolicy Policy(PolicyMode mode, params string[] whitelist) =>
        new("test", "PerHost", mode, whitelist, AdminGraceMinutes: 0);

    [Fact]
    public void FullAccess_LaesstAllesZu()
    {
        var engine = new PortPolicyEngine();
        var d = engine.Decide(UsbStick(), Policy(PolicyMode.FullAccess));
        Assert.Equal(PortDecisionKind.Allow, d.Kind);
    }

    [Fact]
    public void ReadOnly_SperrtNurMassStorageSchreiben()
    {
        var engine = new PortPolicyEngine();
        var usb = engine.Decide(UsbStick(), Policy(PolicyMode.ReadOnly));
        Assert.Equal(PortDecisionKind.ReadOnly, usb.Kind);

        var kbd = engine.Decide(Keyboard(), Policy(PolicyMode.ReadOnly));
        Assert.Equal(PortDecisionKind.Allow, kbd.Kind);
    }

    [Fact]
    public void ChargeOnly_SperrtDatenGeraete()
    {
        var engine = new PortPolicyEngine();
        var d = engine.Decide(UsbStick(), Policy(PolicyMode.ChargeOnly));
        Assert.Equal(PortDecisionKind.ChargeOnly, d.Kind);
    }

    [Fact]
    public void BlockAll_LaesstTastaturZu()
    {
        var engine = new PortPolicyEngine();
        var kbd = engine.Decide(Keyboard(), Policy(PolicyMode.BlockAll));
        Assert.Equal(PortDecisionKind.Allow, kbd.Kind);

        var usb = engine.Decide(UsbStick(), Policy(PolicyMode.BlockAll));
        Assert.Equal(PortDecisionKind.Block, usb.Kind);
    }

    [Fact]
    public void Whitelist_LaesstNurBekannteSeriennummerZu()
    {
        var engine = new PortPolicyEngine();
        var whitelisted = engine.Decide(UsbStick("KNOWN-42"),
            Policy(PolicyMode.Whitelist, "KNOWN-42"));
        Assert.Equal(PortDecisionKind.Allow, whitelisted.Kind);

        var stranger = engine.Decide(UsbStick("STRANGER-999"),
            Policy(PolicyMode.Whitelist, "KNOWN-42"));
        Assert.Equal(PortDecisionKind.Block, stranger.Kind);
    }

    [Fact]
    public void Whitelist_OhneSeriennummer_IstBlockiert()
    {
        var engine = new PortPolicyEngine();
        var d = engine.Decide(UsbStick(serial: null),
            Policy(PolicyMode.Whitelist, "KNOWN-42"));
        Assert.Equal(PortDecisionKind.Block, d.Kind);
    }

    [Fact]
    public void PlainLanguage_ErklaertGeraeteartInAlltagssprache()
    {
        var stick = UsbStick();
        Assert.Contains("USB-Speicher", stick.PlainLanguage);
        Assert.Contains("Kingston", stick.PlainLanguage);

        var kbd = Keyboard();
        Assert.Contains("Tastatur", kbd.PlainLanguage);
    }
}
