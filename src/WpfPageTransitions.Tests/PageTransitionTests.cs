// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PageTransitionTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="PageTransition" /> control.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions.Tests;

/// <summary>
/// A class to test the <see cref="PageTransition"/> control. Every test runs on an STA thread and waits for real
/// animations, so a run takes a few seconds. The fade transition is used wherever the type does not matter,
/// because it is the shortest one.
/// </summary>
[TestClass]
public class PageTransitionTests
{
    /// <summary>
    /// Checks whether the default transition type is the one the dependency property announces.
    /// </summary>
    [TestMethod]
    public void TheDefaultTransitionTypeIsSlideAndFade()
    {
        StaTestRunner.Run(() =>
        {
            var transition = new PageTransition();

            Assert.AreEqual(PageTransitionType.SlideAndFade, transition.TransitionType);
        });
    }

    /// <summary>
    /// Checks whether the transition type can be read back after it was set. Up to version 1.0.7.0 the getter was
    /// private, so the value could only be written.
    /// </summary>
    [TestMethod]
    public void TheTransitionTypeCanBeReadBack()
    {
        StaTestRunner.Run(() =>
        {
            var transition = new PageTransition
            {
                TransitionType = PageTransitionType.SpinAndFade
            };

            Assert.AreEqual(PageTransitionType.SpinAndFade, transition.TransitionType);
        });
    }

    /// <summary>
    /// Checks whether the first page shows up at all.
    /// </summary>
    [TestMethod]
    public void ShowPageShowsTheGivenPage()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.Fade);
            var page = TransitionHost.CreatePage();

            host.Transition.ShowPage(page);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, page));

            Assert.AreSame(page, host.CurrentPage);
        });
    }

    /// <summary>
    /// Checks whether a second page replaces the first one.
    /// </summary>
    [TestMethod]
    public void ShowPageReplacesThePageThatIsShown()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.Fade);
            var firstPage = TransitionHost.CreatePage();
            var secondPage = TransitionHost.CreatePage();

            host.Transition.ShowPage(firstPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, firstPage));
            host.Transition.ShowPage(secondPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, secondPage));

            Assert.AreSame(secondPage, host.CurrentPage);
            CollectionAssert.AreEqual(new[] { firstPage, secondPage }, host.ShownPages.ToArray());
        });
    }

    /// <summary>
    /// Checks whether a page that arrives while a transition is running is shown after it, and not instead of it.
    /// Up to version 1.0.7.0 the second call started a second out storyboard, whose completion cleared the content
    /// again, so the page requested first was the one that stayed.
    /// </summary>
    [TestMethod]
    public void APageRequestedDuringATransitionIsShownAfterIt()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.Fade);
            var firstPage = TransitionHost.CreatePage();
            var secondPage = TransitionHost.CreatePage();
            var thirdPage = TransitionHost.CreatePage();

            host.Transition.ShowPage(firstPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, firstPage));

            host.Transition.ShowPage(secondPage);
            host.Wait(100);
            host.Transition.ShowPage(thirdPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, thirdPage));
            host.Wait(500);

            Assert.AreSame(thirdPage, host.CurrentPage);
            CollectionAssert.AreEqual(new[] { firstPage, secondPage, thirdPage }, host.ShownPages.ToArray());
        });
    }

    /// <summary>
    /// Checks whether three pages requested in one go are shown one after the other, in the order they were
    /// requested. Up to version 1.0.7.0 the pages were kept on a stack, so the last one requested was shown first
    /// and the first one requested was the one that stayed.
    /// </summary>
    [TestMethod]
    public void PagesRequestedInOneGoAreShownInOrder()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.Fade);
            var firstPage = TransitionHost.CreatePage();
            var secondPage = TransitionHost.CreatePage();
            var thirdPage = TransitionHost.CreatePage();

            host.Transition.ShowPage(firstPage);
            host.Transition.ShowPage(secondPage);
            host.Transition.ShowPage(thirdPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, thirdPage));
            host.Wait(500);

            Assert.AreSame(thirdPage, host.CurrentPage);
            CollectionAssert.AreEqual(new[] { firstPage, secondPage, thirdPage }, host.ShownPages.ToArray());
        });
    }

    /// <summary>
    /// Checks whether the presenter is back at its neutral values once a transition is over. The out storyboard
    /// leaves the margin and the opacity at the end of the animation, only the in storyboard puts them back.
    /// </summary>
    [TestMethod]
    public void ThePresenterIsBackAtItsNeutralValuesAfterATransition()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.SlideAndFade);
            var firstPage = TransitionHost.CreatePage();
            var secondPage = TransitionHost.CreatePage();

            host.Transition.ShowPage(firstPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, firstPage));
            host.Transition.ShowPage(secondPage);
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, secondPage));
            host.Wait(1500);

            Assert.AreEqual(1.0, host.Presenter.Opacity);
            Assert.AreEqual(new Thickness(0), host.Presenter.Margin);
        });
    }

    /// <summary>
    /// Checks whether the control can be fed from a background thread. It marshals to its dispatcher itself, the
    /// caller does not have to.
    /// </summary>
    [TestMethod]
    public void ShowPageCanBeCalledFromABackgroundThread()
    {
        StaTestRunner.Run(() =>
        {
            using var host = new TransitionHost(PageTransitionType.Fade);
            var page = TransitionHost.CreatePage();

            var backgroundCall = Task.Run(() => host.Transition.ShowPage(page));
            host.WaitFor(() => ReferenceEquals(host.CurrentPage, page));

            Assert.IsTrue(backgroundCall.Wait(TimeSpan.FromSeconds(5)), "The call from the background thread did not return.");
            Assert.AreSame(page, host.CurrentPage);
        });
    }
}
