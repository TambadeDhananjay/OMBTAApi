using System.ComponentModel;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using OMBTAApi.Configuration;

public class BSDataService : IBSDataService
{
    private readonly HttpClient _client;
    private readonly IConfigSettings _config;
    private readonly ILogger<BSDataService> _logger;
    private readonly CacheHelper _cache;

    public BSDataService(HttpClient client, IConfigSettings config, ILogger<BSDataService> logger, CacheHelper cache)
    {
        _client = client;
        _config = config;
        _logger = logger;
        _cache = cache;

        if (!string.IsNullOrWhiteSpace(_config.BSApiKey))
        {
            _client.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", _config.BSApiKey);
        }
    }

    private async Task<StockApiResponse> ExecuteGetAsync(
        string operation,
        string symbol,
        Func<string> urlFactory)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return CreateErrorResponse(HttpStatusCode.BadRequest, operation, "A stock ticker symbol is required.");
        }

        if (!Uri.TryCreate(_config.BSBaseUrl, UriKind.Absolute, out _))
        {
            return CreateErrorResponse(
                HttpStatusCode.InternalServerError,
                operation,
                "The BS API base URL is not configured correctly.");
        }

        string url = urlFactory();

        try
        {
            using HttpResponseMessage response = await _cache.GetOrCreateResponseAsync(url, () => _client.GetAsync(url));
            return new StockApiResponse(
                (int)response.StatusCode,
                response.Content.Headers.ContentType?.ToString() ?? "application/json",
                await response.Content.ReadAsStringAsync());
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "The {Operation} request timed out.", operation);
            return CreateErrorResponse(HttpStatusCode.GatewayTimeout, operation, "The BS API request timed out.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "The {Operation} request failed.", operation);
            return CreateErrorResponse(HttpStatusCode.BadGateway, operation, "The BS API could not be reached.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while executing {Operation}.", operation);
            return CreateErrorResponse(HttpStatusCode.InternalServerError, operation,
                "An unexpected error occurred while retrieving BS API data.");
        }
    }

    private static StockApiResponse CreateErrorResponse(
        HttpStatusCode statusCode,
        string operation,
        string message)
    {
        return new StockApiResponse(
            (int)statusCode,
            "application/json",
            JsonSerializer.Serialize(new { operation, error = message }));
    }

    [Description("Get full company info with latest EOD price for a ticker.")]
    public async Task<StockApiResponse> GetStockDetail(
        [Description("The stock ticker symbol to retrieve company details for.")] string symbol)
    {
        return await ExecuteGetAsync(
            nameof(GetStockDetail),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}");
    }

    [Description("Get Historical daily OHLCV prices for a ticker.")]
    public async Task<StockApiResponse> GetStockPrices(
        [Description("The stock ticker symbol to retrieve historical prices for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of price records to return per page.")] int pageSize = 50)
    {
        return await ExecuteGetAsync(
            nameof(GetStockPrices),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/prices?page={page}&page_size={pageSize}");
    }

    [Description("Get Valuation/profitability ratios for a ticker (Price to Earning, Price to Book, ROE, ROCE, dividend yield, market cap, book value, 52-week high/low). Computed on read from the latest price and the latest annual financial statement.")]
    public async Task<StockApiResponse> GetRatios(
        [Description("The stock ticker symbol to retrieve valuation and profitability ratios for.")] string symbol)
    {
        return await ExecuteGetAsync(
            nameof(GetRatios),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/ratios");
    }

    [Description("GET SMA, EMA, RSI, and MACD for a ticker, computed on read from daily closing prices already ingested.")]
    public async Task<StockApiResponse> GetTechnicalIndicators(
        [Description("The stock ticker symbol to calculate technical indicators for.")] string symbol,
        [Description("The 1-based page number of daily closing-price records to use.")] int page = 1,
        [Description("The number of daily closing-price records per page.")] int pageSize = 50,
        [Description("The lookback period used to calculate the simple moving average.")] int smaPeriod = 20,
        [Description("The lookback period used to calculate the exponential moving average.")] int emaPeriod = 20,
        [Description("The lookback period used to calculate the relative strength index.")] int rsiPeriod = 14)
    {
        return await ExecuteGetAsync(
            nameof(GetTechnicalIndicators),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/technical-indicators" +
                  $"?page={page}&page_size={pageSize}&sma_period={smaPeriod}&ema_period={emaPeriod}&rsi_period={rsiPeriod}");
    }

    [Description("GET Quarterly shareholding pattern (promoter/public/employee-trust split, with FII/DII/mutual-fund/individual sub-splits where NSE's filing reports them) for a ticker.")]
    public async Task<StockApiResponse> GetShareholdingpattern(
        [Description("The stock ticker symbol to retrieve quarterly shareholding data for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of quarterly shareholding records to return per page.")] int pageSize = 50)
    {
        return await ExecuteGetAsync(
            nameof(GetShareholdingpattern),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/shareholding?page={page}&page_size={pageSize}");
    }

    [Description("GET Quarterly or annual P&L data. Full breakdown includes revenue, expense line items, operating profit/EBITDA (derived), tax breakdown, net profit with minority-interest split, EPS (basic + diluted), capital structure, and segment-wise revenue/results.")]
    public async Task<StockApiResponse> GetFinancialData(
        [Description("The stock ticker symbol to retrieve financial statements for.")] string symbol,
        [Description("The financial statement interval to retrieve: quarterly or annual.")] string periodType = "quarterly",
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of financial statement records to return per page.")] int pageSize = 50)
    {
        return await ExecuteGetAsync(
            nameof(GetFinancialData),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/financials?period_type={Uri.EscapeDataString(periodType)}&page={page}&page_size={pageSize}");
    }

    [Description("GET Mutual fund holdings for a stock — which MF schemes hold this stock, with position size and month-over-month quantity change.")]
    public async Task<StockApiResponse> GetMfHoldings(
        [Description("The stock ticker symbol to retrieve mutual fund holdings for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of mutual fund holding records to return per page.")] int pageSize = 20)
    {
        return await ExecuteGetAsync(
            nameof(GetMfHoldings),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/mf-holdings?page={page}&page_size={pageSize}");
    }

    [Description("GET Daily FII/DII aggregate cash market activity (buy/sell/net in ₹ Crores).")]
    public async Task<StockApiResponse> GetMarketFIIDIIDailyActvity(
        [Description("The stock ticker symbol associated with the market activity request.")] string symbol,
        [Description("The number of months of daily FII/DII activity to retrieve, counting back from today.")] int periodInMonth = 1)
    {
        string toDateString = DateTime.Today.ToString("yyyy-MM-dd");
        string fromDateString = DateTime.Today.AddMonths(-periodInMonth).ToString("yyyy-MM-dd");

        return await ExecuteGetAsync(
            nameof(GetMarketFIIDIIDailyActvity),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/market/fii-dii?from={fromDateString}&to={toDateString}");
    }

    [Description("GET Bulk deals for a ticker — large trades where one client traded &gt;0.5% of listed equity in a single day.")]
    public async Task<StockApiResponse> GetStockBulkDeals(
        [Description("The stock ticker symbol to retrieve bulk deals for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of bulk deal records to return per page.")] int pageSize = 20)
    {
        return await ExecuteGetAsync(
            nameof(GetStockBulkDeals),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/bulk-deals?page={page}&page_size={pageSize}");
    }

    [Description("GET Block deals for a ticker — large trades executed in the exchange's dedicated block window.")]
    public async Task<StockApiResponse> GetStockBlockDeals(
        [Description("The stock ticker symbol to retrieve block deals for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of block deal records to return per page.")] int pageSize = 20)
    {
        return await ExecuteGetAsync(
            nameof(GetStockBlockDeals),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/block-deals?page={page}&page_size={pageSize}");
    }

    [Description("GET Insider / promoter (SEBI PIT) disclosures for a ticker.")]
    public async Task<StockApiResponse> GetStockInsiderTrade(
        [Description("The stock ticker symbol to retrieve insider and promoter disclosures for.")] string symbol,
        [Description("The 1-based page number of results to retrieve.")] int page = 1,
        [Description("The number of insider trade records to return per page.")] int pageSize = 20)
    {
        return await ExecuteGetAsync(
            nameof(GetStockInsiderTrade),
            symbol,
            () => $"{_config.BSBaseUrl.TrimEnd('/')}/v1/stocks/{Uri.EscapeDataString(symbol)}/insider-trades?page={page}&page_size={pageSize}");
    }
}