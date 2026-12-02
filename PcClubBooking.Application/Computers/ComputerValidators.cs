using FluentValidation;

namespace PcClubBooking.Application.Computers;

public class CreateComputerRequestValidator : AbstractValidator<CreateComputerRequest>
{
    public CreateComputerRequestValidator()
    {
        RuleFor(x => x.Number)
            .GreaterThan(0).WithMessage("Номер компьютера должен быть больше 0.");

        RuleFor(x => x.Specs)
            .NotEmpty().WithMessage("Укажите характеристики ПК.")
            .MaximumLength(500);

        RuleFor(x => x.HourlyRate)
            .GreaterThan(0).WithMessage("Почасовой тариф должен быть больше 0.");
    }
}