using System.Reflection;
using TimeExpired.Exceptions;

namespace TimeExpired.Extensions;

public static class FileLoggerExtension
{
    private static readonly string LogFilePath = Path.Combine(
    Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".",
    "TimeExpiration_log.txt");


    public static void WriteDateTime(DateTime dateTime)
    {
        try
        {
            string logEntry = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            throw new TimeExpirationException("Failed to write datetime to log.", ex);
        }
    }


    public static DateTime? ReadLastDateTime()
    {
        try
        {
            if (!File.Exists(LogFilePath))
                return null;


            string? lastLine = null;
            using (var fs = new FileStream(LogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                while (!sr.EndOfStream)
                {
                    lastLine = sr.ReadLine();
                }
            }


            if (string.IsNullOrWhiteSpace(lastLine))
                return null;


            if (DateTime.TryParse(lastLine.Trim(), out var result))
                return result;


            return null;
        }
        catch (Exception ex)
        {
            throw new TimeExpirationException("Failed to read last datetime from log.", ex);
        }
    }
}

