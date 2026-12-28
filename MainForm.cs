using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace CanalSertanejoMonitor;

public sealed class MainForm : Form
{
    private readonly HardwareMonitorService _service = new();
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly ListBox _sensorList = new();
    private readonly TextBox _detailBox = new();
    private readonly SensorChart _chart = new();
    private readonly Label _statusLabel = new();
    private readonly Label _countLabel = new();
    private readonly Button _refreshBtn = new();
    private readonly Button _reportBtn = new();
    private readonly Button _copyBtn = new();
    private readonly ComboBox _filterBox = new();
    private readonly ComboBox _intervalBox = new();
    private readonly CheckBox _pauseCheck = new();

    private SensorInfo? _selected;
    private bool _updatingUi;

    public MainForm()
    {
        Text = "Canal Sertanejo — Monitor de Hardware";
        Width = 1080;
        Height = 700;
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(32, 32, 36);
        ForeColor = Color.FromArgb(235, 235, 240);
        Font = new Font("Segoe UI", 9.5f);

        BuildUi();
        WireEvents();

        _service.Start();
        if (!_service.IsOpen)
        {
            MessageBox.Show(
                "Não foi possível iniciar a leitura de sensores.\r\n\r\n" +
                (_service.StartupError ?? "Erro desconhecido") +
                "\r\n\r\nDicas:\r\n• Execute como Administrador (o programa já pede elevação).\r\n• Feche outros programas de monitoramento (HWiNFO, MSI Afterburner etc.).\r\n• Reinicie o PC e tente novamente.",
                "Canal Sertanejo Monitor",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        RefreshSensors();
        _timer.Start();
    }

    private void BuildUi()
    {
        // ---------- TOP BAR ----------
        var top = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(24, 24, 28) };

        var title = new Label
        {
            Text = "🌡️  CANAL SERTANEJO — MONITOR DE HARDWARE",
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 204, 113),
            AutoSize = true,
            Location = new Point(16, 10)
        };
        var subtitle = new Label
        {
            Text = "Todos os sensores da placa-mãe, CPU, GPU, ventoinhas, SSD/HD, RAM e rede — lidos automaticamente.",
            ForeColor = Color.FromArgb(170, 170, 180),
            AutoSize = true,
            Location = new Point(18, 42)
        };

        _statusLabel.AutoSize = true;
        _statusLabel.Location = new Point(18, 64);
        _statusLabel.ForeColor = Color.FromArgb(255, 193, 7);

        _countLabel.AutoSize = true;
        _countLabel.Location = new Point(520, 64);
        _countLabel.ForeColor = Color.FromArgb(170, 170, 180);

        _refreshBtn.Text = "↻  Atualizar agora";
        _refreshBtn.Location = new Point(880, 12);
        _refreshBtn.Size = new Size(180, 34);
        StyleButton(_refreshBtn, Color.FromArgb(46, 204, 113));

        _reportBtn.Text = "📄  Salvar relatório (.txt)";
        _reportBtn.Location = new Point(880, 52);
        _reportBtn.Size = new Size(180, 34);
        StyleButton(_reportBtn, Color.FromArgb(52, 152, 219));

        top.Controls.Add(title);
        top.Controls.Add(subtitle);
        top.Controls.Add(_statusLabel);
        top.Controls.Add(_countLabel);
        top.Controls.Add(_refreshBtn);
        top.Controls.Add(_reportBtn);

        // ---------- TOOLBAR ----------
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(28, 28, 32) };

        var filterLabel = new Label { Text = "Filtrar:", AutoSize = true, Location = new Point(16, 12) };
        _filterBox.Location = new Point(70, 8);
        _filterBox.Width = 220;
        _filterBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _filterBox.Items.AddRange(new object[]
        {
            "Todos os sensores",
            "🌡️ Temperaturas",
            "🌀 Ventoinhas (RPM)",
            "⚡ Voltagens",
            "🔌 Potência / Corrente",
            "⏱️ Clocks",
            "📊 Carga / Uso",
            "💾 Armazenamento",
            "🌐 Rede",
            "Placa-mãe",
            "CPU",
            "GPU",
            "RAM / Memória",
            "SSD / HD",
            "Bateria / Outros"
        });
        _filterBox.SelectedIndex = 0;

        var intervalLabel = new Label { Text = "Atualização:", AutoSize = true, Location = new Point(320, 12) };
        _intervalBox.Location = new Point(415, 8);
        _intervalBox.Width = 120;
        _intervalBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _intervalBox.Items.AddRange(new object[] { "0,5 s", "1 s", "2 s", "5 s", "10 s" });
        _intervalBox.SelectedIndex = 1;

