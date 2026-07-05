using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Loginpage.Startup))]
namespace Loginpage
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
