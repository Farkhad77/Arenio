using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Arenio.Application.Abstracts.Helpers;
using Arenio.Application.DTOs.BookingDtos;
using FluentValidation;
using System.Threading.Tasks;

namespace Arenio.Application.Validations.BookingValidations
{
  

    public class BookingCreateDtoValidator : AbstractValidator<BookingCreateDto>
    {
        public BookingCreateDtoValidator()
        {
            RuleFor(x => x.StadiumId)
                .NotEmpty()
                .WithMessage("StadiumId boş ola bilməz.");

            RuleFor(x => x.StartDateTime)
                .NotEmpty()
                .WithMessage("Başlanğıc vaxtı qeyd edilməlidir.")
                // StartDateTime Bakı divar saatıdır — UTC-yə çevirib "indi" ilə müqayisə edirik.
                // (GreaterThan(DateTime.UtcNow) həm yanlış qurşaqda, həm də validator
                // yaradılan anda "dondurulmuş" vaxtla müqayisə edirdi.)
                .Must(start => DateTimeHelper.ToUtc(start) > DateTime.UtcNow)
                .WithMessage("Booking keçmiş tarixə yaradıla bilməz.");

            RuleFor(x => x.DurationMinutes)
                .Must(x => x == 60 || x == 120)
                .WithMessage("Booking müddəti yalnız 60 və ya 120 dəqiqə ola bilər.");
        }
    }
}
