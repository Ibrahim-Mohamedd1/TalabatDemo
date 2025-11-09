using DomainLayer.Exceptions;
using Shared.ErrorModels;
using System.Text.Json;

namespace TalabatDemo.CustomMiddleWares
{
    public class CustomEsceptionHandlerMiddleWare
    {
        private RequestDelegate _next;
        private ILogger<CustomEsceptionHandlerMiddleWare> _logger;

        public CustomEsceptionHandlerMiddleWare(RequestDelegate Next , ILogger<CustomEsceptionHandlerMiddleWare> Logger)
        {
            _next = Next;
            _logger = Logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next.Invoke(httpContext);
                await HandleNotFoundEndPointAsync(httpContext);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Somthing Went Worng");
                await HandleExcepyionAsync(httpContext, ex);

            }
        }

        private static async Task HandleExcepyionAsync(HttpContext httpContext, Exception ex)
        {
            //Set Status Code Dor Response
            httpContext.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            //Create Response Object
            var response = new ErrorToReturn()
            {
                StatusCode = httpContext.Response.StatusCode,
                ErrorMessage = ex.Message
            };
            //Return Object As Json
            await httpContext.Response.WriteAsJsonAsync(response);
        }

        private static async Task HandleNotFoundEndPointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var response = new ErrorToReturn()
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    ErrorMessage = $"End Point {httpContext.Request.Path} is Not Found"
                };
                await httpContext.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
