// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConverterTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the value converters of the library.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions.Tests;

/// <summary>
/// A class to test the value converters of the library.
/// </summary>
[TestClass]
public class ConverterTests
{
    /// <summary>
    /// Checks whether the center converter halves the value. That is what puts the center of the transforms into
    /// the middle of the control.
    /// </summary>
    [TestMethod]
    public void CenterConverterHalvesTheValue()
    {
        var converter = new CenterConverter();

        Assert.AreEqual(250.0, converter.Convert(500.0, typeof(double), null!, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Checks whether the width converter halves the value as well. It is the same calculation as the one of the
    /// <see cref="CenterConverter"/>, and it is used nowhere.
    /// </summary>
    [TestMethod]
    public void WidthConverterHalvesTheValue()
    {
        var converter = new WidthConverter();

        Assert.AreEqual(250.0, converter.Convert(500.0, typeof(double), null!, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Checks whether the height converter divides the value by four.
    /// </summary>
    [TestMethod]
    public void HeightConverterDividesTheValueByFour()
    {
        var converter = new HeightConverter();

        Assert.AreEqual(125.0, converter.Convert(500.0, typeof(double), null!, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Checks whether the invert converter negates the value.
    /// </summary>
    [TestMethod]
    public void InvertConverterNegatesTheValue()
    {
        var converter = new InvertConverter();

        Assert.AreEqual(-500.0, converter.Convert(500.0, typeof(double), null!, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Checks whether all four converters answer a null value with a zero. The zero is an <see cref="int"/>, while
    /// every other return value is a <see cref="double"/>, because the null branch returns the literal 0. WPF
    /// converts that on its way into the transform, which is why it never showed up as a problem.
    /// </summary>
    [TestMethod]
    public void TheConvertersReturnAnIntegerZeroForNull()
    {
        var converters = new IValueConverter[]
        {
            new CenterConverter(),
            new WidthConverter(),
            new HeightConverter(),
            new InvertConverter()
        };

        foreach (var converter in converters)
        {
            var result = converter.Convert(null!, typeof(double), null!, CultureInfo.InvariantCulture);

            Assert.AreEqual(0, result, $"{converter.GetType().Name} did not return a zero.");
            Assert.IsInstanceOfType<int>(result, $"{converter.GetType().Name} did not return an integer.");
        }
    }

    /// <summary>
    /// Checks whether all four converters refuse to convert back. None of them is used in a two way binding.
    /// </summary>
    [TestMethod]
    public void TheConvertersDoNotConvertBack()
    {
        var converters = new IValueConverter[]
        {
            new CenterConverter(),
            new WidthConverter(),
            new HeightConverter(),
            new InvertConverter()
        };

        foreach (var converter in converters)
        {
            Assert.ThrowsExactly<NotImplementedException>(
                () => converter.ConvertBack(500.0, typeof(double), null!, CultureInfo.InvariantCulture),
                $"{converter.GetType().Name} did convert back.");
        }
    }
}
