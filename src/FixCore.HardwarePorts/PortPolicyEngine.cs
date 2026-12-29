namespace FixCore.HardwarePorts;

/// <summary>
/// Entscheidet anhand der aktiven Richtlinie und des Geraetes, ob ein
/// gerade eingestecktes Geraet voll zugelassen, nur gelesen, nur geladen
/// oder blockiert werden darf. Die Durchsetzung selbst (Registry,
/// Device Install Restrictions) passiert ausserhalb — diese Klasse ist
/// reine Logik, ohne Seiteneffekte, damit sie leicht testbar bleibt.
/// </summary>
public sealed class PortPolicyEngine
{
    public PortDecision Decide(PortDevice device, PortPolicy policy)
    {
        switch (policy.Mode)
        {
            case PolicyMode.FullAccess:
                return new PortDecision(PortDecisionKind.Allow, "Vollzugriff");

            case PolicyMode.ReadOnly:
                return device.DeviceClass == PortDeviceClass.MassStorage
                    ? new PortDecision(PortDecisionKind.ReadOnly,
                        "Schreibzugriff fuer USB-Speicher aus")
                    : new PortDecision(PortDecisionKind.Allow,
                        "Nicht-Speicher-Geraet, ReadOnly nicht wirksam");

            case PolicyMode.ChargeOnly:
                return device.DeviceClass is PortDeviceClass.MassStorage
                    or PortDeviceClass.Smartphone
                    or PortDeviceClass.HumanInterface
                    or PortDeviceClass.Camera
                    or PortDeviceClass.CardReader
                    ? new PortDecision(PortDecisionKind.ChargeOnly,
                        "Nur Laden, keine Datenverbindung")
                    : new PortDecision(PortDecisionKind.Block,
                        "Datenfaehige Geraete in ChargeOnly immer blockiert");

            case PolicyMode.BlockAll:
                return device.DeviceClass == PortDeviceClass.HumanInterface
                    ? new PortDecision(PortDecisionKind.Allow,
                        "Tastatur/Maus immer erlaubt")
                    : new PortDecision(PortDecisionKind.Block, "Komplett gesperrt");

            case PolicyMode.Whitelist:
                if (!string.IsNullOrWhiteSpace(device.SerialNumber)
                    && policy.WhitelistSerials.Contains(device.SerialNumber))
                {
                    return new PortDecision(PortDecisionKind.Allow,
                        "Seriennummer auf Whitelist");
                }
                return new PortDecision(PortDecisionKind.Block,
                    "Nicht auf Whitelist");

            default:
                return new PortDecision(PortDecisionKind.Block, "Unbekannter Modus");
        }
    }
}

public enum PortDecisionKind { Allow, ReadOnly, ChargeOnly, Block }

public sealed record PortDecision(PortDecisionKind Kind, string Reason);
