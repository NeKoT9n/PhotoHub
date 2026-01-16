using FluentValidation;
using PhotoService.Application.Photos.Requests;
using PhotoService.Application.Validation;
using PhotoService.Domain.ValueTypes;

namespace PhotoService.Application.Photos;

public sealed class CreatePhotoRequestValidator : AbstractValidator<CreatePhotoRequest>
{
    public CreatePhotoRequestValidator()
    {
        RuleFor(p => p.ProfileId).MustBeValueType(GuidId.TryCreate);
    }
}