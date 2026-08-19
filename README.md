WpfPageTransition
====================================

WpfPageTransition is an assembly/ library to switch from one WPF `UserControl` to another one with an animated transition, together with a demo project that shows all transition types.

[![Build status](https://ci.appveyor.com/api/projects/status/e47s20lp6h91o56t?svg=true)](https://ci.appveyor.com/project/SeppPenner/wpfpagetransition)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/WpfPageTransition.svg)](https://github.com/SeppPenner/WpfPageTransition/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/WpfPageTransition.svg)](https://github.com/SeppPenner/WpfPageTransition/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/WpfPageTransition.svg)](https://github.com/SeppPenner/WpfPageTransition/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/WpfPageTransition/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/WpfPageTransition/badge.svg)](https://snyk.io/test/github/SeppPenner/WpfPageTransition)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

## Basic usage
Add the control to a window and pick one of the transition types:

```xml
<Window x:Class="WpfPageTransitionDemo.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:pageTransitions="clr-namespace:WpfPageTransitions;assembly=WpfPageTransitions"
        Title="MainWindow" Height="350" Width="525">
    <Grid>
        <pageTransitions:PageTransition Name="PageTransitionControl" Margin="25" TransitionType="SlideAndFade" />
    </Grid>
</Window>
```

Hand a page to the control to show it:

```csharp
private void ButtonNextPageClick(object sender, RoutedEventArgs e)
{
    // The page that is shown is animated out, the new one is animated in.
    this.PageTransitionControl.ShowPage(new NewPage());
}
```

The transition type can be changed at any time:

```csharp
this.PageTransitionControl.TransitionType = PageTransitionType.GrowAndFade;
```

## Additional information
The available transition types are `Fade`, `Slide`, `SlideAndFade`, `Grow`, `GrowAndFade`, `Flip`,
`FlipAndFade`, `Spin` and `SpinAndFade`. The demo project in `src/WpfPageTransitionDemo` shows all
of them, pick one in the combo box and click "Next Page".

`ShowPage` returns as soon as the page is queued, it does not wait for the animation, and it may be
called from any thread. A page that arrives while a transition is running is shown after it, so
several pages requested in quick succession are shown one after the other, in the order they were
requested (since version 1.0.8.0).

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/WpfPageTransition/blob/master/Changelog.md).