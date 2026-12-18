using FluentAssertions;
using ThreeDModels.Format.U3d.IO;
using Xunit;

namespace ThreeDModels.Format.U3d.UnitTests.IO;

public class ConstantsTests
{
    const float _quantizationFactor = 0.25f;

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
