using TalkingAppMvp.APP.Report.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.ValueObjects;

public class DateRange
{
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    private DateRange() { }

    public DateRange(DateTime startDate, DateTime endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
        Validate();
    }

    public void Validate()
    {
        if (StartDate > EndDate)
        {
            throw new InvalidDateRangeException(
                StartDate,
                EndDate,
                nameof(DateRange),
                nameof(Validate));
        }
    }

    public int GetDayCount()
    {
        return (EndDate - StartDate).Days + 1;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not DateRange other)
            return false;

        return StartDate == other.StartDate && EndDate == other.EndDate;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StartDate, EndDate);
    }
}
