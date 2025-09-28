
namespace GitHubRestApiDemo.Handler
{
    public class LoggingDelegatingHandler(ILogger<LoggingDelegatingHandler> logger) : DelegatingHandler
    {

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {

            //logger.LogInformation("Request: {method} {url}", request.Method, request.RequestUri);
            logger.LogInformation("Sending HTTP {Method} request to {Url}", request.Method, request.RequestUri);
            try
            {
                var response = await base.SendAsync(request, cancellationToken);

                logger.LogInformation("Received {StatusCode} from {Url}", response.StatusCode, request.RequestUri);

                return response;
            }
            catch (Exception e)
            {

                logger.LogError(e, "Request to {Url} failed with exception", request.RequestUri);
                throw;
            }

        }



        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return base.Send(request, cancellationToken);
        }
    }
}
