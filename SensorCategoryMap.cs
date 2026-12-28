using LibreHardwareMonitor.Hardware;

namespace CanalSertanejoMonitor;

public static class SensorCategoryMap
{
    public static SensorCategory Map(SensorType t) => t switch
    {
        SensorType.Temperature => SensorCategory.Temperature,
        SensorType.Fan => SensorCategory.Fan,
        SensorType.Voltage => SensorCategory.Voltage,
        SensorType.Current => SensorCategory.Current,
        SensorType.Power => SensorCategory.Power,
        SensorType.Clock => SensorCategory.Clock,
        SensorType.Load => SensorCategory.Load,
        SensorType.Data => SensorCategory.Data,
        SensorType.Level => SensorCategory.Level,
        SensorType.Throughput => SensorCategory.Throughput,
        SensorType.SmallData => SensorCategory.SmallData,
        SensorType.Factor => SensorCategory.Factor,
        SensorType.Control => SensorCategory.Control,
        _ => SensorCategory.Other
    };
}
