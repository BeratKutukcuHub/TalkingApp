using System.Net;

namespace TalkingAppMvp.App.Shared.Domain.Exceptions
{
    public abstract class BaseException : Exception
    {
        public ResponseType<object> Response;
        public string Source { get; set; }
        public string Method { get; set; }
        public BaseException(string message, ResponseType<object> response,
        string source, string method) : base(message)
        {
            Response = response;
            Source = source;
            Method = method;
        }
    }
}