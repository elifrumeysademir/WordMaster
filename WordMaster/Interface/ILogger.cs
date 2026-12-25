using System;

namespace WordMaster.Interface
{
    public enum LogLevel { Info, Warning, Error }

    /// <summary>
    /// Uygulama olaylarını ve hataları kaydeden servis
    /// </summary>
    public interface ILogger
    {
        void Write(LogLevel level, string message, Exception exception = null);
    }
}
