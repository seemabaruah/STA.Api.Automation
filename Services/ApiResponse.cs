using System.Net;
using System.Text.Json.Nodes;

namespace STA.Api.Automation.Services;

public sealed record ApiResponse(HttpStatusCode StatusCode, JsonNode? Body);
