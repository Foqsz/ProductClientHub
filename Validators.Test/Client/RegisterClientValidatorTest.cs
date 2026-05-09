using CommonTestUtilities.Requests;
using ProductClientHub.Application.UseCases.Users.SharedValidator;
using ProductClientHub.Communication.Requests;
using Shouldly;

namespace Validators.Test.Client;

public class RegisterClientValidatorTest
{
    [Fact]
    public void Success()
    {
        var validate = new RequestClientValidator();

        var request = RequestClientJsonBuilder.Build("John Carlos", "john@gmail.com", "123456a");

        var result = validate.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_Email_Empty()
    {
        var validate = new RequestClientValidator();

        var request = RequestClientJsonBuilder.Build("John Carlos", "", "123456a");

        var result = validate.Validate(request);

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Error_Email_Invalid()
    {
        var validate = new RequestClientValidator();

        var request = RequestClientJsonBuilder.Build("John Carlos", "john", "123456a");

        var result = validate.Validate(request);

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Error_Password_Empty()
    {
        var validate = new RequestClientValidator();

        var request = RequestClientJsonBuilder.Build("John Carlos", "john@gmail.com", "");

        var result = validate.Validate(request);

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Error_Password_Short()
    {
        var validate = new RequestClientValidator();
        var request = RequestClientJsonBuilder.Build("John Carlos", "john@gmail.com", "123");

        var result = validate.Validate(request);

        result.IsValid.ShouldBeFalse();
    }
}