using FluentValidation;
using FluentValidation;
using MediatR;
using MortgageService.Domain.Entities;

namespace MortgageService.Application;

public record SubmitApplicationCommand(
    string ApplicantFullName, decimal IncomeAnnual, decimal PropertyValue, decimal DownPayment, int TermYears
) : IRequest<Guid>;

public class SubmitApplicationValidator : AbstractValidator<SubmitApplicationCommand>
{
    public SubmitApplicationValidator()
    {
        RuleFor(x => x.ApplicantFullName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.IncomeAnnual).GreaterThan(0);
        RuleFor(x => x.PropertyValue).GreaterThan(50000);
        RuleFor(x => x.DownPayment).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TermYears).InclusiveBetween(5, 35);
        RuleFor(x => x.DownPayment).LessThan(x => x.PropertyValue);
    }
}

public interface IMortgageRepository
{
    Task<Guid> AddAsync(MortgageApplication app, CancellationToken ct);
    Task<MortgageApplication?> GetAsync(Guid id, CancellationToken ct);
}

public class SubmitApplicationHandler : IRequestHandler<SubmitApplicationCommand, Guid>
{
    private readonly IMortgageRepository _repo;
    public SubmitApplicationHandler(IMortgageRepository repo) => _repo = repo;

    public async Task<Guid> Handle(SubmitApplicationCommand request, CancellationToken ct)
    {
        var app = new MortgageApplication
        {
            ApplicantFullName = request.ApplicantFullName,
            IncomeAnnual = request.IncomeAnnual,
            PropertyValue = request.PropertyValue,
            DownPayment = request.DownPayment,
            TermYears = request.TermYears,
            InterestRate = CalculateRate(request)
        };
        return await _repo.AddAsync(app, ct);
    }

    private static decimal CalculateRate(SubmitApplicationCommand r)
        => r.DownPayment / r.PropertyValue >= 0.2m ? 0.045m : 0.055m;
}
