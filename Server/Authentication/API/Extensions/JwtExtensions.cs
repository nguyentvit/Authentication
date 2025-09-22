using System.IdentityModel.Tokens.Jwt;

namespace API.Extensions
{
    public static class JwtExtensions
    {
        public static Guid GetUserIdFromJwt(this HttpContext httpContext)
        {
            var token = httpContext.GetJwtToken();
            if (string.IsNullOrEmpty(token)) return Guid.Empty;

            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "id")?.Value;
            if (Guid.TryParse(userIdClaim, out Guid userId))
            {
                return userId;
            }
            return Guid.Empty;
        }
        private static string GetJwtToken(this HttpContext httpContext)
        {
            var authorizationHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();
            if (authorizationHeader != null && authorizationHeader.StartsWith("Bearer "))
            {
                return authorizationHeader["Bearer ".Length..].Trim();
            }

            return null!;
        }
    }
}
