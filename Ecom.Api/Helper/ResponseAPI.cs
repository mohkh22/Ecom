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


        public static object ErrorResponse(string message = "Error", int statusCode = 400)
        {
            return new
            {
                success = false,
                StatusCode = statusCode,
                Message = message
            };
        }
    }
}

