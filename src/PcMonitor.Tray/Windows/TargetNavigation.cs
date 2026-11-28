using Microsoft.Web.WebView2.Core;

namespace PcMonitor.Tray.Windows;

/// <summary>
/// Whether a failed navigation means the dashboard is down: only a failed navigation to the page currently wanted counts.
/// A navigation replaced by a newer one fails too (aborted), and so does the waiting page when the dashboard page replaces
/// it; answering those with the waiting page aborted the newer navigation in turn, forever, leaving the window blank.
/// </summary>
internal sealed class TargetNavigation
{
    private readonly Dictionary<ulong, Uri?> _started = [];

    /// <summary>A navigation started (or was redirected: the first address is kept).</summary>
    public void Started(ulong id, string uri) =>
        _started.TryAdd(id, Uri.TryCreate(uri, UriKind.Absolute, out var address) ? address : null);

    public bool IsDashboardDown(ulong id, bool isSuccess, CoreWebView2WebErrorStatus status, Uri target) =>
        _started.Remove(id, out var uri) && !isSuccess && status != CoreWebView2WebErrorStatus.OperationCanceled && uri == target;
}
