using FluentValidation;

namespace PcClubBooking.Application.Users;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат Email.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен.")
            .MinimumLength(6).WithMessage("Пароль должен быть не короче 6 символов.");
    }
}

public class TopUpBalanceRequestValidator : AbstractValidator<TopUpBalanceRequest>
{
    public TopUpBalanceRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Сумма пополнения должна быть больше 0.")
            .LessThanOrEqualTo(100_000).WithMessage("Максимальная сумма разового пополнения — 100 000 руб.");
    }
}