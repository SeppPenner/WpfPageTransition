// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PageTransitionTypeTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="PageTransitionType" /> against the storyboards in the XAML.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions.Tests;

/// <summary>
/// A class to test the <see cref="PageTransitionType"/> against the storyboards in the XAML. The control looks its
/// animations up by name, so a value without matching resources fails silently at runtime instead of at compile
/// time. These tests are the replacement for the missing compiler check.
/// </summary>
[TestClass]
public class PageTransitionTypeTests
{
    /// <summary>
    /// Checks whether every transition type has both storyboards, named after the enum member.
    /// </summary>
    [TestMethod]
    public void EveryTransitionTypeHasAnInAndAnOutStoryboard()
    {
        StaTestRunner.Run(() =>
        {
            var transition = new PageTransition();

            foreach (var transitionType in Enum.GetValues<PageTransitionType>())
            {
                Assert.IsInstanceOfType<Storyboard>(
                    transition.Resources[$"{transitionType}In"],
                    $"There is no storyboard {transitionType}In.");
                Assert.IsInstanceOfType<Storyboard>(
                    transition.Resources[$"{transitionType}Out"],
                    $"There is no storyboard {transitionType}Out.");
            }
        });
    }

    /// <summary>
    /// Checks whether the nine known transition types are still the ones that exist. The demo fills its combo box
    /// from these names, and every one of them costs two storyboards in the XAML.
    /// </summary>
    [TestMethod]
    public void TheKnownTransitionTypesExist()
    {
        var transitionTypes = Enum.GetNames<PageTransitionType>();

        CollectionAssert.AreEqual(
            new[]
            {
                "Fade",
                "Slide",
                "SlideAndFade",
                "Grow",
                "GrowAndFade",
                "Flip",
                "FlipAndFade",
                "Spin",
                "SpinAndFade"
            },
            transitionTypes);
    }
}
