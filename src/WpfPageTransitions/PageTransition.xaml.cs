// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PageTransition.xaml.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The page transition.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions;

/// <summary>
/// The page transition.
/// </summary>
public partial class PageTransition
{
    /// <summary>
    /// The transition property.
    /// </summary>
    public static readonly DependencyProperty TransitionTypeProperty = DependencyProperty.Register(
        "TransitionType",
        typeof(PageTransitionType),
        typeof(PageTransition),
        new PropertyMetadata(PageTransitionType.SlideAndFade));

    /// <summary>
    /// The pages waiting to be shown, in the order they were requested.
    /// </summary>
    private readonly Queue<UserControl> pages = new();

    /// <summary>
    /// A value indicating whether a transition is currently running. Only one transition runs at a time, pages
    /// that arrive while it runs are shown afterwards, one after the other.
    /// </summary>
    private bool isTransitionRunning;

    /// <summary>
    /// Initializes a new instance of the <see cref="PageTransition"/> class.
    /// </summary>
    public PageTransition()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// Gets or sets the transition type.
    /// </summary>
    public PageTransitionType TransitionType
    {
        get
        {
            return (PageTransitionType)this.GetValue(TransitionTypeProperty);
        }

        set
        {
            this.SetValue(TransitionTypeProperty, value);
        }
    }

    /// <summary>
    /// Shows the page. The page is queued, so a transition that is already running is finished first.
    /// May be called from any thread.
    /// </summary>
    /// <param name="newPage">The new page.</param>
    public void ShowPage(UserControl newPage)
    {
        this.Dispatcher.Invoke(() =>
        {
            this.pages.Enqueue(newPage);
            this.ShowNewPage();
        });
    }

    /// <summary>
    /// Starts the transition to the next queued page, unless the queue is empty or a transition is still running.
    /// </summary>
    private void ShowNewPage()
    {
        if (this.isTransitionRunning || this.pages.Count == 0)
        {
            return;
        }

        this.isTransitionRunning = true;

        if (this.ContentPresenter.Content is UserControl oldPage)
        {
            oldPage.Loaded -= this.NewPageLoaded;
            this.UnloadPage();
        }
        else
        {
            this.ShowNextPage();
        }
    }

    /// <summary>
    /// Shows the next queued page.
    /// </summary>
    private void ShowNextPage()
    {
        if (!this.pages.TryDequeue(out var newPage))
        {
            this.TransitionCompleted();
            return;
        }

        newPage.Loaded += this.NewPageLoaded;
        this.ContentPresenter.Content = newPage;
    }

    /// <summary>
    /// Unloads the page that is currently shown.
    /// </summary>
    private void UnloadPage()
    {
        if (this.Resources[$"{this.TransitionType}Out"] is not Storyboard storyboard)
        {
            // There is nothing to animate without a storyboard, so the next page is shown right away.
            this.ContentPresenter.Content = null;
            this.ShowNextPage();
            return;
        }

        var hidePage = storyboard.Clone();
        hidePage.Completed += this.HidePageCompleted!;
        hidePage.Begin(this.ContentPresenter);
    }

    /// <summary>
    /// Handles the new page loaded event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void NewPageLoaded(object sender, RoutedEventArgs e)
    {
        if (this.Resources[$"{this.TransitionType}In"] is not Storyboard storyboard)
        {
            this.TransitionCompleted();
            return;
        }

        var showNewPage = storyboard.Clone();
        showNewPage.Completed += this.ShowPageCompleted!;
        showNewPage.Begin(this.ContentPresenter);
    }

    /// <summary>
    /// Handles the hide page completed event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void HidePageCompleted(object sender, EventArgs e)
    {
        this.ContentPresenter.Content = null;
        this.ShowNextPage();
    }

    /// <summary>
    /// Handles the show page completed event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void ShowPageCompleted(object sender, EventArgs e)
    {
        this.TransitionCompleted();
    }

    /// <summary>
    /// Ends the running transition and starts the next one if further pages are queued.
    /// </summary>
    private void TransitionCompleted()
    {
        this.isTransitionRunning = false;
        this.ShowNewPage();
    }
}
