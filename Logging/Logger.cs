using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Storage;

namespace Services;

public interface IAnalyticsService
{
    void Init();
    void TrackError(Exception ex, Dictionary<string, string> extraInfo);
    void TrackEvent(string v, Dictionary<string, string> eventInfo);
}

public interface IDataManager
{
    void CreateLogEntry(string? message);
    void CreateErrorLogEntry(string? message);
    void CreateWarningLogEntry(string? message);
    void CreateInfoLogEntry(string? message);
}

public static class Logger
{
    private static List<string>? _logs;

    // private static IAnalyticsService? analyticsService;

    public static List<string> Logs => _logs ??= [];

    // public static IAnalyticsService Analytics { get; set; }
    public static IDataManager? DataManager { get; set; }
    public static string? DeviceInfo { get; set; }

    public static string CLASS => "Class";
    public static string METHOD => "Method";
    public static string SEVERITY => "Severity";
    public static string DATA => "Data";
    public static string DEVICEINFO => "DeviceInfo";

    public static string? AppVersion { get; set; }

    public static bool Enabled { get; set; } = true;

    public static string? LastException { get; set; }

    public static int ExceptionCount { get; set; }

    public static void LogException(Exception ex, Dictionary<string, string> extraInfo, string route = "")
    {
        try
        {
            if (ex.InnerException != null) extraInfo.Add("InnerException", ex.InnerException.Message);

            if (Enabled)
            {
                DataManager?.CreateErrorLogEntry(ex.Message);
                DataManager?.CreateErrorLogEntry(ex.StackTrace);
            }

            extraInfo.Add(DEVICEINFO, GetDeviceInfo());
            Debug.WriteLine($"Exception: {ex.Message}");
            // Analytics.TrackError(ex, extraInfo);
        }
        catch (Exception ex2)
        {
            Debug.WriteLine(ex2.Message);
        }
    }

    public static void LogFileSystem(string rootPath)
    {
        // yep. gonna log the file name of every folder in our path.
        Trace($"Logging file system of {rootPath}");
        try
        {
            var files = Directory.GetFiles(rootPath);
            foreach (var file in files)
            {
                Trace($"  File: {file.Replace(rootPath, string.Empty)}");
            }
            var dirs = Directory.GetDirectories(rootPath);
            foreach (var dir in dirs)
            {
                Trace($"  Directory: {dir.Replace(rootPath, string.Empty)}");
                LogFileSystem(dir);
            }
        }
        catch (Exception ex)
        {
            LogException(ex);
        }
    }
    
    public static void LogException(Exception ex, [CallerMemberName] string? exceptionSource = null, string route = "", string ParentURL = "")
    {
        try
        {
            var extraInfo = new Dictionary<string, string> { { "ExceptionSource", $"{exceptionSource}" } };
            if (!string.IsNullOrWhiteSpace(ParentURL)) extraInfo.Add("ParentURL", ParentURL);
            Debug.WriteLine($"{exceptionSource} Exception: {ex.Message}");
            if (ex.InnerException != null) extraInfo.Add("InnerException", ex.InnerException.Message);

            if (Enabled)
            {
                DataManager?.CreateErrorLogEntry(ex.Message);
                DataManager?.CreateErrorLogEntry(ex.StackTrace);
            }


            extraInfo.Add(DEVICEINFO, GetDeviceInfo());
            // Analytics.TrackError(ex, extraInfo);
        }
        catch (Exception)
        {
        }
    }
    
    public static void Error(string message, [CallerMemberName] string? exceptionSource = null)
    {
        try
        {
            var extraInfo = new Dictionary<string, string> { { "ExceptionSource", $"{exceptionSource}" } };
            Debug.WriteLine($"{exceptionSource} Error: {message}");

            if (Enabled)
            {
                DataManager?.CreateErrorLogEntry(message);
            }


            extraInfo.Add(DEVICEINFO, GetDeviceInfo());
            // Analytics.TrackError(ex, extraInfo);
        }
        catch (Exception)
        {
        }
    }

    public static void LogException(string exceptionMessage, Exception innerException, string exceptionSource, string route = "")
    {
        try
        {
            var moreDetailedException = new Exception(exceptionMessage, innerException);
            LogException(moreDetailedException, exceptionSource, route);

            if (Enabled)
            {
                DataManager?.CreateErrorLogEntry(exceptionMessage);
                DataManager?.CreateErrorLogEntry(innerException.StackTrace);
            }
        }
        catch (Exception)
        {
        }
    }

    public static async void Trace(string Message, [CallerMemberName] string Area = "")
    {
        await Task.Yield();
        try
        {
            if (string.IsNullOrWhiteSpace(Message))
            {
                Write($" NULL TRACE -> {Area}");
                return;
            }

            if (Area != null) Message = $"{Area}->{Message}";

            if (Enabled)
            {
                DataManager?.CreateInfoLogEntry(Message);
            }

            Message = string.Format("{0:h:mm:ss.fff} {1}", DateTime.Now, Message);
            Write(Message);
        }
        catch (Exception ex)
        {
            Write($"Failed to write message '{Message}' due to exception {ex.Message}");
        }
    }

    public static void TraceOnce(string Message, [CallerMemberName] string Area = "")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Message))
            {
                Write($" NULL TRACE -> {Area}");
                return;
            }

            if (Area != null) Message = $"{Area}->{Message}";

            if (Enabled)
            {
                DataManager?.CreateInfoLogEntry(Message);
            }

            Message = string.Format("{0:h:mm:ss.fff} {1}", DateTime.Now, Message);
            Write(Message);
        }
        catch (Exception ex)
        {
            Write($"Failed to write message '{Message}' due to exception {ex.Message}");
        }
    }

    public static void Write(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Write(" NULL WRITE -> ");
            return;
        }

        Logs.Add(message);
        Debug.WriteLine(message);
    }

    public static void WriteOnce(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Write(" NULL WRITE -> ");
            return;
        }

        Logs.Add(message);
        Debug.WriteLine(message);
    }


    private static string GetDeviceInfo()
    {
        //return $"Model: {DeviceInfo.Model}, OSVer: {DeviceInfo.VersionString}";
        return DeviceInfo ?? string.Empty;
    }
}