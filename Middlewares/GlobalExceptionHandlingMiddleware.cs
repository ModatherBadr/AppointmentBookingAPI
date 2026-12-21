using System.Net;
using System.Text.Json;

namespace AppointmentBookingAPI.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex,"An unexpected error occurred.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;  // نحدد حالة الاستجابة التي سنرسلها إلى المستخدم

                context.Response.ContentType = "application/json";  // هذا السطر يخبر العميل بنوع البيانات التي سيرسلها السيرفر 

                var response = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = "An unexpected error occurred. Please try again later."
                };

                var jsonResponse = JsonSerializer.Serialize(response);  // Convert the Object to Json

                await context.Response.WriteAsync(jsonResponse);  // هذا السطر يكتب محتوى JSON داخل HTTP Response ويرسله ضمن الاستجابة.
            }
        }
    }
}
