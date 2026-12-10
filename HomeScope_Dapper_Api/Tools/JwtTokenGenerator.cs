using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HomeScope_Dapper_Api.Tools
{
    public class JwtTokenGenerator
    {
        private static readonly TimeZoneInfo TurkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

        public static TokenResponseViewModel GenerateToken(GetCheckAppUserViewModel model, string signingKey)
        {
            var claims = new List<Claim>();

            if (!string.IsNullOrWhiteSpace(model.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, model.Role));
            }

            claims.Add(new Claim(ClaimTypes.NameIdentifier, model.Id.ToString()));

            if (!string.IsNullOrWhiteSpace(model.UserName))
            {
                claims.Add(new Claim("Username", model.UserName));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireDate = DateTime.UtcNow.AddMinutes(JwtDefault.TokenExpirationMinutes);

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            JwtSecurityToken token = new JwtSecurityToken(
                    issuer: JwtDefault.ValidIssuer,
                    audience: JwtDefault.ValidAudience,
                    claims: claims,
                    notBefore: DateTime.UtcNow,
                    expires: expireDate,
                    signingCredentials: signingCredentials);

            var expireDateInTurkey = TimeZoneInfo.ConvertTime(new DateTimeOffset(expireDate), TurkeyTimeZone);
            return new TokenResponseViewModel(tokenHandler.WriteToken(token), expireDateInTurkey)
            {
                UserId = model.Id, UserName = model.UserName, Role = model.Role
            };
        }
    }
}
