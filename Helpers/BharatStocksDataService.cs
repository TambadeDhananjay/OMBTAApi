using OMBTAApi.Configuration;

public class BSDataService : IBSDataService
{
    private readonly HttpClient _client;
    private readonly IConfigSettings _config;

    public BSDataService(HttpClient client, IConfigSettings config)
    {
        _client = client;
        _config = config;

        if (!string.IsNullOrWhiteSpace(_config.BSApiKey))
        {
            _client.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", _config.BSApiKey);
        }
    }

    public async Task<HttpResponseMessage> GetStockDetail(string symbol)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetStockPrices(string symbol, int page = 1, int pageSize = 50)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/prices?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetRatios(string symbol)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/ratios";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetTechnicalIndicators(
        string symbol,
        int page = 1,
        int pageSize = 50,
        int smaPeriod = 20,
        int emaPeriod = 20,
        int rsiPeriod = 14)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/technical-indicators" +
                     $"?page={page}&page_size={pageSize}&sma_period={smaPeriod}&ema_period={emaPeriod}&rsi_period={rsiPeriod}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetShareholdingpattern(string symbol, int page = 1, int pageSize = 50)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/shareholding?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetFinancialData(string symbol, string periodType = "quarterly", int page = 1, int pageSize = 50)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/financials?period_type={periodType}&page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetMfHoldings(string symbol, int page = 1, int pageSize = 20)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/mf-holdings?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetMarketFIIDIIDailyActvity(string symbol, int periodInMonth = 1)
    {
        var baseUrl = _config.BSBaseUrl;
        string toDateString = DateTime.Today.ToString("yyyy-MM-dd");
        string fromDateString = DateTime.Today.AddMonths(-periodInMonth).ToString("yyyy-MM-dd");

        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/market/fii-dii?from={fromDateString}&to={toDateString}";
        return await _client.GetAsync(apiUrl);
    }
    public async Task<HttpResponseMessage> GetStockBulkDeals(string symbol, int page = 1, int pageSize = 20)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/bulk-deals?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetStockBlockDeals(string symbol, int page = 1, int pageSize = 20)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/block-deals?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }

    public async Task<HttpResponseMessage> GetStockInsiderTrade(string symbol, int page = 1, int pageSize = 20)
    {
        var baseUrl = _config.BSBaseUrl;
        var apiUrl = $"{baseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/insider-trades?page={page}&page_size={pageSize}";
        return await _client.GetAsync(apiUrl);
    }
}