using System.Net.Http.Json;
using System.Text.Json;

namespace TradeR.UI.Api
{
    internal static class HttpClientExtensions
    {
        public static async Task<ApiResult<T>> SendForResultAsync<T>(
            this HttpClient httpClient,
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            try
            {
                using (request)
                using (var response = await httpClient.SendAsync(request, cancellationToken))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return await ReadErrorAsync(response, cancellationToken);
                    }

                    var value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);

                    return value is null ? ApiErrors.InvalidResponse() : value;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                return ApiErrors.TimedOut();
            }
            catch (HttpRequestException)
            {
                return ApiErrors.Unavailable();
            }
            catch (JsonException)
            {
                return ApiErrors.InvalidResponse();
            }
        }

        private static async Task<ApiError> ReadErrorAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            try
            {
                var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(cancellationToken);

                if (body?.Error is not null)
                {
                    return body.Error;
                }

                if (body?.Errors is { Count: > 0 })
                {
                    return ApiErrors.InvalidRequest(body.Errors.Values.SelectMany(messages => messages));
                }
            }
            catch (JsonException)
            {
            }

            return ApiErrors.Http(response.StatusCode);
        }
    }
}
