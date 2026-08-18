# Project rules for Claude

## What this is

WpfPageTransition is a WPF user control that swaps one `UserControl` for another with an animated
transition, plus a demo application that shows the nine available transition types. The animations
are plain WPF storyboards, there is no third party animation library. The repository is a code
example, it is **not** published as a NuGet package: no `GeneratePackageOnBuild`, no push script,
no installer. Consumers copy the project or reference it.

One solution `src/PageTransitionsDemo.sln` with exactly three projects:

- `src/WpfPageTransitions/WpfPageTransitions.csproj`, `OutputType` `Library`, the actual control.
- `src/WpfPageTransitionDemo/WpfPageTransitionDemo.csproj`, `OutputType` `WinExe`, the demo. It
  references the library by project reference.
- `src/WpfPageTransitions.Tests/WpfPageTransitions.Tests.csproj`, MSTest, added in version
  1.0.8.0.

Layout inside `src/WpfPageTransitions`:

- `PageTransition.xaml` plus `PageTransition.xaml.cs`: the control. The XAML holds the eighteen
  storyboards (an `In` and an `Out` one per transition type) and a `ContentControl` named
  `ContentPresenter` whose `RenderTransform` is a `TransformGroup` of scale, skew, rotate and
  translate. The code behind owns the queue of pending pages and the state machine that runs
  `Out`, swaps the content and runs `In`.
- `PageTransitionType.cs`: the enum with the nine transition types. Its member names are part of
  the file format of the XAML, see the quirk about the storyboard keys below.
- `CenterConverter.cs`, `WidthConverter.cs`, `HeightConverter.cs`, `InvertConverter.cs`: four
  `IValueConverter`s. Only `CenterConverter` is used, see the quirks.
- `GlobalUsings.cs`: all usings of the project.
- `License.txt`: copied to the output directory with `CopyToOutputDirectory=Always`.

`src/WpfPageTransitionDemo` holds `App.xaml` plus `App.xaml.cs`, `MainWindow.xaml` plus
`MainWindow.xaml.cs`, `NewPage.xaml` plus `NewPage.xaml.cs`, its own `GlobalUsings.cs` and its own
copy of `License.txt`. The main window fills a combo box from
`Enum.GetNames(typeof(PageTransitionType))` and pushes a fresh `NewPage` into the control on every
button click.

Layout inside `src/WpfPageTransitions.Tests`:

- `PageTransitionTests.cs`: the control itself. Covered: the default transition type, reading the
  transition type back, the first page, a second page replacing the first, a page requested while a
  transition is running, three pages requested in one go, the neutral values of the presenter after
  a transition, and a call from a background thread.
- `PageTransitionTypeTests.cs`: for every value of `PageTransitionType` both `{Value}In` and
  `{Value}Out` exist in the resources of the control, plus the list of the nine known names. That is
  the test that catches a new enum member without matching storyboards.
- `ConverterTests.cs`: the four converters, including the integer zero they return for null and the
  `ConvertBack` methods that throw.
- `StaTestRunner.cs`: runs a test body on a fresh STA thread and rethrows its exception on the
  calling thread, so that a failed assertion still fails the test. A `DependencyObject` cannot be
  created anywhere else.
- `TransitionHost.cs`: puts the control into a real window outside the visible desktop area, pumps
  the dispatcher while the animations run and records which page was shown when. Without a shown
  window the pages are never loaded and the control never animates.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation), `Changelog.md`, `License.txt` (MIT),
`.gitattributes` and `.gitignore`. There is no `Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/PageTransitionsDemo.sln
```

```powershell
dotnet test src/PageTransitionsDemo.sln
```

```powershell
dotnet run --project src/WpfPageTransitionDemo/WpfPageTransitionDemo.csproj
```

