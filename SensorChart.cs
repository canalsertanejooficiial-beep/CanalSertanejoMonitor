using System.Drawing.Drawing2D;

namespace CanalSertanejoMonitor;

public sealed class SensorChart : Control
{
    private readonly Queue<float?> _values = new();
    private readonly int _capacity = 120;

    public Color LineColor { get; set; } = Color.FromArgb(46, 204, 113);
    public string? UnitLabel { get; set; }

    public SensorChart()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        DoubleBuffered = true;
        Height = 90;
    }

    public void Push(float? value)
    {
        _values.Enqueue(value);
        while (_values.Count > _capacity) _values.Dequeue();
        Invalidate();
    }

    public void Clear()
    {
        _values.Clear();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(24, 24, 28));

        // grade
        using var gridPen = new Pen(Color.FromArgb(55, 55, 62));
        for (int i = 1; i < 4; i++)
        {
            float y = Height * i / 4f;
            g.DrawLine(gridPen, 0, y, Width, y);
        }

        var pts = _values.Where(v => v.HasValue).Select(v => v!.Value).ToList();
        if (pts.Count < 2)
        {
            using var f = new Font("Segoe UI", 9f);
            using var b = new SolidBrush(Color.FromArgb(160, 160, 170));
            g.DrawString("Aguardando dados...", f, b, 10, 10);
            return;
        }

        float min = pts.Min();
        float max = pts.Max();
        if (Math.Abs(max - min) < 0.0001f) { max = min + 1f; }
        float pad = (max - min) * 0.15f;
        min -= pad; max += pad;

        var list = _values.ToList();
        using var pen = new Pen(LineColor, 2f);
        using var brush = new SolidBrush(Color.FromArgb(40, LineColor));

        var points = new List<PointF>();
        for (int i = 0; i < list.Count; i++)
        {
            var v = list[i];
            if (!v.HasValue) continue;
            float x = Width - 4 - (list.Count - 1 - i) * ((Width - 8f) / Math.Max(1, _capacity - 1));
            float y = Height - 6 - ((v.Value - min) / (max - min)) * (Height - 12);
            points.Add(new PointF(x, y));
        }

        if (points.Count >= 2)
        {
            // preenchimento
            var fill = new List<PointF>(points);
            fill.Add(new PointF(points[^1].X, Height - 2));
            fill.Add(new PointF(points[0].X, Height - 2));
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(fill.ToArray());
                g.FillPath(brush, path);
            }
            g.DrawLines(pen, points.ToArray());
        }

        using var font = new Font("Segoe UI", 8f);
        using var tb = new SolidBrush(Color.FromArgb(200, 200, 210));
        string label = $"máx {max:0.#}  •  mín {min:0.#}" + (UnitLabel != null ? $" {UnitLabel}" : "");
        g.DrawString(label, font, tb, 8, 6);
    }
}
