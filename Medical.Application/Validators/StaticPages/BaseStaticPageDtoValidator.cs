using FluentValidation;
using Medical.Application.DTOs.StaticPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Validators.StaticPages
{
    public abstract class BaseStaticPageDtoValidator<T> : AbstractValidator<T>
     where T : BaseStaticPageDto
    {
        protected BaseStaticPageDtoValidator()
        {
            RuleFor(x => x.PageTypeId)
                .GreaterThan(0)
                .WithMessage("PageType is required");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required")
                .MaximumLength(200)
                .WithMessage("Title must not exceed 200 characters");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Content is required");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0)
                .WithMessage("DisplayOrder must be zero or greater");
        }
    }
}