        _pauseCheck.Text = "Pausar";
        _pauseCheck.AutoSize = true;
        _pauseCheck.Location = new Point(560, 11);
        _pauseCheck.ForeColor = Color.FromArgb(235, 235, 240);

        _copyBtn.Text = "Copiar relatório";
        _copyBtn.Location = new Point(880, 7);
        _copyBtn.Size = new Size(180, 30);
        StyleButton(_copyBtn, Color.FromArgb(155, 89, 182));

        toolbar.Controls.Add(filterLabel);
        toolbar.Controls.Add(_filterBox);
        toolbar.Controls.Add(intervalLabel);
        toolbar.Controls.Add(_intervalBox);
        toolbar.Controls.Add(_pauseCheck);
        toolbar.Controls.Add(_copyBtn);

        // ---------- LEFT: LIST ----------
        var leftPanel = new Panel { Dock = DockStyle.Left, Width = 560, BackColor = Color.FromArgb(32, 32, 36) };
        _sensorList.Dock = DockStyle.Fill;
        _sensorList.BackColor = Color.FromArgb(24, 24, 28);
        _sensorList.ForeColor = Color.FromArgb(235, 235, 240);
        _sensorList.BorderStyle = BorderStyle.None;
        _sensorList.Font = new Font("Consolas", 10f);
        leftPanel.Controls.Add(_sensorList);

        var splitter = new Splitter { Dock = DockStyle.Left, Width = 6, BackColor = Color.FromArgb(46, 204, 113) };

