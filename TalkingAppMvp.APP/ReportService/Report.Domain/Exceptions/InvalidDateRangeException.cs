using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.Exceptions;

public class InvalidDateRangeException : BaseException
{
    public InvalidDateRangeException(DateTime startDate, DateTime endDate, string className, string methodName)
        : base(
            $"Invalid date range: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}",
            new ResponseType<object>
            {
                StatusCode = 400,
                Code = "INVALID_DATE_RANGE",
                Errors = new Dictionary<string, string>
                {
                    { "DateRange", $"Start date ({startDate:yyyy-MM-dd}) must be before or equal to end date ({endDate:yyyy-MM-dd})" }
                }
            },
            className,
            methodName)
    {
    }
}
