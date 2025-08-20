using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TestWS.Startup))]
namespace TestWS
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
