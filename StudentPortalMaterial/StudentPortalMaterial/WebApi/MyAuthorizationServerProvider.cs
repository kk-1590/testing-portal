using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace StudentPortalMaterial.WebApi
{
    public class MyAuthorizationServerProvider : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
        }
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            string LoginType = context.Request.Query["LoginType"];
            using (UserMasterRepository _repo = new UserMasterRepository())
            {
                var user = _repo.ValidateUser(context.UserName, context.Password, LoginType);
                if (user.ErrorMessage == Status.Success.ToString())
                {
                    var identity = new ClaimsIdentity(context.Options.AuthenticationType);
                    identity.AddClaim(new Claim(ClaimTypes.Role, user.Role));
                    identity.AddClaim(new Claim(ClaimTypes.Name, user.Name));
                    identity.AddClaim(new Claim("UserId", user.UserId));
                    identity.AddClaim(new Claim("CampusCode", user.CampusCode));
                    identity.AddClaim(new Claim("UserType", user.LoginType));

                    context.Validated(identity);
                }
                else
                {
                    context.SetError("invalid_grant", user.ErrorMessage);
                    return;
                }
            }
        }
    }
}