using FluentAssertions;
using ThreeDModels.Format.U3d.IO;
using Xunit;

namespace ThreeDModels.Format.U3d.UnitTests.IO;

public class ConstantsTests
{
    const float _quantizationFactor = 0.25f;

    [Theory]
    [InlineData(0b10, 0b01000000)]
    [InlineData(0b1011, 0b11010000)]
    public void SwapBits8(uint value, uint expectedValue)
    {
        // Arrange
        // Act
        var swappedValue = Constants.SwapBits8(value);

        // Assert
        swappedValue.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData(12.25f, 0, 12.25f)]
    [InlineData(-2.07f, 1, -15.5f)]
    public void InverseQuant_GivenParameters_ProducesExpectedValue(float prediction, byte sign, float expectedValue)
    {
        // Arrange
        var computedDifferential = Constants.Quantize(
            prediction: prediction,
            value: expectedValue,
            factor: _quantizationFactor,
            sign: sign
        );

        // Act
        var computedValue = Constants.InverseQuant(
            prediction: prediction,
            sign: sign,
            difference: computedDifferential,
            factor: _quantizationFactor
        );

        // Assert
        computedValue.Should().Be(expectedValue);
    }
}
