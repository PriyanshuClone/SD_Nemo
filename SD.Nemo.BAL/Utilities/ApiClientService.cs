using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace SD.Nemo.BAL.Utilities
{
    public class ApiClientService
    {
        private readonly HttpClient _httpClient;
        private string _token;   // store token
        private string _apiKey;

        public ApiClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        

        public void ConfigureWithToken(string baseUrl, string token, string apiKey = null)
        {
            _httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.DefaultRequestHeaders.Clear();
            //_httpClient.DefaultRequestHeaders.Add("Authorization", token);
            _httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token);

            if (!string.IsNullOrEmpty(apiKey))
                _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            _httpClient.BaseAddress = new Uri(baseUrl);
            _token = token;
            _apiKey = apiKey;
        }

       

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null, // keep exact names like @entity
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

             var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = content
            };

            request.Headers.Authorization = new AuthenticationHeaderValue(_token);

            //"Bearer",
            //if (!string.IsNullOrEmpty(_apiKey))
            //    request.Headers.Add("x-api-key", _apiKey);
            if (!string.IsNullOrEmpty(_apiKey))
                request.Headers.TryAddWithoutValidation("x-api-key", _apiKey);

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.SendAsync(request);

            //var response = await _httpClient.PostAsync(endpoint, content);

            var responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"POST {endpoint} Request: {json}");
            Console.WriteLine($"Response Status: {(int)response.StatusCode} {response.ReasonPhrase}");
            Console.WriteLine("Raw Response:");
            Console.WriteLine(responseString);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"API Error ({response.StatusCode}): {responseString}");

            return JsonSerializer.Deserialize<TResponse>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

    }
}
