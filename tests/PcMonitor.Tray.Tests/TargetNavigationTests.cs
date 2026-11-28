using Microsoft.Web.WebView2.Core;
using PcMonitor.Tray.Windows;

namespace PcMonitor.Tray.Tests;

public sealed class TargetNavigationTests
{
    private static readonly Uri _home = new("http://127.0.0.1:5280/");
    private static readonly Uri _incident = new("http://127.0.0.1:5280/incidents/17");

    [Fact]
    public void A_failed_navigation_to_the_wanted_page_means_the_dashboard_is_down() =>
        Completed(_home, isSuccess: false, CoreWebView2WebErrorStatus.CannotConnect, target: _home).ShouldBeTrue();

    [Fact]
    public void A_successful_navigation_does_not() =>
        Completed(_home, isSuccess: true, CoreWebView2WebErrorStatus.Unknown, target: _home).ShouldBeFalse();

    [Fact]
    public void A_cancelled_navigation_does_not() =>
        Completed(_home, isSuccess: false, CoreWebView2WebErrorStatus.OperationCanceled, target: _home).ShouldBeFalse();

    [Fact]
    public void A_navigation_replaced_by_one_to_another_page_does_not() =>
        // The main window opened on a page: the home page is aborted by that page's navigation.
        Completed(_home, isSuccess: false, CoreWebView2WebErrorStatus.ConnectionAborted, target: _incident).ShouldBeFalse();

    [Fact]
    public void The_waiting_page_failing_does_not() =>
        Completed(new Uri("data:text/html;base64,PCFkb2N0eXBlIGh0bWw+"), isSuccess: false, CoreWebView2WebErrorStatus.ConnectionAborted, target: _home)
            .ShouldBeFalse();

    [Fact]
    public void A_navigation_never_seen_starting_does_not() =>
        new TargetNavigation().IsDashboardDown(7, isSuccess: false, CoreWebView2WebErrorStatus.CannotConnect, _home).ShouldBeFalse();

    private static bool Completed(Uri started, bool isSuccess, CoreWebView2WebErrorStatus status, Uri target)
    {
        var navigation = new TargetNavigation();
        navigation.Started(7, started.ToString());
        return navigation.IsDashboardDown(7, isSuccess, status, target);
    }
}
