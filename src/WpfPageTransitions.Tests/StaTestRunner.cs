// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StaTestRunner.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to run a test body on an STA thread.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WpfPageTransitions.Tests;

/// <summary>
/// A class to run a test body on an STA thread. Every test that touches the control needs one, because a
/// <see cref="DependencyObject"/> can only be created on an STA thread with a dispatcher.
/// </summary>
public static class StaTestRunner
{
    /// <summary>
    /// The time a test body may take before the run is counted as hung.
    /// </summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Runs the given test body on a fresh STA thread and rethrows whatever it threw on the calling thread, so
    /// that a failed assertion still fails the test.
    /// </summary>
    /// <param name="testBody">The test body.</param>
    public static void Run(Action testBody)
    {
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                testBody();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        })
        {
            IsBackground = true
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        if (!thread.Join(Timeout))
        {
            Assert.Fail($"The test body did not finish within {Timeout.TotalSeconds} seconds.");
        }

        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
