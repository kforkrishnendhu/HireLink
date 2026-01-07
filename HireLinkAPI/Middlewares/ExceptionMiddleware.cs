namespace HireLinkAPI.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next,
                                    ILogger<ExceptionMiddleware> logger,
                                    IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled Exception occured");
                context.Response.ContentType = "application/json";

                int statusCode;
                object response;

                switch (ex)
                {
                    case FluentValidation.ValidationException validationEx:
                        statusCode = (int)HttpStatusCode.BadRequest;
                        response = new
                        {
                            success = false,
                            errors = validationEx.Errors.Select(e => new
                            {
                                field = e.PropertyName,
                                message = e.ErrorMessage
                            })
                        };
                        break;

                    case NotFoundException:
                        statusCode = (int)HttpStatusCode.NotFound;
                        response = new
                        {
                            success = false,
                            ex.Message
                        };
                        break;

                    case BadRequestException:
                        statusCode = (int)HttpStatusCode.BadRequest;
                        response = new
                        {
                            success = false,
                            ex.Message
                        };
                        break;

                    case UnauthorizedException:
                        statusCode = (int)HttpStatusCode.Unauthorized;
                        response = new
                        {
                            success = false,
                            ex.Message
                        };
                        break;

                    case ForbiddenException:
                        statusCode = (int)HttpStatusCode.Forbidden;
                        response = new
                        {
                            success = false,
                            ex.Message
                        };
                        break;
                    case EmailSendException:
                        statusCode = 500;
                        response = new
                        {
                            success = false,
                            ex.Message
                        };
                        break;

                    default:
                        statusCode = (int)HttpStatusCode.InternalServerError;
                        response = new
                        {
                            success = false,
                            message = _env.IsDevelopment()
                                ? ex.Message
                                : "An unexpected error occurred",
                            stackTrace = _env.IsDevelopment()
                                ? ex.StackTrace
                                : null
                        };
                        break;
                }

                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));

            }
        }
    }
}