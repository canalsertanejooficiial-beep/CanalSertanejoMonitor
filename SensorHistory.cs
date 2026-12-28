namespace CanalSertanejoMonitor;

public sealed class SensorHistory
{
    private readonly Queue<float?> _values = new();
    private readonly int _capacity;

    public SensorHistory(int capacity = 120) => _capacity = capacity;

    public void Push(float? value)
    {
        _values.Enqueue(value);
        while (_values.Count > _capacity) _values.Dequeue();
    }

    public IReadOnlyList<float?> Values => _values.ToList();
    public void Clear() => _values.Clear();
}
