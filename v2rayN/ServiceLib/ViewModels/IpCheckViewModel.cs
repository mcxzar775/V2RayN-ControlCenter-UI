namespace ServiceLib.ViewModels;

/// <summary>
/// Presents direct-network and local-proxy public IP information for the main dashboard.
/// The detector intentionally reuses v2rayN's configured IP API and speed-test URL so it
/// follows the same proxy, timeout and privacy settings as the rest of the application.
/// </summary>
public class IpCheckViewModel : MyReactiveObject
{
    [Reactive] public string DirectIp { get; set; } = "-";
    [Reactive] public string DirectCountry { get; set; } = "-";
    [Reactive] public string DirectLatency { get; set; } = "-";

    [Reactive] public string ProxyIp { get; set; } = "-";
    [Reactive] public string ProxyCountry { get; set; } = "-";
    [Reactive] public string ProxyLatency { get; set; } = "-";

    [Reactive] public string ProxyStatus { get; set; } = "等待检测";
    [Reactive] public string ProxyStatusDetail { get; set; } = "点击“重新检测”比较直连与代理出口。";
    [Reactive] public string LastChecked { get; set; } = "尚未检测";
    [Reactive] public bool IsChecking { get; set; }
    [Reactive] public bool IsProxyEffective { get; set; }

    public ReactiveCommand<Unit, Unit> RefreshCmd { get; }

    public IpCheckViewModel()
    {
        RefreshCmd = ReactiveCommand.CreateFromTask(RefreshAsync);
    }

    public async Task RefreshAsync()
    {
        if (IsChecking)
        {
            return;
        }

        IsChecking = true;
        ProxyStatus = "正在检测";
        ProxyStatusDetail = "正在分别请求直连网络和本地 SOCKS 代理出口……";

        try
        {
            var port = AppManager.Instance.GetLocalPort(EInboundProtocol.socks);
            var proxy = new WebProxy($"socks5://{Global.Loopback}:{port}");

            var directInfoTask = ConnectionHandler.GetIPInfo(null);
            var proxyInfoTask = ConnectionHandler.GetIPInfo(proxy);
            var directLatencyTask = ConnectionHandler.GetRealPingTime(null);
            var proxyLatencyTask = ConnectionHandler.GetRealPingTime(proxy);

            await Task.WhenAll(directInfoTask, proxyInfoTask, directLatencyTask, proxyLatencyTask);

            var directInfo = await directInfoTask;
            var proxyInfo = await proxyInfoTask;
            var directMs = await directLatencyTask;
            var proxyMs = await proxyLatencyTask;

            DirectIp = directInfo?.Ip ?? "检测失败";
            DirectCountry = NormalizeCountry(directInfo?.Country);
            DirectLatency = FormatLatency(directMs);

            ProxyIp = proxyInfo?.Ip ?? "检测失败";
            ProxyCountry = NormalizeCountry(proxyInfo?.Country);
            ProxyLatency = FormatLatency(proxyMs);

            var directIp = directInfo?.Ip;
            var proxyIp = proxyInfo?.Ip;
            var directOk = directIp.IsNotEmpty();
            var proxyOk = proxyIp.IsNotEmpty();
            IsProxyEffective = directOk && proxyOk && !string.Equals(directIp, proxyIp, StringComparison.OrdinalIgnoreCase);

            if (!proxyOk)
            {
                ProxyStatus = "代理不可用";
                ProxyStatusDetail = $"无法通过 127.0.0.1:{port} 获取出口 IP，请先启动核心或检查本地 SOCKS 端口。";
            }
            else if (!directOk)
            {
                ProxyStatus = "代理可连接";
                ProxyStatusDetail = "代理出口检测成功，但直连 IP 检测失败，暂时无法比较是否已切换出口。";
            }
            else if (IsProxyEffective)
            {
                ProxyStatus = "代理已生效";
                ProxyStatusDetail = $"直连 {DirectIp} → 代理 {ProxyIp}，出口地址已发生变化。";
            }
            else
            {
                ProxyStatus = "出口未变化";
                ProxyStatusDetail = "直连 IP 与代理 IP 相同。可能正在使用直连规则、系统代理未接管，或节点出口与本地网络相同。";
            }
        }
        catch (Exception ex)
        {
            Logging.SaveLog(nameof(IpCheckViewModel), ex);
            ProxyStatus = "检测异常";
            ProxyStatusDetail = ex.Message;
            IsProxyEffective = false;
        }
        finally
        {
            LastChecked = $"最后检测：{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            IsChecking = false;
        }
    }

    private static string NormalizeCountry(string? country)
    {
        return country.IsNullOrEmpty() || string.Equals(country, "unknown", StringComparison.OrdinalIgnoreCase)
            ? "未知地区"
            : country!;
    }

    private static string FormatLatency(int latency)
    {
        return latency > 0 ? $"{latency} ms" : "超时";
    }
}
