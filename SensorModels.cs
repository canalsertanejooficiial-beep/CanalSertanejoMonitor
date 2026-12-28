namespace CanalSertanejoMonitor;

public enum SensorCategory
{
    Temperature,
    Fan,
    Voltage,
    Current,
    Power,
    Clock,
    Load,
    Data,
    Level,
    Throughput,
    SmallData,
    Factor,
    Control,
    Other
}

public sealed class SensorInfo
{
    public required string HardwareName { get; init; }
    public required string HardwareType { get; init; }
    public required string SensorName { get; init; }
    public required SensorCategory Category { get; init; }
    public float? Value { get; set; }
    public float? Min { get; set; }
    public float? Max { get; set; }
    public string Unit { get; init; } = "";
    public string Path { get; init; } = "";

    public string CategoryLabel => Category switch
    {
        SensorCategory.Temperature => "Temperatura",
        SensorCategory.Fan => "Ventoinha (RPM)",
        SensorCategory.Voltage => "Voltagem",
        SensorCategory.Current => "Corrente",
        SensorCategory.Power => "Potência",
        SensorCategory.Clock => "Clock",
        SensorCategory.Load => "Carga / Uso",
        SensorCategory.Data => "Dados (GB)",
        SensorCategory.Level => "Nível",
        SensorCategory.Throughput => "Rede / Vazão",
        SensorCategory.SmallData => "Dados pequenos",
        SensorCategory.Factor => "Fator",
        SensorCategory.Control => "Controle PWM",
        _ => "Outro"
    };

    public string DisplayValue => Value.HasValue ? Format(Value.Value) : "—";
    public string DisplayMin => Min.HasValue ? Format(Min.Value) : "—";
    public string DisplayMax => Max.HasValue ? Format(Max.Value) : "—";

    private string Format(float v)
    {
        return Category switch
        {
            SensorCategory.Temperature => v.ToString("0.0") + " °C",
            SensorCategory.Fan => ((int)Math.Round(v)).ToString("N0") + " RPM",
            SensorCategory.Voltage => v.ToString("0.000") + " V",
            SensorCategory.Current => v.ToString("0.00") + " A",
            SensorCategory.Power => v.ToString("0.0") + " W",
            SensorCategory.Clock => v.ToString("0") + " MHz",
            SensorCategory.Load or SensorCategory.Level or SensorCategory.Control => v.ToString("0.0") + " %",
            SensorCategory.Data => v.ToString("0.00") + " GB",
            SensorCategory.SmallData => v.ToString("0.00") + " MB",
            SensorCategory.Throughput => FormatThroughput(v),
            _ => v.ToString("0.00")
        };
    }

    private static string FormatThroughput(float v)
    {
        if (v >= 1_000_000_000f) return (v / 1_000_000_000f).ToString("0.00") + " GB/s";
        if (v >= 1_000_000f) return (v / 1_000_000f).ToString("0.00") + " MB/s";
        if (v >= 1_000f) return (v / 1_000f).ToString("0.00") + " KB/s";
        return v.ToString("0") + " B/s";
    }
}
