namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public interface ILogSerilog<TSource>
    {
        void Information(string message, LogSource logSource, params object[] args);
        void Error(string message, Exception exception, LogSource logSource ,params object[] args);
        void Warning(string message, LogSource logSource,params object[] args);
        void Debug(string message, LogSource logSource,params object[] args);
    }
    public record LogSource
    {
        public string Source { get; set; }
        public string Method { get; set; }

        public LogSource(string source, string method)
        {
            Source = source;
            Method = method;
        }
        
    }
}