using System.Net;

namespace TradeR.UI.Api
{
    public static class ApiErrors
    {
        public static ApiError Http(HttpStatusCode statusCode)
        {
            return new ApiError("Api.Http", $"The server returned HTTP {(int)statusCode} ({statusCode}).");
        }

        public static ApiError InvalidRequest(IEnumerable<string> messages)
        {
            return new ApiError("Api.InvalidRequest", string.Join(" ", messages));
        }

        public static ApiError InvalidResponse()
        {
            return new ApiError("Api.InvalidResponse", "The server returned a response that couldn't be read.");
        }

        public static ApiError TimedOut()
        {
            return new ApiError("Api.TimedOut", "The server took too long to respond.");
        }

        public static ApiError Unavailable()
        {
            return new ApiError("Api.Unavailable", "The server couldn't be reached.");
        }
    }
}
