using FluentValidation;
using Medical.Application.DTOs.FAQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class BaseFAQDtoValidator<T> : AbstractValidator<T>
        where T : BaseFAQDto
{
    public BaseFAQDtoValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(x => x.Answer)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
