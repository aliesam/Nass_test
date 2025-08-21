using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NASS_BackEnd.Controllers
{
    public class Auth
    {

        //public readonly string key;

        //public   Auth(string key)
        //{

        //    this.key = key;
        //}
        // create token
        public string Authentication(string username, string email, string id)

        {
            var key = "wwwwwwwwwwwwwwwwwwwwwwwddddddddddddddddddddddddddddddwwwwwwwwwwwwwwwwwwwwwwwwwwww1222222222222222wqd4q56w4d65qw47d65847qw6d5q6wd6q";


            // 1. Create Security Token Handler
            var tokenHandler = new JwtSecurityTokenHandler();

            // 2. Create Private Key to Encrypted
            var tokenKey = Encoding.ASCII.GetBytes(key);

            //3. Create JETdescriptor
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(
                    new Claim[]
                    {
                        new Claim(ClaimTypes.Name, username),
                        new Claim(ClaimTypes.Email, email),
                        new Claim(ClaimTypes.PrimarySid, id),
                        new Claim(ClaimTypes.PrimaryGroupSid, id),
                      new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

                    }),
                Expires = DateTime.Now.AddHours(30),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };
            //4. Create Token
            var token = tokenHandler.CreateToken(tokenDescriptor);


            // 5. Return Token from method
            return tokenHandler.WriteToken(token);
        }
    }
}