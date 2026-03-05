using FluentValidation;
using TalkingAppMvp.APP.Report.Application.Features.Export.Queries_Commands;

namespace TalkingAppMvp.APP.Report.Application.Features.Export.Validators;

public class ExportExcelCommandValidator : AbstractValidator<ExportExcelCommand>
{
    public ExportExcelCommandValidator()
    {
        RuleFor(x => x.ExportType)
            .NotEmpty().WithMessage("ExportType is required")
            .MaximumLength(100).WithMessage("ExportType must not exceed 100 characters");

        RuleFor(x => x.RequestedByUserId)
            .NotEmpty().WithMessage("RequestedByUserId is required");

        RuleFor(x => x.Parameters)
            .NotNull().WithMessage("Parameters cannot be null");
    }
}










