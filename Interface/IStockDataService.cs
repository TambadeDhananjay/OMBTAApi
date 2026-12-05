public interface IBSDataService
{
    public Task<StockApiResponse> GetStockDetail(string symbol);
    public Task<StockApiResponse> GetStockPrices(string symbol, int page = 1, int pageSize = 50);
    public Task<StockApiResponse> GetRatios(string symbol);
    public Task<StockApiResponse> GetTechnicalIndicators(
        string symbol,
        int page = 1,
        int pageSize = 50,
        int smaPeriod = 20,
        int emaPeriod = 20,
        int rsiPeriod = 14);

    public Task<StockApiResponse> GetShareholdingpattern(string symbol, int page = 1, int pageSize = 50);
    public Task<StockApiResponse> GetFinancialData(string symbol, string periodType = "quarterly", int page = 1, int pageSize = 50);
    public Task<StockApiResponse> GetMfHoldings(string symbol, int page = 1, int pageSize = 20);
    public Task<StockApiResponse> GetMarketFIIDIIDailyActvity(string symbol, int periodInMonth = 1);
    public Task<StockApiResponse> GetStockBulkDeals(string symbol, int page = 1, int pageSize = 20);
    public Task<StockApiResponse> GetStockBlockDeals(string symbol, int page = 1, int pageSize = 20);
    public Task<StockApiResponse> GetStockInsiderTrade(string symbol, int page = 1, int pageSize = 20);
}