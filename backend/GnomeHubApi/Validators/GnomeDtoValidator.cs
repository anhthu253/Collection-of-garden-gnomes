using FluentValidation;

public class GnomeDtoValidator : AbstractValidator<GnomeDto>
{
    public GnomeDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Size)
            .GreaterThan(0);

        RuleFor(x => x.Weight)
            .GreaterThan(0);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.DateOfPurchase)
            .LessThanOrEqualTo(DateTime.Today);

        RuleFor(x => x.Gender)
            .NotEmpty()
            .Must(g => new[] { "Male", "Female", "Other" }.Contains(g))
            .WithMessage("Gender must be Male, Female or Other.");

        RuleFor(x => x.HatColor)
            .MaximumLength(50);

        RuleFor(x => x.Comment)
            .MaximumLength(1000);

        RuleFor(x => x.GroupIds)
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate group IDs are not allowed.");
    }
}