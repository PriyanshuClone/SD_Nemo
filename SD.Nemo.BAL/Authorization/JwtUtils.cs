namespace WebApi.Authorization;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SD.Nemo.DAL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public interface IJwtUtils
{
    //public string GenerateToken(TblEmployee user);
    public string? ValidateToken(string token);
}

public class JwtUtils : IJwtUtils
{
    //private readonly AppSettings _appSettings;

    public JwtUtils() //IOptions<AppSettings> appSettings
    {
        // _appSettings = appSettings.Value;
    }

    //public string GenerateToken(TblEmployee user)
    //{
    //    generate token that is valid for 7 days

    //   var tokenHandler = new JwtSecurityTokenHandler();
    //   var key = Encoding.ASCII.GetBytes("SprintDigitechSecretKey");
    //    var tokenDescriptor = new SecurityTokenDescriptor
    //    {
    //        Subject = new ClaimsIdentity(new[] { new Claim("email", user.Email.ToString()) }),
    //        Expires = DateTime.UtcNow.AddDays(7),
    //        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    //    };
    //    var token = tokenHandler.CreateToken(tokenDescriptor);
    //    return tokenHandler.WriteToken(token);
    //}

    private string GenerateToken(TblEmployee employee)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("SprintDigitechSecretKey");
        var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email , employee.Email),
               // new Claim(JwtRegisteredClaimNames.Sub , employee.Id),
               // new Claim(JwtRegisteredClaimNames.GivenName , employee.UserName)
            };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = "Sprint-digitech-client",
            Issuer = "microsoft-identity",
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                                                              SecurityAlgorithms.HmacSha256)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string? ValidateToken(string token)
    {
        if (token == null)
            return null;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("this is my custom Secret key for authentication");
        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var userId = jwtToken.Claims.First(x => x.Type == "email").Value;

            // return user id from JWT token if validation successful
            return userId;
        }
        catch
        {
            // return null if validation fails
            return null;
        }
    }
}