using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.Exceptions;

public class ReportNotFoundException : BaseException
{
    public ReportNotFoundException(Guid reportId, string className, string methodName)
        : base(
            $"Report with ID {reportId} not found",
            new ResponseType<object>
            {
                StatusCode = 404,
                Code = "REPORT_NOT_FOUND",
                Errors = new Dictionary<string, string>
                {
                    { "ReportId", $"Report with ID {reportId} not found" }
                }
            },
            className,
            methodName)
    {
    }
}
