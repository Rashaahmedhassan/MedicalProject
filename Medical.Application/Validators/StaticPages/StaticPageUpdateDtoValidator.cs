using FluentValidation;
using Medical.Application.DTOs.StaticPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Validators.StaticPages
{
    public class StaticPageUpdateDtoValidator
    : BaseStaticPageDtoValidator<StaticPageUpdateDto>
    {
        public StaticPageUpdateDtoValidator()
        {
           
        }
    }

}
