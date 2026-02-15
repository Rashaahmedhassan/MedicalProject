namespace Medical.Application.Common;

public static class ResponseHandler
{
    public static ResponseResult<T> Success<T>(T data, string message = "Success")
    {
        return new ResponseResult<T>
        {
            Success = true,
            StatusCode = 200,
            Message = message,
            Data = data
        };
    }

    public static ResponseResult<T> Created<T>(T data, string message = "Created successfully")
    {
        return new ResponseResult<T>
        {
            Success = true,
            StatusCode = 201,
            Message = message,
            Data = data
        };
    }

    public static ResponseResult<T> Fail<T>(string message, int statusCode = 400)
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message
        };
    }

    public static ResponseResult<T> ValidationFail<T>(List<string> errors)
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = 422,
            Message = "Validation Error",
            Errors = errors
        };
    }

    public static ResponseResult<T> NotFound<T>(string message = "Not Found")
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = 404,
            Message = message
        };
    }

    public static ResponseResult<T> Unauthorized<T>(string message = "Unauthorized")
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = 401,
            Message = message
        };
    }

    public static ResponseResult<T> Forbidden<T>(string message = "Forbidden")
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = 403,
            Message = message
        };
    }

    public static ResponseResult<T> ServerError<T>(string message = "Internal Server Error")
    {
        return new ResponseResult<T>
        {
            Success = false,
            StatusCode = 500,
            Message = message
        };
    }
}
