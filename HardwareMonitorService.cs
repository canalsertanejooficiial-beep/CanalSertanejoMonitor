using LibreHardwareMonitor.Hardware;

namespace CanalSertanejoMonitor;

public sealed class HardwareMonitorService : IDisposable
{
    private readonly Computer _computer;

    public bool IsOpen { get; private set; }
    public string? StartupError { get; private set; }

    private readonly List<SensorInfo> _sensors = new();
    private readonly List<(SensorInfo Info, ISensor Sensor)> _bindings = new();

    public HardwareMonitorService()
    {
        _computer = new Computer
        {
            IsMotherboardEnabled = true,
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsStorageEnabled = true,
            IsNetworkEnabled = true,
            IsControllerEnabled = true,
            IsBatteryEnabled = true
        };
    }

    public void Start()
    {
        try
        {
            _computer.Open();
            IsOpen = true;
            DiscoverSensors();
            Update();
        }
        catch (Exception ex)
        {
            StartupError = ex.Message;
            IsOpen = false;
        }
    }

    private void DiscoverSensors()
    {
        _sensors.Clear();
        _bindings.Clear();
        foreach (var hw in _computer.Hardware)
        {
            Collect(hw);
        }
    }

    private void Collect(IHardware hw)
    {
        foreach (var sensor in hw.Sensors)
        {
            var info = new SensorInfo
            {
                HardwareName = hw.Name,
                HardwareType = hw.HardwareType.ToString(),
                SensorName = sensor.Name,
                Category = SensorCategoryMap.Map(sensor.SensorType),
                Path = sensor.Identifier.ToString()
            };
            _sensors.Add(info);
            _bindings.Add((info, sensor));
        }
        foreach (var sub in hw.SubHardware)
        {
            Collect(sub);
        }
    }

    public void Update()
    {
        if (!IsOpen) return;
        try
        {
            foreach (var hw in _computer.Hardware)
            {
                UpdateHardware(hw);
            }
        }
        catch
        {
            // leituras individuais podem falhar momentaneamente; tenta de novo no próximo ciclo
        }

        foreach (var (info, sensor) in _bindings)
        {
            try
            {
                info.Value = sensor.Value;
                info.Min = sensor.Min;
                info.Max = sensor.Max;
            }
            catch
            {
                // mantém último valor conhecido
            }
        }
    }

    private void UpdateHardware(IHardware hw)
    {
        hw.Update();
        foreach (var sub in hw.SubHardware) UpdateHardware(sub);
    }

    public IReadOnlyList<SensorInfo> GetSensors() => _sensors;

    public string BuildReport()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("==================================================");
        sb.AppendLine("  CANAL SERTANEJO - MONITOR DE HARDWARE");
        sb.AppendLine("  Relatório de Sensores");
        sb.AppendLine($"  Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine("==================================================");
        sb.AppendLine();

        if (!IsOpen)
        {
            sb.AppendLine("AVISO: sensores não inicializados.");
            if (!string.IsNullOrWhiteSpace(StartupError))
                sb.AppendLine("Erro: " + StartupError);
            sb.AppendLine();
        }

        var groups = _sensors
            .GroupBy(s => new { s.HardwareType, s.HardwareName })
            .OrderBy(g => g.Key.HardwareType)
            .ThenBy(g => g.Key.HardwareName);

        foreach (var g in groups)
        {
            sb.AppendLine($"[{g.Key.HardwareType}] {g.Key.HardwareName}");
            foreach (var s in g.OrderBy(x => x.CategoryLabel).ThenBy(x => x.SensorName))
            {
                sb.AppendLine($"  - {s.SensorName} ({s.CategoryLabel}): {s.DisplayValue}  | Mín: {s.DisplayMin}  | Máx: {s.DisplayMax}");
            }
            sb.AppendLine();
        }

        if (_sensors.Count == 0)
        {
            sb.AppendLine("Nenhum sensor encontrado nesta máquina.");
            sb.AppendLine("Dicas: execute como Administrador; atualize os drivers da placa-mãe; reinicie o PC.");
        }

        return sb.ToString();
    }

    public void Dispose()
    {
        try { _computer.Close(); } catch { }
    }
}
