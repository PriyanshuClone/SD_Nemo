using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Agent
{
    /// <summary>
    /// Middleware service that executes AI-generated actions
    /// </summary>
    public class AgentActionService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AgentActionService> _logger;
        private readonly List<ActionDefinition> _actions;

        public AgentActionService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<AgentActionService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            _actions = LoadActions();
        }

        public async Task<ActionExecutionResult> ExecuteActionAsync(
            AgentActionRequest request,
            string jwtToken,
            string baseUrl)
        {
            try
            {
                // Validate action exists
                var action = _actions.FirstOrDefault(a => a.Name == request.Action);
                if (action == null)
                {
                    return new ActionExecutionResult
                    {
                        Success = false,
                        Error = $"Action '{request.Action}' not found in manifest"
                    };
                }

                // Validate required parameters
                var validationResult = ValidateParameters(action, request.Data);
                if (!validationResult.IsValid)
                {
                    return new ActionExecutionResult
                    {
                        Success = false,
                        Error = $"Validation failed: {validationResult.ErrorMessage}"
                    };
                }

                // Build URL with path parameters
                var url = BuildUrl(action.Url, request.Data);

                // Create HTTP request
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", jwtToken);
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response;

                // Execute based on HTTP method
                switch (action.Method.ToUpper())
                {
                    case "GET":
                        response = await client.GetAsync($"{baseUrl}{url}");
                        break;

                    case "POST":
                        var postContent = BuildRequestBody(action, request.Data);
                        response = await client.PostAsync($"{baseUrl}{url}", postContent);
                        break;

                    case "PUT":
                        var putContent = BuildRequestBody(action, request.Data);
                        response = await client.PutAsync($"{baseUrl}{url}", putContent);
                        break;

                    case "DELETE":
                        response = await client.DeleteAsync($"{baseUrl}{url}");
                        break;

                    default:
                        return new ActionExecutionResult
                        {
                            Success = false,
                            Error = $"Unsupported HTTP method: {action.Method}"
                        };
                }

                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new ActionExecutionResult
                    {
                        Success = true,
                        Data = JsonSerializer.Deserialize<object>(responseContent),
                        Message = GetSuccessMessage(action, request.Data)
                    };
                }
                else
                {
                    return new ActionExecutionResult
                    {
                        Success = false,
                        Error = $"API Error ({response.StatusCode}): {responseContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing action {Action}", request.Action);
                return new ActionExecutionResult
                {
                    Success = false,
                    Error = $"Execution error: {ex.Message}"
                };
            }
        }

        private string BuildUrl(string urlTemplate, Dictionary<string, object> data)
        {
            var url = urlTemplate;
            foreach (var param in data)
            {
                url = url.Replace($"{{{param.Key}}}", param.Value?.ToString() ?? "");
            }
            return url;
        }

        private StringContent BuildRequestBody(ActionDefinition action, Dictionary<string, object> data)
        {
            // Filter out path parameters and query parameters
            var bodyData = new Dictionary<string, object>();
            var urlParams = ExtractUrlParameters(action.Url);

            foreach (var param in data)
            {
                if (!urlParams.Contains(param.Key) && 
                    action.Params.ContainsKey(param.Key))
                {
                    bodyData[param.Key] = param.Value;
                }
            }

            var json = JsonSerializer.Serialize(bodyData);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private List<string> ExtractUrlParameters(string url)
        {
            var parameters = new List<string>();
            var parts = url.Split('/');
            foreach (var part in parts)
            {
                if (part.StartsWith("{") && part.EndsWith("}"))
                {
                    parameters.Add(part.Trim('{', '}'));
                }
            }
            return parameters;
        }

        private ValidationResult ValidateParameters(
            ActionDefinition action,
            Dictionary<string, object> data)
        {
            var urlParams = ExtractUrlParameters(action.Url);
            var requiredParams = new List<string>();

            // Check URL parameters
            foreach (var urlParam in urlParams)
            {
                if (!data.ContainsKey(urlParam))
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = $"Missing required URL parameter: {urlParam}"
                    };
                }
            }

            // For POST/PUT, validate body parameters based on action requirements
            if (action.Method == "POST" || action.Method == "PUT")
            {
                // Basic validation - can be extended
                foreach (var param in action.Params)
                {
                    if (!urlParams.Contains(param.Key))
                    {
                        // Check if it's a required field (not nullable)
                        if (!data.ContainsKey(param.Key) && 
                            !param.Key.EndsWith("Id") && // IDs might be optional
                            param.Key != "Description") // Optional fields
                        {
                            // This is a soft check - adjust based on your requirements
                        }
                    }
                }
            }

            return new ValidationResult { IsValid = true };
        }

        private string GetSuccessMessage(ActionDefinition action, Dictionary<string, object> data)
        {
            return action.Method switch
            {
                "POST" => $"Successfully created {action.Name.Replace("add_", "").Replace("_", " ")}",
                "PUT" => $"Successfully updated {action.Name.Replace("update_", "").Replace("_", " ")}",
                "DELETE" => $"Successfully deleted {action.Name.Replace("delete_", "").Replace("_", " ")}",
                "GET" => $"Retrieved {action.Name.Replace("get_", "").Replace("list_", "").Replace("_", " ")}",
                _ => "Action completed successfully"
            };
        }

        private List<ActionDefinition> LoadActions()
        {
            try
            {
                var actionsPath = Path.Combine(Directory.GetCurrentDirectory(), "agent", "actions.json");
                if (File.Exists(actionsPath))
                {
                    var json = File.ReadAllText(actionsPath);
                    return JsonSerializer.Deserialize<List<ActionDefinition>>(json, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ActionDefinition>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading actions.json");
            }
            return new List<ActionDefinition>();
        }
    }

    public class AgentActionRequest
    {
        public string Action { get; set; } = string.Empty;
        public Dictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
    }

    public class ActionExecutionResult
    {
        public bool Success { get; set; }
        public object? Data { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class ActionDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public Dictionary<string, string> Params { get; set; } = new Dictionary<string, string>();
    }
}

