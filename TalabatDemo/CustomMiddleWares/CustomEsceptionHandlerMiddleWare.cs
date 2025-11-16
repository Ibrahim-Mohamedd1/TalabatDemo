using DomainLayer.Exceptions;
using Microsoft.AspNetCore.Http;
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

            //Create Response Object
            var response = new ErrorToReturn()
            {
                ErrorMessage = ex.Message
            };


            //Set Status Code Dor Response
            httpContext.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                BadRequestException badRequestEx => GeTBadRequestErrors(badRequestEx , response),
                _ => StatusCodes.Status500InternalServerError
            };
            response.StatusCode = httpContext.Response.StatusCode;


            
            //Return Object As Json
            await httpContext.Response.WriteAsJsonAsync(response);
        }


        private static int GeTBadRequestErrors(BadRequestException badRequestException , ErrorToReturn response)
        {
            response.Errors = badRequestException.Errors;
            return StatusCodes.Status400BadRequest;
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
