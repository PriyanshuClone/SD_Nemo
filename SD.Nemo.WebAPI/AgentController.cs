using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Agent.Controllers
{
    /// <summary>
    /// API Controller for AI Agent actions
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Only Admin users can use the agent
    public class AgentController : ControllerBase
    {
        private readonly AgentActionService _actionService;
        private readonly ILogger<AgentController> _logger;
        private readonly string _baseUrl;

        public AgentController(
            AgentActionService actionService,
            ILogger<AgentController> logger,
            IConfiguration configuration)
        {
            _actionService = actionService;
            _logger = logger;
            _baseUrl = configuration["BaseUrl"] ?? "https://localhost:5001";
        }

        /// <summary>
        /// Execute an AI-generated action
        /// </summary>
        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteAction([FromBody] AgentActionRequest request)
        {
            try
            {
                // Get JWT token from current user
                var token = HttpContext.Request.Headers["Authorization"]
                    .ToString()
                    .Replace("Bearer ", "");

                if (string.IsNullOrEmpty(token))
                {
                    return Unauthorized("JWT token is required");
                }

                // Execute the action
                var result = await _actionService.ExecuteActionAsync(request, token, _baseUrl);

                if (result.Success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = result.Message,
                        data = result.Data
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = result.Error
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExecuteAction");
                return StatusCode(500, new
                {
                    success = false,
                    error = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Get available actions manifest
        /// </summary>
        [HttpGet("actions")]
        [AllowAnonymous] // Allow reading actions without auth (for AI model)
        public IActionResult GetActions()
        {
            try
            {
                var actionsPath = Path.Combine(Directory.GetCurrentDirectory(), "agent", "actions.json");
                if (System.IO.File.Exists(actionsPath))
                {
                    var json = System.IO.File.ReadAllText(actionsPath);
                    return Content(json, "application/json");
                }
                return NotFound("Actions manifest not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading actions");
                return StatusCode(500, new { error = "Failed to load actions" });
            }
        }
    }
}

