using UnityEngine;

namespace REPX.Helpers;

internal static class Log
{
    private static readonly object _lock = new();
    private const string LogFileName = "REPX.log";
    private static string LogFilePath => Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath, LogFileName);
    internal static void Clear()
    {
        lock (_lock)
        {
            File.WriteAllText(LogFilePath, string.Empty);
        }
    }
    internal static void LogInfo(string info, string tag = "Log")
    {
        lock (_lock)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logEntry = $"[{timestamp}][{tag}]: {info}{Environment.NewLine}";

            File.AppendAllText(LogFilePath, logEntry);
        }
    }
    internal static void LogWarning(string info) => LogInfo(info, "Warning");
    internal static void LogError(string info) => LogInfo(info, "Error");
    internal static void LogError(Exception ex) => LogInfo(ex.ToString(), "Error");
}
