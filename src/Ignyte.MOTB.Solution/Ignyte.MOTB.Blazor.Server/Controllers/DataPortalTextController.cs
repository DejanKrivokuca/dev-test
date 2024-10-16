using Microsoft.AspNetCore.Mvc;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataPortalTextController :
        Csla.Server.Hosts.HttpPortalController
    {
        public DataPortalTextController(Csla.ApplicationContext applicationContext) : base(applicationContext)
        {
            UseTextSerialization = true;
        }

        [HttpGet]
        public string Get()
        {
            return "Running Text Controller";
        }
    }
}
