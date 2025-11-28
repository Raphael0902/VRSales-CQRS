using FluentValidation.TestHelper;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Validators;
using Xunit;

namespace StorIA.Application.Tests.Validators
{
    public class LoginRequestDtoValidatorTests
    {
        private readonly LoginRequestDtoValidator _validator;

        public LoginRequestDtoValidatorTests()
        {
            _validator = new LoginRequestDtoValidator();
        }

        [Fact]
        public void ShouldHaveError_WhenEmailIsEmpty()
        {
            var model = new LoginRequestDto { Email = "", Password = "password" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void ShouldHaveError_WhenEmailIsInvalid()
        {
            var model = new LoginRequestDto { Email = "not-an-email", Password = "password" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void ShouldHaveError_WhenPasswordIsEmpty()
        {
            var model = new LoginRequestDto { Email = "test@test.com", Password = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void ShouldNotHaveError_WhenAllFieldsAreValid()
        {
            var model = new LoginRequestDto { Email = "test@test.com", Password = "password" };
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
