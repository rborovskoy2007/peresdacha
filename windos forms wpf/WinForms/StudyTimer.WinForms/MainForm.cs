using StudyTimer.Core;

namespace StudyTimer.WinForms;

public class MainForm : Form
{
    private readonly AppData _data = SettingsService.Load();
    private readonly PomodoroEngine _engine;
    private readonly SoundService _sound = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 250 };
    private readonly ProgressRingControl _ring = new();
    private readonly Label _status = new() { AutoSize = true };
    private readonly TextBox _title = new() { Width = 220, PlaceholderText = "Новая задача" };
    private readonly ComboBox _category = new() { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ListBox _list = new() { Width = 440, Height = 220 };

    public MainForm()
    {
        _engine = new PomodoroEngine(_data);
        Text = "Учебный таймер — Роман Боровской, РПО 11/25";
        ClientSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(24, 24, 36);
        ForeColor = Color.White;

        var left = Panel(DockStyle.Left, 340);
        left.Controls.AddRange(new Control[] { _ring, _status,
            Button("Старт", () => _engine.Start()), Button("Пауза", () => _engine.Pause()),
            Button("Сброс", () => _engine.Reset()), Button("Стоп звук", () => _sound.Stop()) });

        _category.Items.AddRange(new object[] { "Учёба", "Работа" });
        _category.SelectedIndex = 0;
        var right = Panel(DockStyle.Fill, 0);
        right.Controls.AddRange(new Control[] { _title, _category, Button("Добавить", AddTask), _list,
            Button("Удалить", DeleteTask), Button("Выбрать WAV", ChooseSound) });
        Minutes(right, "Фокус", _data.WorkMinutes, v => _data.WorkMinutes = v);
        Minutes(right, "Перерыв", _data.ShortMinutes, v => _data.ShortMinutes = v);
        Minutes(right, "Длинный", _data.LongMinutes, v => _data.LongMinutes = v);
        Controls.Add(right);
        Controls.Add(left);

        _timer.Tick += (_, _) => Tick();
        _timer.Start();
        RefreshTasks();
        Tick();
        FormClosed += (_, _) => { _sound.Stop(); SettingsService.Save(_data); };
    }

    private static FlowLayoutPanel Panel(DockStyle dock, int width) =>
        new() { Dock = dock, Width = width, Padding = new Padding(12) };

    private Button Button(string text, Action action)
    {
        var b = new Button { Text = text, AutoSize = true, BackColor = Color.SlateBlue, FlatStyle = FlatStyle.Flat };
        b.Click += (_, _) => { action(); Tick(); };
        return b;
    }

    private void Minutes(Control panel, string text, int value, Action<int> set)
    {
        var box = new NumericUpDown { Minimum = 1, Maximum = 120, Value = Math.Clamp(value, 1, 120), Width = 60 };
        box.ValueChanged += (_, _) => { set((int)box.Value); if (!_engine.Running) _engine.Reset(); };
        panel.Controls.Add(new Label { Text = text + ", мин", AutoSize = true });
        panel.Controls.Add(box);
    }

    private void Tick()
    {
        if (_engine.Tick(_list.SelectedItem as TaskItem))
        {
            RefreshTasks();
            SettingsService.Save(_data);
            _sound.Play(_data.SoundPath);
            MessageBox.Show("Этап завершён. Дальше: " + _engine.Phase);
            _sound.Stop();
        }
        _ring.Show(_engine.Progress, _engine.Text);
        _status.Text = $"{_engine.Phase} • всего помидоров: {_data.TotalDone}";
    }

    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(_title.Text)) return;
        _data.Tasks.Add(new TaskItem { Title = _title.Text.Trim(), Category = _category.Text });
        _title.Clear();
        RefreshTasks();
        _list.SelectedIndex = _list.Items.Count - 1;
        SettingsService.Save(_data);
    }

    private void DeleteTask()
    {
        if (_list.SelectedItem is not TaskItem t) return;
        _data.Tasks.Remove(t);
        RefreshTasks();
        SettingsService.Save(_data);
    }

    private void ChooseSound()
    {
        using var d = new OpenFileDialog { Filter = "WAV (*.wav)|*.wav" };
        if (d.ShowDialog() != DialogResult.OK) return;
        _data.SoundPath = d.FileName;
        SettingsService.Save(_data);
    }

    private void RefreshTasks()
    {
        var index = _list.SelectedIndex;
        _list.Items.Clear();
        foreach (var t in _data.Tasks) _list.Items.Add(t);
        if (_list.Items.Count > 0) _list.SelectedIndex = Math.Clamp(index, 0, _list.Items.Count - 1);
    }
}