- Single target framework `net10.0-windows` in all three projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64` in the library and the demo, the test project has none. `UseWPF`
  is on everywhere, the test project included, because it instantiates the control.
- All build properties live directly in the three `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in all projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/PageTransitionsDemo.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/WpfPageTransitions.Tests`, which follows the
  same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 16
  tests, they need no network and no fixture outside the repository. They are Windows only, they
  open a real window outside the visible desktop area and wait for real animations, so a run takes
  about ten seconds and needs a desktop session. Never claim a test run happened without running it.
- Beyond the tests, a behaviour change of the control is verified by running the demo, picking a
  transition type in the combo box and clicking "Next Page".

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface, which is what the four converters do for
  `IValueConverter`.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- The XAML uses four spaces as well and keeps one blank line between the storyboard blocks. Each
  storyboard carries a `<!-- ReSharper disable once Xaml.RedundantResource -->` comment, see the
  quirks.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Four names for one thing.** The repository is `WpfPageTransition`, the solution is
  `PageTransitionsDemo.sln`, the library is `WpfPageTransitions` and the demo is
  `WpfPageTransitionDemo`. Renaming any of them would break the AppVeyor build and every existing
  clone, so they stay as they are.
- **Storyboard keys are built by string interpolation.** `PageTransition.xaml.cs` looks the
  animations up as `this.Resources[$"{this.TransitionType}In"]` and `...Out`. There is no compile
  time link between `PageTransitionType` and the XAML, a new enum member without both resources
  fails silently at runtime. That is also why every storyboard carries a
  `ReSharper disable once Xaml.RedundantResource` comment: ReSharper cannot see that the keys are
  used.
- **`ContentPresenter` is the name of a `ContentControl`.** The element in `PageTransition.xaml` is
  `<ContentControl Name="ContentPresenter">`, not a `ContentPresenter`. The implicit
  `<Style TargetType="{x:Type ContentPresenter}">` above it therefore does not target that element,
  it targets the real `ContentPresenter` inside the control template, where its `LayoutTransform`
  setter has no effect on the animations. The animations all run against the `RenderTransform` of
  the named `ContentControl`.
- **The transform centers really do bind.** `CenterX` and `CenterY` of the scale, skew and rotate
  transforms use `{Binding RelativeSource={RelativeSource AncestorType=Grid, Mode=FindAncestor},
  Path=ActualWidth, Converter={StaticResource CenterConverter}}` from inside a `RenderTransform`.
  A `Transform` is a `Freezable` and not part of the visual tree, which looks like a broken binding,
  but WPF gives freezables an inheritance context and resolves it anyway. Measured on a 511 pixel
  wide presenter: `CenterX` is 255.5. Do not "repair" this into a `RenderTransformOrigin`.
- **Three of the four converters are unused.** Only `CenterConverter` appears in
  `PageTransition.xaml`. `WidthConverter` is byte for byte the same calculation (`value / 2`),
  `HeightConverter` divides by four and `InvertConverter` negates. They are public types of a
  library, so removing them would be a breaking change for anyone who references them, and they
  cost nothing. All four answer a null value with the literal `0`, which is an `int` while every
  other return value is a `double`. WPF converts that on its way into the transform, so it never
  showed up as a problem.
- **The pending pages are a queue, and one transition runs at a time.** `ShowPage` only enqueues,
  the state machine in the code behind runs `Out`, swaps the content, runs `In` and only then picks
  up the next queued page. Up to version 1.0.7.0 this was a `Stack` without any guard, so two
  clicks in quick succession ended on the older page and a third one on the oldest. Keep the guard
  when touching that code, and keep the `In` storyboard running, it is what puts `Margin` and
  `Opacity` of the presenter back to their neutral values after the `Out` storyboard left them at
  the end of the animation.
- **`ShowPage` marshals to the dispatcher itself.** It may be called from any thread, everything
  including the queue access happens inside `Dispatcher.Invoke`. Called from the UI thread, which is
  the normal case, `Invoke` runs inline, so this costs nothing there.
- **Both storyboards are cloned before they run.** The resources are shared instances, and the code
  attaches a `Completed` handler, so it clones first. Attaching to the resource itself would add one
  handler per transition and never remove it.
- **The demo prints nothing and has no logic.** `App.xaml.cs` is an empty partial class,
  `StartupUri` in `App.xaml` does the work. Judge a run by the window and the animation, not by
  stdout.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
  The README also calls the repository "an executable" although the interesting artifact is the
  library.
- **`README.md` is spelled in capitals** here, while the sibling repositories use `Readme.md`.
  Renaming it would break the links in the badges section.
- **`src/PageTransitionsDemo.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`H_00E4mmer`). Leave it alone.
- **Both projects copy their own `License.txt`** to the output directory, next to the one in the
  repository root. Three copies of the same MIT text is intentional.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-18)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
