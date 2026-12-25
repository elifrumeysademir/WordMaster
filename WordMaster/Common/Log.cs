using System;
using System.IO;
using System.Text;
using WordMaster.Interface;

namespace WordMaster.Common
{
    /// <summary>
    /// Günlük log dosyasına yazar: %LOCALAPPDATA%\WordMaster\Logs\yyyy-MM-dd.log
    /// Log yazılamazsa uygulama etkilenmez.
    /// </summary>
    public class FileLogger : ILogger
    {
        private readonly object _sync = new object();
        private readonly string _folder;

        public FileLogger() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WordMaster", "Logs"))
        {
        }

        public FileLogger(string folder)
        {
            _folder = folder;
        }

        public string Folder { get { return _folder; } }

        public void Write(LogLevel level, string message, Exception exception = null)
        {
            try
            {
                StringBuilder line = new StringBuilder();
                line.Append(DateTime.Now.ToString("HH:mm:ss.fff")).Append(" [").Append(level.ToString().ToUpperInvariant()).Append("] ");
                if (SCurrentUser.UserID > 0) line.Append("(user ").Append(SCurrentUser.UserID).Append(") ");
                line.Append(message);
                if (exception != null) line.AppendLine().Append("    ").Append(exception.GetType().Name).Append(": ").Append(exception.ToString().Replace(Environment.NewLine, Environment.NewLine + "    "));
                line.AppendLine();

                lock (_sync)
                {
                    Directory.CreateDirectory(_folder);
                    File.AppendAllText(Path.Combine(_folder, DateTime.Now.ToString("yyyy-MM-dd") + ".log"), line.ToString(), Encoding.UTF8);
                }
            }
            catch (Exception)
            {
                // Loglama uygulamayı asla durdurmamalı
            }
        }
    }

    /// <summary>
    /// Uygulamanın her yerinden kullanılan log noktası. Varsayılan dosyaya yazar; testte değiştirilebilir.
    /// </summary>
    public static class Log
    {
        private static ILogger _current = new FileLogger();

        public static ILogger Current
        {
            get { return _current; }
            set { _current = value ?? new FileLogger(); }
        }

        public static void Info(string message) { _current.Write(LogLevel.Info, message); }

        public static void Warning(string message, Exception exception = null) { _current.Write(LogLevel.Warning, message, exception); }

        public static void Error(string message, Exception exception = null) { _current.Write(LogLevel.Error, message, exception); }
    }
}
