namespace Ecom.Api.Helper
{
    public static class  ResponseAPI
    {
        public static object SuccessResponse(object? data = null, string message = "Success",int statusCode =200)
        {
            return new
            {
                success = true,
                StatusCode = statusCode,
               Message = message,
               Data=  data
            };
        }


        public static object ErrorResponse(string? message=null , int statusCode = 400,string? details =null)
        {
            return new
            {
                success = false,
                StatusCode = statusCode,
                Message = message ?? GetMessageError(statusCode),
                Details = details

            }; 
        }
        private static string? GetMessageError(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => null
            };
        }

    }
}

