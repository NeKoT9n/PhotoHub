using System.Runtime.InteropServices.JavaScript;
using FluentValidation;
using FluentValidation.Results;
using PhotoService.Domain.ValueTypes.Validation;

namespace PhotoService.Application.Validation;

public static class CustomValidator
{
    public static IRuleBuilderOptionsConditions<T, TElement> MustBeValueType<T, TElement, TValueObject>(
        this IRuleBuilder<T, TElement> ruleBuilder,
        Func<TElement, Result<TValueObject, Error>> factoryMethod)
    {
        return ruleBuilder.Custom((value, context) =>
        {
            var result = factoryMethod((TElement)value);

            if (result.IsSuccess)
                return;

            context.MessageFormatter.AppendArgument("ErrorCode", result.Error.Code);
            context.AddFailure(new ValidationFailure(context.PropertyName, result.Error.Message)
            {
                CustomState = result.Error
            });
            
        });
    }
}