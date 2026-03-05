using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.Exceptions;

public class FileStorageException : BaseException
{
    public FileStorageException(string message, string className, string methodName)
        : base(
            $"File storage error: {message}",
            new ResponseType<object>
            {
                StatusCode = 500,
                Code = "FILE_STORAGE_ERROR",
                Errors = new Dictionary<string, string>
                {
                    { "FileStorage", $"File storage error: {message}" }
                }
            },
            className,
            methodName)
    {
    }
}
