namespace SupportTickets.API.Controllers.Servicios
{
    public sealed class HeaderCurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HeaderCurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUser()
        {
            var http = _httpContextAccessor.HttpContext;
            var value = http?.Request.Headers["X-User"].FirstOrDefault();

            // Stub para estar "ready for auth" aunque no tengas JWT aún
            return string.IsNullOrWhiteSpace(value) ? "anonymous@local" : value.Trim().ToLowerInvariant();
        }
    }
}
