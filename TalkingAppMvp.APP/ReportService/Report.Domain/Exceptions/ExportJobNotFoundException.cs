using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.Exceptions;

public class ExportJobNotFoundException : BaseException
{
    public ExportJobNotFoundException(Guid exportJobId, string className, string methodName)
        : base(
            $"Export job with ID {exportJobId} not found",
            new ResponseType<object>
            {
                StatusCode = 404,
                Code = "EXPORT_JOB_NOT_FOUND",
                Errors = new Dictionary<string, string>
                {
                    { "ExportJobId", $"Export job with ID {exportJobId} not found" }
                }
            },
            className,
            methodName)
    {
    }
}
