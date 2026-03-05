namespace TalkingAppMvp.App.Shared.Domain.Exceptions
{
    public class ResponseType<T> where T : class
    {
        public T? Datas { get; set; }
        public int StatusCode { get; set; }
        public Dictionary<string, string>? Errors { get; set; }
        public string Code { get; set; }
        public DateTime ResponseTime { get; set; } = DateTime.UtcNow;

        public static ResponseType<T> Success(T data, int statusCode = 200, string code = "Success")
        {
            return new ResponseType<T>
            {
                Datas = data,
                StatusCode = statusCode,
                Code = code,
                ResponseTime = DateTime.UtcNow
            };
        }

        public static ResponseType<T> Failure(Dictionary<string, string> errors, int statusCode = 400, string code = "Error")
        {
            return new ResponseType<T>
            {
                Errors = errors,
                StatusCode = statusCode,
                Code = code,
                ResponseTime = DateTime.UtcNow
            };
        }
    }
}