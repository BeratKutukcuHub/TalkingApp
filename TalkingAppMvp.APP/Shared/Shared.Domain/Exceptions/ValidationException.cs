namespace TalkingAppMvp.App.Shared.Domain.Exceptions
{
    public sealed class ValidationException : BaseException
    {
    public ValidationException(Dictionary<string, string> errors, string source, string method) 
        : base("Validation Exception", new ResponseType<object> {
            StatusCode = 400,
            Code = "VALIDATION_ERROR",
            Errors = errors
        }, source, method)
    { }
    }
}