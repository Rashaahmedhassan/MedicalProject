using FluentValidation;
using Medical.Application.DTOs.FAQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Validators.FAQ
{
    public class FaqUpdateDtoValidator
        : BaseFAQDtoValidator<FaqUpdateDto>
    {
        public FaqUpdateDtoValidator()
        {
        }
    }
}