        // ---------- RIGHT: CHART + DETAIL ----------
        var rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 32, 36), Padding = new Padding(12) };

        var chartTitle = new Label
        {
            Text = "📈 Gráfico ao vivo do sensor selecionado",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 8)
        };

        _chart.Location = new Point(12, 38);
        _chart.Width = 460;
        _chart.Height = 150;

        var detailTitle = new Label
        {
            Text = "Detalhes do sensor",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 202)
        };

        _detailBox.Location = new Point(12, 232);
        _detailBox.Width = 460;
        _detailBox.Height = 190;
        _detailBox.Multiline = true;
        _detailBox.ReadOnly = true;
        _detailBox.ScrollBars = ScrollBars.Vertical;
        _detailBox.BackColor = Color.FromArgb(24, 24, 28);
        _detailBox.ForeColor = Color.FromArgb(235, 235, 240);
        _detailBox.Font = new Font("Consolas", 10f);
        _detailBox.BorderStyle = BorderStyle.None;

        rightPanel.Controls.Add(chartTitle);
        rightPanel.Controls.Add(_chart);
        rightPanel.Controls.Add(detailTitle);
        rightPanel.Controls.Add(_detailBox);

        // alerts box
        var alertTitle = new Label
        {
            Text = "⚠️ Alertas de temperatura",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 436)
        };
        var alertBox = new TextBox
        {
            Location = new Point(12, 466),
            Width = 460,
            Height = 90,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(24, 24, 28),
            ForeColor = Color.FromArgb(255, 193, 7),
            Font = new Font("Consolas", 9.5f),
            BorderStyle = BorderStyle.None,
            Text = "Nenhum alerta no momento. Temperaturas acima de 80 °C (CPU/GPU) ou 70 °C (SSD) aparecem aqui."
        };
        alertTitle.Name = "alertTitle";
        alertBox.Name = "alertBox";
        rightPanel.Controls.Add(alertTitle);
        rightPanel.Controls.Add(alertBox);

        // footer note
        var footer = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 26,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(140, 140, 150),
            Text = "  Dica: clique em um sensor na lista para ver o gráfico.  •  Execute como Administrador para ler todos os sensores da placa-mãe."
        };

        Controls.Add(rightPanel);
        Controls.Add(splitter);
        Controls.Add(leftPanel);
        Controls.Add(toolbar);
        Controls.Add(top);
        Controls.Add(footer);

        _timer.Interval = 1000;
    }

    private void WireEvents()
    {
        _timer.Tick += (s, e) =>
        {
            if (_pauseCheck.Checked) return;
            _service.Update();
            RefreshSensors();
        };

        _refreshBtn.Click += (s, e) =>
        {
            _service.Update();
            RefreshSensors();
        };

        _filterBox.SelectedIndexChanged += (s, e) => RefreshSensors();
        _sensorList.SelectedIndexChanged += (s, e) =>
        {
            _selected = _sensorList.SelectedItem as SensorInfo;
            _chart.Clear();
            UpdateDetail();
        };

        _intervalBox.SelectedIndexChanged += (s, e) =>
        {
            _timer.Interval = _intervalBox.SelectedIndex switch
            {
                0 => 500,
                1 => 1000,
                2 => 2000,
                3 => 5000,
                _ => 10000
            };
        };

        _reportBtn.Click += (s, e) =>
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Salvar relatório de sensores",
                Filter = "Arquivo de texto (*.txt)|*.txt",
                FileName = "relatorio-sensores-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dlg.FileName, _service.BuildReport(), Encoding.UTF8);
                MessageBox.Show("Relatório salvo em:\r\n" + dlg.FileName, "Canal Sertanejo Monitor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        _copyBtn.Click += (s, e) =>
        {
            Clipboard.SetText(_service.BuildReport());
            MessageBox.Show("Relatório copiado para a área de transferência.", "Canal Sertanejo Monitor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        FormClosed += (s, e) =>
        {
            _timer.Stop();
            _service.Dispose();
        };

        Resize += (s, e) =>
        {
            // mantém gráfico e detalhes proporcionais
            int w = Math.Max(300, ClientSize.Width - 560 - 24);
            _chart.Width = w;
            _detailBox.Width = w;
            var alert = Controls.Find("alertBox", true).FirstOrDefault() as Control;
            if (alert != null) alert.Width = w;
        };
    }

    private static void StyleButton(Button b, Color bg)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = bg;
        b.ForeColor = Color.White;
        b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
    }

    private void RefreshSensors()
    {
        if (_updatingUi) return;
        _updatingUi = true;
        try
        {
            var all = _service.GetSensors();

            // sincroniza valores atuais da biblioteca
            SyncValues();

            var filtered = ApplyFilter(all).ToList();

            int selIndex = _sensorList.SelectedIndex;
            string? selPath = (_sensorList.SelectedItem as SensorInfo)?.Path;

            _sensorList.BeginUpdate();
            _sensorList.Items.Clear();
            foreach (var s in filtered)
            {
                _sensorList.Items.Add(s);
            }
            _sensorList.EndUpdate();

            // restaura seleção
            if (!string.IsNullOrEmpty(selPath))
            {
                for (int i = 0; i < _sensorList.Items.Count; i++)
                {
                    if ((_sensorList.Items[i] as SensorInfo)?.Path == selPath)
                    {
                        _sensorList.SelectedIndex = i;
                        break;
                    }
                }
            }
            else if (_sensorList.Items.Count > 0 && selIndex < 0)
            {
                _sensorList.SelectedIndex = 0;
            }

            _countLabel.Text = $"Sensores encontrados: {all.Count}  •  Exibindo: {filtered.Count}";
            _statusLabel.Text = _service.IsOpen
                ? "● Sensores ativos — atualizando automaticamente"
                : "● Erro ao iniciar sensores: " + (_service.StartupError ?? "");

            _selected = _sensorList.SelectedItem as SensorInfo;
            if (_selected != null)
            {
                _chart.LineColor = _selected.Category switch
                {
                    SensorCategory.Temperature => Color.FromArgb(231, 76, 60),
                    SensorCategory.Fan => Color.FromArgb(52, 152, 219),
                    SensorCategory.Voltage => Color.FromArgb(241, 196, 15),
                    SensorCategory.Load => Color.FromArgb(46, 204, 113),
                    _ => Color.FromArgb(155, 89, 182)
                };
                _chart.UnitLabel = _selected.CategoryLabel;
                _chart.Push(_selected.Value);
            }

            UpdateDetail();
            UpdateAlerts(filtered);
        }
        finally
        {
            _updatingUi = false;
        }
    }

    private void SyncValues()
    {
        // Os valores são lidos diretamente dos objetos ISensor via serviço;
        // aqui apenas garantimos que a lista exibida reflete o estado atual.
    }

    private IEnumerable<SensorInfo> ApplyFilter(IReadOnlyList<SensorInfo> all)
    {
        string f = _filterBox.SelectedItem?.ToString() ?? "Todos os sensores";
        return f switch
        {
            "🌡️ Temperaturas" => all.Where(s => s.Category == SensorCategory.Temperature),
            "🌀 Ventoinhas (RPM)" => all.Where(s => s.Category == SensorCategory.Fan),
            "⚡ Voltagens" => all.Where(s => s.Category == SensorCategory.Voltage),
            "🔌 Potência / Corrente" => all.Where(s => s.Category is SensorCategory.Power or SensorCategory.Current),
            "⏱️ Clocks" => all.Where(s => s.Category == SensorCategory.Clock),
            "📊 Carga / Uso" => all.Where(s => s.Category == SensorCategory.Load),
            "💾 Armazenamento" => all.Where(s => s.HardwareType.Contains("Storage", StringComparison.OrdinalIgnoreCase)),
            "🌐 Rede" => all.Where(s => s.HardwareType.Contains("Network", StringComparison.OrdinalIgnoreCase)),
            "Placa-mãe" => all.Where(s => s.HardwareType.Contains("Motherboard", StringComparison.OrdinalIgnoreCase)),
            "CPU" => all.Where(s => s.HardwareType.Contains("Cpu", StringComparison.OrdinalIgnoreCase)),
            "GPU" => all.Where(s => s.HardwareType.Contains("Gpu", StringComparison.OrdinalIgnoreCase)),
            "RAM / Memória" => all.Where(s => s.HardwareType.Contains("Memory", StringComparison.OrdinalIgnoreCase)),
            "SSD / HD" => all.Where(s => s.HardwareType.Contains("Storage", StringComparison.OrdinalIgnoreCase)),
            "Bateria / Outros" => all.Where(s => !(s.HardwareType.Contains("Motherboard", StringComparison.OrdinalIgnoreCase)
                || s.HardwareType.Contains("Cpu", StringComparison.OrdinalIgnoreCase)
                || s.HardwareType.Contains("Gpu", StringComparison.OrdinalIgnoreCase)
                || s.HardwareType.Contains("Memory", StringComparison.OrdinalIgnoreCase)
                || s.HardwareType.Contains("Storage", StringComparison.OrdinalIgnoreCase)
                || s.HardwareType.Contains("Network", StringComparison.OrdinalIgnoreCase))),
            _ => all
        };
    }

    private void UpdateDetail()
    {
        if (_selected == null)
        {
            _detailBox.Text = "Selecione um sensor na lista para ver os detalhes.";
            return;
        }
        var s = _selected;
        _detailBox.Text =
            $"Hardware:   {s.HardwareName}  [{s.HardwareType}]\r\n" +
            $"Sensor:     {s.SensorName}\r\n" +
            $"Tipo:       {s.CategoryLabel}\r\n" +
            $"Valor atual:{s.DisplayValue}\r\n" +
            $"Mínimo:     {s.DisplayMin}\r\n" +
            $"Máximo:     {s.DisplayMax}\r\n" +
            $"Caminho:    {s.Path}\r\n\r\n" +
            "Dica: o gráfico ao vivo acima mostra a evolução deste sensor.";
    }

    private void UpdateAlerts(IEnumerable<SensorInfo> filtered)
    {
        var alertBox = Controls.Find("alertBox", true).FirstOrDefault() as TextBox;
        if (alertBox == null) return;

        var hot = filtered
            .Where(s => s.Category == SensorCategory.Temperature && s.Value.HasValue)
            .Where(s =>
            {
                float limit = s.HardwareType.Contains("Storage", StringComparison.OrdinalIgnoreCase) ? 70f : 80f;
                return s.Value!.Value >= limit;
            })
            .OrderByDescending(s => s.Value!.Value)
            .ToList();

        if (hot.Count == 0)
        {
            alertBox.Text = "✅ Nenhum alerta. Todas as temperaturas dentro do normal (CPU/GPU < 80 °C, SSD < 70 °C).";
            alertBox.ForeColor = Color.FromArgb(46, 204, 113);
        }
        else
        {
            var sb = new StringBuilder();
            foreach (var s in hot)
            {
                sb.AppendLine($"⚠️ {s.HardwareName} — {s.SensorName}: {s.DisplayValue}");
            }
            sb.Append("Verifique a ventilação, pasta térmica e se as ventoinhas estão girando.");
            alertBox.Text = sb.ToString();
            alertBox.ForeColor = Color.FromArgb(255, 193, 7);
        }
    }

    // Formata cada item da lista
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _sensorList.DrawMode = DrawMode.OwnerDrawFixed;
        _sensorList.DrawItem += (s, ev) =>
        {
            ev.DrawBackground();
            if (ev.Index < 0 || ev.Index >= _sensorList.Items.Count) return;
            var item = _sensorList.Items[ev.Index] as SensorInfo;
            if (item == null) return;

            bool selected = (ev.State & DrawItemState.Selected) == DrawItemState.Selected;
            var bg = selected ? Color.FromArgb(46, 204, 113) : Color.FromArgb(24, 24, 28);
            using var brush = new SolidBrush(bg);
            ev.Graphics.FillRectangle(brush, ev.Bounds);

            var textColor = selected ? Color.White : Color.FromArgb(235, 235, 240);
            using var font = new Font("Consolas", 10f);
            using var tb = new SolidBrush(textColor);

            string left = $"{item.HardwareName} — {item.SensorName}";
            string right = item.DisplayValue;
            var size = ev.Graphics.MeasureString(right, font);
            ev.Graphics.DrawString(left, font, tb, ev.Bounds.X + 6, ev.Bounds.Y + 3);
            ev.Graphics.DrawString(right, font, tb, ev.Bounds.Right - size.Width - 10, ev.Bounds.Y + 3);
            ev.DrawFocusRectangle();
        };
    }
}
