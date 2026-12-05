
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using System.Configuration;
using Microsoft.Owin.Extensions;

[assembly: OwinStartup(typeof(HRMS.Startup))]

namespace HRMS
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Application cookie authentication
            app.SetDefaultSignInAsAuthenticationType("ApplicationCookie");

            app.UseCookieAuthentication(
                new CookieAuthenticationOptions
                {
                    AuthenticationType = "ApplicationCookie",
                    CookieSecure = CookieSecureOption.Always
                });

            // Google OAuth authentication
            app.UseGoogleAuthentication(
                new GoogleOAuth2AuthenticationOptions
                {
                    ClientId = ConfigurationManager.AppSettings["GoogleClientId"],
                    ClientSecret = ConfigurationManager.AppSettings["GoogleClientSecret"],
                    Scope = { "email", "profile" }
                });
            app.UseStageMarker(PipelineStage.Authenticate);
        }
    }
}
