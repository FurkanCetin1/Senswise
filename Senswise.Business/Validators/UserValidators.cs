using FluentValidation;
using Senswise.Business.DTOs;

namespace Senswise.Business.Validators;

public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
  public CreateUserDtoValidator()
  {
    RuleFor(x => x.FirstName)
        .NotEmpty().WithMessage("Ad alanı zorunludur.")
        .MaximumLength(100).WithMessage("Ad alanı en fazla 100 karakter olabilir.");

    RuleFor(x => x.LastName)
        .NotEmpty().WithMessage("Soyad alanı zorunludur.")
        .MaximumLength(100).WithMessage("Soyad alanı en fazla 100 karakter olabilir.");

    RuleFor(x => x.Email)
        .NotEmpty().WithMessage("Email alanı zorunludur.")
        .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.")
        .MaximumLength(255).WithMessage("Email alanı en fazla 255 karakter olabilir.");

    RuleFor(x => x.Address)
        .MaximumLength(500).WithMessage("Adres alanı en fazla 500 karakter olabilir.");
  }
}

public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
  public UpdateUserDtoValidator()
  {
    RuleFor(x => x.FirstName)
        .NotEmpty().WithMessage("Ad alanı zorunludur.")
        .MaximumLength(100).WithMessage("Ad alanı en fazla 100 karakter olabilir.");

    RuleFor(x => x.LastName)
        .NotEmpty().WithMessage("Soyad alanı zorunludur.")
        .MaximumLength(100).WithMessage("Soyad alanı en fazla 100 karakter olabilir.");

    RuleFor(x => x.Email)
        .NotEmpty().WithMessage("Email alanı zorunludur.")
        .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.")
        .MaximumLength(255).WithMessage("Email alanı en fazla 255 karakter olabilir.");

    RuleFor(x => x.Address)
        .MaximumLength(500).WithMessage("Adres alanı en fazla 500 karakter olabilir.");
  }
}
