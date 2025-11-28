using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Auth
{
    public class JwtTokenService
    {
        private readonly SymmetricSecurityKey _autSigningKey;
        private readonly string _issuer;
        private readonly string _audience;
        public JwtTokenService(IConfiguration configuration)
        {
            _autSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!));
            _issuer = configuration["Jwt:ValidIssuer"]!;
            _audience = configuration["Jwt:ValidAudience"]!;
            
            Console.WriteLine($"JWT Service initialized with Issuer: '{_issuer}', Audience: '{_audience}'");
        }
        public string CreateAccessToken(string UserName, string UserId, IEnumerable<string> roles)
        {
            // Implementation for creating JWT token
            var authclaims = new List<Claim>
            {
                new (JwtRegisteredClaimNames.Sub, UserId),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Name, UserName)
            };
            authclaims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var token = new JwtSecurityToken(
                issuer:  _issuer,
                audience: _audience,
                expires: DateTime.Now.AddMinutes(10),
                claims: authclaims,
                signingCredentials: new SigningCredentials(_autSigningKey, SecurityAlgorithms.HmacSha256));
                return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string CreateRefreshToken(string UserId)
        {
            // Implementation for creating JWT token
            var authclaims = new List<Claim>
            {
                new (JwtRegisteredClaimNames.Sub, UserId),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer:  _issuer,
                audience: _audience,
                expires: DateTime.Now.AddHours(24),
                claims: authclaims,
                signingCredentials: new SigningCredentials(_autSigningKey, SecurityAlgorithms.HmacSha256));
                return new JwtSecurityTokenHandler().WriteToken(token);
        }
    
    public bool TryParseRefreshToken(string refreshToken, out ClaimsPrincipal? claims)
    {
        claims = null;
        try{
            Console.WriteLine($"Validating token with issuer: {_issuer}, audience: {_audience}");
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ValidateIssuer = false,  // Temporarily disable to check if this is the issue
                ValidateAudience = false,  // Temporarily disable to check if this is the issue
                IssuerSigningKey = _autSigningKey,
                ClockSkew = TimeSpan.Zero
            };

            claims = tokenHandler.ValidateToken(refreshToken, validationParameters, out _);
            return true;
            }
        catch (SecurityTokenExpiredException)
        {
            Console.WriteLine("Refresh token has expired");
            return false;
        }
        catch (SecurityTokenInvalidSignatureException)
        {
            Console.WriteLine("Refresh token has invalid signature");
            return false;
        }
        catch (SecurityTokenInvalidAudienceException ex)
        {
            Console.WriteLine($"Refresh token has invalid audience. Expected: {_audience}, Error: {ex.Message}");
            return false;
        }
        catch (SecurityTokenInvalidIssuerException ex)
        {
            Console.WriteLine($"Refresh token has invalid issuer. Expected: {_issuer}, Error: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Refresh token validation failed: {ex.Message}");
            return false;
        }
    }

}
}