using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SD.Nemo.BAL.DtoModels.ApiSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Utilities
{
    public class SandboxAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public SandboxAuthService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        // Pass ApiSetting so this service is generic

        public async Task<string> AuthenticateAsync(ApiSetting settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            var cacheKey = $"sandbox_token_{settings.ApiKey}";
            if (_cache.TryGetValue<string>(cacheKey, out var cachedToken))
                return cachedToken;

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.BaseAddress = new Uri(settings.BaseUrl);

            var req = new HttpRequestMessage(HttpMethod.Post, "authenticate");
            req.Headers.Add("x-api-key", settings.ApiKey);
            req.Headers.Add("x-api-secret", settings.ApiSecret ?? "");
            if (!string.IsNullOrEmpty(settings.ApiVersion))
                req.Headers.Add("x-api-version", settings.ApiVersion);

            var resp = await _httpClient.SendAsync(req);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();

            //if (!resp.IsSuccessStatusCode)
            //    throw new Exception($"Auth failed: {resp.StatusCode} - {json}");

            var auth = JsonSerializer.Deserialize<AuthenticateResponseDto>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var token = auth?.AccessToken
                        ?? auth?.Data?.AccessToken
                        ?? throw new Exception("Empty token from auth");
            // cache for 23 hours
            _cache.Set(cacheKey, token, TimeSpan.FromHours(23));
            return token;
        }



       
    }
}
