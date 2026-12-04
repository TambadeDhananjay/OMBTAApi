public interface IBSDataService
{
    public Task<HttpResponseMessage> GetStockDetail(string symbol);
    public Task<HttpResponseMessage> GetStockPrices(string symbol, int page = 1, int pageSize = 50);
    public Task<HttpResponseMessage> GetRatios(string symbol);
    public Task<HttpResponseMessage> GetTechnicalIndicators(
        string symbol,
        int page = 1,
        int pageSize = 50,
        int smaPeriod = 20,
        int emaPeriod = 20,
        int rsiPeriod = 14);

    public Task<HttpResponseMessage> GetShareholdingpattern(string symbol, int page = 1, int pageSize = 50);
    public Task<HttpResponseMessage> GetFinancialData(string symbol, string periodType = "quarterly", int page = 1, int pageSize = 50);
    public Task<HttpResponseMessage> GetMfHoldings(string symbol, int page = 1, int pageSize = 20);
    public Task<HttpResponseMessage> GetMarketFIIDIIDailyActvity(string symbol, int periodInMonth = 1);
    public Task<HttpResponseMessage> GetStockBulkDeals(string symbol, int page = 1, int pageSize = 20);
    public Task<HttpResponseMessage> GetStockBlockDeals(string symbol, int page = 1, int pageSize = 20);
    public Task<HttpResponseMessage> GetStockInsiderTrade(string symbol, int page = 1, int pageSize = 20);
}