using FluentValidation;
using Rail.Api.DTOs;

namespace Rail.Api.Validators
{
    public class TrainQueryParametersValidator : AbstractValidator<TrainQueryParameters>
    {
        public TrainQueryParametersValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 200);
            RuleFor(x => x.SortOrder).Must(x => x.Equals("asc", StringComparison.OrdinalIgnoreCase) || x.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("SortOrder must be 'asc' or 'desc'");
            RuleFor(x => x.SortBy).Must(x => new[] { "CreatedAt", "NormalizedIndex" }.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage("SortBy must be 'CreatedAt' or 'NormalizedIndex'");
            RuleFor(x => x)
                .Must(x => !x.FromDate.HasValue || !x.ToDate.HasValue || x.FromDate <= x.ToDate)
                .WithMessage("FromDate must be less than or equal to ToDate");
        }
    }
}


