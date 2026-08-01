using System.Net;
using System.Text.Json;
using FleetTracker.Application.Exceptions;
using FleetTracker.Domain.Exceptions;

namespace FleetTracker.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch(Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = context.Response;

        var errorDto = new ErrorDto();

        switch (exception)
        {
            case DomainException domainEx:
                response.StatusCode = (int)HttpStatusCode.BadRequest; //400
                errorDto.Message = domainEx.Message;
                errorDto.Code = "BusinessRuleViolation";
                break;
            
            case NotFoundException notFoundEx:
                response.StatusCode = (int)HttpStatusCode.NotFound; //404
                errorDto.Message = notFoundEx.Message;
                errorDto.Code = "NotFound";
                break;
            
            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError; //500
                errorDto.Message = "Internal server error. Please try again later.";
                errorDto.Code = "ServerError";
                _logger.LogError(exception, "Unhandled exception occured");
                break;
        }

        var result = JsonSerializer.Serialize(errorDto);
        await context.Response.WriteAsync(result);
    }
}

public class ErrorDto{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty; 
}

