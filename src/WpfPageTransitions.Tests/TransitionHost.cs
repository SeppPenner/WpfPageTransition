// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TransitionHost.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to host a page transition in a real window.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions.Tests;

/// <summary>
/// A class to host a <see cref="PageTransition"/> in a real window. The control needs one, because it only starts
/// its animations once the pages are loaded, and a page is only loaded inside a window that is shown. The window
/// is opened outside the visible desktop area, so that a test run does not flash windows at the user.
/// </summary>
public sealed class TransitionHost : IDisposable
{
    /// <summary>
    /// The window that hosts the control.
    /// </summary>
    private readonly Window window;

    /// <summary>
    /// The pages that were seen in the presenter, in the order they appeared.
    /// </summary>
    private readonly List<UserControl> shownPages = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="TransitionHost"/> class and waits until the control is loaded.
    /// </summary>
    /// <param name="transitionType">The transition type to use.</param>
    public TransitionHost(PageTransitionType transitionType)
    {
        this.Transition = new PageTransition
        {
            TransitionType = transitionType
        };

        this.window = new Window
        {
            Width = 525,
            Height = 350,
            Left = -2000,
            Top = -2000,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
            Content = this.Transition
        };

        this.window.Show();
        this.Presenter = (ContentControl)this.Transition.FindName("ContentPresenter")!;
        this.WaitFor(() => this.Transition.IsLoaded);
    }

    /// <summary>
    /// Gets the control under test.
    /// </summary>
    public PageTransition Transition { get; }

    /// <summary>
    /// Gets the content control the animations run against, the one named ContentPresenter in the XAML.
    /// </summary>
    public ContentControl Presenter { get; }

    /// <summary>
    /// Gets the pages that were seen in the presenter, in the order they appeared.
    /// </summary>
    public IReadOnlyList<UserControl> ShownPages => this.shownPages;

    /// <summary>
    /// Gets the page that is currently shown, or <c>null</c> if there is none.
    /// </summary>
    public UserControl? CurrentPage => this.Presenter.Content as UserControl;

    /// <summary>
    /// Creates a page to show.
    /// </summary>
    /// <returns>A new <see cref="UserControl"/>.</returns>
    public static UserControl CreatePage()
    {
        return new UserControl();
    }

    /// <summary>
    /// Pumps the dispatcher until the given condition holds or the timeout is over, and records every page that
    /// shows up on the way.
    /// </summary>
    /// <param name="condition">The condition to wait for.</param>
    /// <param name="timeoutMilliseconds">The time to wait at most.</param>
    /// <returns>A value indicating whether the condition holds.</returns>
    public bool WaitFor(Func<bool> condition, int timeoutMilliseconds = 10000)
    {
        var frame = new DispatcherFrame();
        var stopwatch = Stopwatch.StartNew();

        var timer = new DispatcherTimer(
            TimeSpan.FromMilliseconds(20),
            DispatcherPriority.Normal,
            (_, _) =>
            {
                this.RecordShownPage();

                if (condition() || stopwatch.ElapsedMilliseconds > timeoutMilliseconds)
                {
                    frame.Continue = false;
                }
            },
            this.window.Dispatcher);

        timer.Start();
        Dispatcher.PushFrame(frame);
        timer.Stop();
        this.RecordShownPage();
        return condition();
    }

    /// <summary>
    /// Pumps the dispatcher for the given time and records every page that shows up on the way.
    /// </summary>
    /// <param name="milliseconds">The time to pump.</param>
    public void Wait(int milliseconds)
    {
        this.WaitFor(() => false, milliseconds);
    }

    /// <inheritdoc cref="IDisposable"/>
    /// <summary>
    /// Closes the window.
    /// </summary>
    /// <seealso cref="IDisposable"/>
    public void Dispose()
    {
        this.window.Close();
    }

    /// <summary>
    /// Records the page that is currently shown, unless it is the one that was recorded last.
    /// </summary>
    private void RecordShownPage()
    {
        if (this.CurrentPage is not UserControl page)
        {
            return;
        }

        if (this.shownPages.Count > 0 && ReferenceEquals(this.shownPages[^1], page))
        {
            return;
        }

        this.shownPages.Add(page);
    }
}
