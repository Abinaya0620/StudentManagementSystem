namespace SMS.Infrastructure.Services;

public class Logger
{
    private const string LogFile = "app.log";

    public void Log(string message)
    {
        File.AppendAllText(
            LogFile,
            $"{DateTime.Now}: {message}{Environment.NewLine}");
    }
}