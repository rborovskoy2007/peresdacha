using System.Media;

namespace StudyTimer.Core;

public class SoundService
{
    private SoundPlayer? _player;

    public void Play(string? path)
    {
        Stop();
        try
        {
            if (File.Exists(path)) { _player = new SoundPlayer(path); _player.PlayLooping(); return; }
        }
        catch (Exception e) when (e is InvalidOperationException or IOException) { }
        SystemSounds.Exclamation.Play();
    }

    public void Stop() { _player?.Stop(); _player?.Dispose(); _player = null; }
}
