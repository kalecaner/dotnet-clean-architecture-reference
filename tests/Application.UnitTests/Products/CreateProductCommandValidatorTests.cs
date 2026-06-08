using Application.Products.Commands.CreateProduct;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Should_have_error_when_name_is_empty()
    {
        var result = _validator.TestValidate(new CreateProductCommand("", 10m, 5));
        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void Should_have_error_when_price_is_not_positive()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", 0m, 5));
        result.ShouldHaveValidationErrorFor(command => command.Price);
    }

    [Fact]
    public void Should_have_error_when_stock_is_negative()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", 10m, -1));
        result.ShouldHaveValidationErrorFor(command => command.StockQuantity);
    }

    [Fact]
    public void Should_pass_for_a_valid_command()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", 10m, 5));
        result.ShouldNotHaveAnyValidationErrors();
    }
}
