using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

public class CacheHelper
{
    private static readonly TimeSpan IstOffset = TimeSpan.FromMinutes(330);

    private readonly IDistributedCache _cache;
    private readonly ILogger<CacheHelper> _logger;

    public CacheHelper(IDistributedCache cache, ILogger<CacheHelper> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public Task SetCacheAsync<T>(string key, T value, TimeSpan expiry) =>
        _cache.SetStringAsync(
            key,
            JsonSerializer.Serialize(value),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry
            });

    public async Task<T?> GetCacheAsync<T>(string key)
    {
        var value = await _cache.GetStringAsync(key);

        return value is null
            ? default
            : JsonSerializer.Deserialize<T>(value);
    }

    public async Task<HttpResponseMessage> GetOrCreateResponseAsync(
        string url,
        Func<Task<HttpResponseMessage>> request)
    {
        string key = $"bs-data:{url}";

        try
        {
            CachedResponse? cached = await GetCacheAsync<CachedResponse>(key);
            if (cached is not null) return CreateResponse(cached);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unable to read cached response; fetching fresh data.");
        }

        HttpResponseMessage response = await request();
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var cached = new CachedResponse(
                    (int)response.StatusCode,
                    await response.Content.ReadAsStringAsync(),
                    response.Content.Headers.ContentType?.MediaType);
                await SetCacheAsync(key, cached, TimeUntilNextIstMidnight());
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unable to cache response.");
            }
        }

        return response;
    }

    private static HttpResponseMessage CreateResponse(CachedResponse cached) =>
        new((HttpStatusCode)cached.StatusCode)
        {
            Content = new StringContent(
                cached.Content,
                Encoding.UTF8,
                cached.ContentType ?? "application/json")
        };

    private static TimeSpan TimeUntilNextIstMidnight()
    {
        DateTimeOffset nowInIst = DateTimeOffset.UtcNow.ToOffset(IstOffset);
        var nextMidnightInIst = new DateTimeOffset(nowInIst.Date.AddDays(1), IstOffset);
        return nextMidnightInIst - nowInIst;
    }

    private sealed record CachedResponse(int StatusCode, string Content, string? ContentType);
}