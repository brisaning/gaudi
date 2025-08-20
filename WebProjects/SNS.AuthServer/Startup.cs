using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(SNS.AuthServer.Startup))]
namespace SNS.AuthServer
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}