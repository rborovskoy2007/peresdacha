using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;
using StudyTimer.Core;

namespace StudyTimer.WPF;

public partial class MainWindow : Window
{
    private readonly AppData _data = SettingsService.Load();
    private readonly PomodoroEngine _engine;
    private readonly SoundService _sound = new();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(250) };

    public MainWindow()
    {
        _engine = new PomodoroEngine(_data);
        InitializeComponent();
        WorkBox.Text = _data.WorkMinutes.ToString();
        ShortBox.Text = _data.ShortMinutes.ToString();
        LongBox.Text = _data.LongMinutes.ToString();
        RefreshTasks();
        _timer.Tick += (_, _) => Tick();
        _timer.Start();
        Loaded += (_, _) => Tick();
        Closed += (_, _) => { _timer.Stop(); _sound.Stop(); SettingsService.Save(_data); };
    }

    private void Tick()
    {
        if (_engine.Tick(TaskList.SelectedItem as TaskItem))
        {
            RefreshTasks();
            SettingsService.Save(_data);
            _sound.Play(_data.SoundPath);
            MessageBox.Show("Этап завершён. Дальше: " + _engine.Phase);
            _sound.Stop();
        }
        Ring.Show(_engine.Progress, _engine.Text);
        StatusText.Text = $"{_engine.Phase} • всего помидоров: {_data.TotalDone}";
    }

    private void Start_Click(object s, RoutedEventArgs e) { _engine.Start(); Tick(); }
    private void Pause_Click(object s, RoutedEventArgs e) { _engine.Pause(); Tick(); }
    private void Reset_Click(object s, RoutedEventArgs e) { _engine.Reset(); Tick(); }
    private void Stop_Click(object s, RoutedEventArgs e) => _sound.Stop();

    private void Add_Click(object s, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text)) return;
        var category = (string)((ComboBoxItem)CategoryBox.SelectedItem).Content;
        _data.Tasks.Add(new TaskItem { Title = TitleBox.Text.Trim(), Category = category });
        TitleBox.Clear();
        RefreshTasks();
        TaskList.SelectedIndex = _data.Tasks.Count - 1;
        SettingsService.Save(_data);
    }

    private void Delete_Click(object s, RoutedEventArgs e)
    {
        if (TaskList.SelectedItem is not TaskItem t) return;
        _data.Tasks.Remove(t);
        RefreshTasks();
        SettingsService.Save(_data);
    }

    private void Sound_Click(object s, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter = "WAV (*.wav)|*.wav" };
        if (d.ShowDialog() != true) return;
        _data.SoundPath = d.FileName;
        SettingsService.Save(_data);
    }

    private void Save_Click(object s, RoutedEventArgs e)
    {
        if (!Valid(WorkBox, out var w) || !Valid(ShortBox, out var sh) || !Valid(LongBox, out var l))
        {
            MessageBox.Show("Введите минуты от 1 до 120");
            return;
        }
        (_data.WorkMinutes, _data.ShortMinutes, _data.LongMinutes) = (w, sh, l);
        if (!_engine.Running) _engine.Reset();
        SettingsService.Save(_data);
        Tick();
    }

    private static bool Valid(TextBox box, out int value) =>
        int.TryParse(box.Text, out value) && value is >= 1 and <= 120;

    private void RefreshTasks()
    {
        var index = TaskList.SelectedIndex;
        TaskList.ItemsSource = null;
        TaskList.ItemsSource = _data.Tasks;
        if (_data.Tasks.Count > 0) TaskList.SelectedIndex = Math.Clamp(index, 0, _data.Tasks.Count - 1);
    }
}
