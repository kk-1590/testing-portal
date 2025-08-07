using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Owin;
using StudentPortalMaterial.WebApi;
using System;
using System.Web.Http;
using System.Web.Services.Description;

[assembly: OwinStartupAttribute(typeof(StudentPortalMaterial.Startup))]
namespace StudentPortalMaterial
{
    public partial class Startup
    {

        public void Configuration(IAppBuilder app)
        {
            // Enable CORS (cross origin resource sharing) for making request using browser from different domains
            app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);

            OAuthAuthorizationServerOptions options = new OAuthAuthorizationServerOptions
            {
                AllowInsecureHttp = true,

                //The Path For generating the Toekn
                TokenEndpointPath = new PathString("/token"),

                //Setting the Token Expired Time (30 days)
                AccessTokenExpireTimeSpan = TimeSpan.FromDays(30),
                
                //MyAuthorizationServerProvider class will validate the user credentials
                Provider = new MyAuthorizationServerProvider()
            };


            //Token Generations

            app.UseOAuthAuthorizationServer(options);
            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());

            HttpConfiguration config = new HttpConfiguration();
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;
            WebApiConfig.Register(config);
        }
    }
}
