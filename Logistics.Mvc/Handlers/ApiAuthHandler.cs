using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace Logistics.Mvc.Handlers
{
    public class ApiAuthHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _accessor;
        public ApiAuthHandler(IHttpContextAccessor accessor) => _accessor = accessor;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _accessor.HttpContext?.Request?.Cookies["ApiToken"];
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return base.SendAsync(request, cancellationToken);
        }
    }
}
