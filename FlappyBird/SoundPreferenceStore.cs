namespace FlappyBird;

internal sealed class SoundPreferenceStore(string path)
{
    public bool LoadMuted()
    {
        try
        {
            return bool.TryParse(File.ReadAllText(path), out bool muted) && muted;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void SaveMuted(bool muted)
    {
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(temporaryPath, muted.ToString());
            File.Move(temporaryPath, path, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // The in-memory preference still applies for this session.
        }
        finally
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // A failed cleanup must not interrupt the game.
            }
        }
    }
}
